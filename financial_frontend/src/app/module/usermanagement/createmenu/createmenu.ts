import { Component, Input, Output, EventEmitter, SimpleChanges, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { ToastModule } from 'primeng/toast';
import { HttpClient } from '@angular/common/http';
import { MessageService } from 'primeng/api';
import { environment } from 'src/environments/environment';
import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';

@Component({
  selector: 'app-createmenu',
  standalone: true,
  imports: [CommonModule, FormsModule, InputTextModule, ButtonModule, ToastModule],
 
  templateUrl: './createmenu.html',
  styleUrls: ['./createmenu.scss']
})
export class Createmenu {
    protected userStore = inject(UserStore);

  @Input() selectedProject: any = null; // null = create, object = edit
  @Output() onSaved = new EventEmitter<void>();
  @Output() onClose = new EventEmitter<void>();

  project: any = {
    id: null,
    name: '',
    description: '',
    menus: [{ name: '', permissionKey: '' , functionPermissionKeys: ''}]
  };

  updateMode = false;
  showLoader = false;
  apiUrl = environment.productionApiUrl;

  constructor(private http: HttpClient, private messageService: MessageService) {}

  ngOnChanges(changes: SimpleChanges) {
    if (changes['selectedProject'] && this.selectedProject) {
      // Support both create and edit
      console.log("Received project data:", this.selectedProject);
      this.project = {
        id: this.selectedProject.project?.id || this.selectedProject.id || null,
        name: this.selectedProject.project?.name || this.selectedProject.name || '',
        description: this.selectedProject.project?.description || this.selectedProject.description || '',
        menus: this.selectedProject.menus || [{ name: '', permissionKey: '' , functionPermissionKeys: ''}]
      };
      this.updateMode = !!this.project.id;
    }else{
      this.project = {
    id: null,
    name: '',
    description: '',
    menus: [{ name: '', permissionKey: '' , functionPermissionKeys: ''}]
  };
  this.selectedProject = null;
  this.updateMode = false;
    }
  }

  addMenu() {
    this.project.menus.push({ name: '', permissionKey: '' });
  }

  removeMenu(index: number) {
    if (this.project.menus.length > 1) {
      this.project.menus.splice(index, 1);
    }
  }

  submitProject() {
    // Validate project name
    if (!this.project.name.trim()) {
      this.messageService.add({ severity: 'warn', summary: 'Validation', detail: 'Project Name is required.' });
      return;
    }

    // Validate menus
    for (const menu of this.project.menus) {
      if (!menu.name || !menu.permissionKey) {
        this.messageService.add({ severity: 'warn', summary: 'Validation', detail: 'All menus must have Name and Permission Key.' });
        return;
      }
    }

    this.showLoader = true;

    // const payload = {
    //   Project: {
    //     Id: this.project.id,
    //     Name: this.project.name,
    //     Description: this.project.description || ''
    //   },
    //   Menus: this.project.menus.map((m: any) => ({
    //     Name: m.name,
    //     PermissionKey: m.permissionKey,
    //     Route: m.route || '',
    //     Icon: m.icon || '',
    //     ParentKey: m.parentKey || ''
    //   }))
    // };
    const payload = {
  Project: {
    Name: this.project.name,
    Description: this.project.description || ''
  },
  Menus: this.project.menus.map((m: any) => ({
    Name: m.name,
    PermissionKey: m.permissionKey,
    Route: m.route || '',
    Icon: m.icon || '',
    ParentKey: m.parentKey || ''
    ,FunctionPermissionKeys: m.functionPermissionKeys || ''
  }))
};


    if (this.updateMode) {
      // Update project + menus
      this.http.put(`${this.apiUrl}/api/v1/permissions/project-with-menus/${this.project.id}`, payload)
        .subscribe({
          next: () => this.handleSuccess('updated'),
          error: (err) => this.handleError(err, 'update')
        });
    } else {
      // Create project + menus

      console.log("payload of menus",payload)
      this.http.post(`${this.apiUrl}/api/v1/permissions/project-with-menus`, payload)
        .subscribe({
          next: () => this.handleSuccess('created'),
          error: (err) => this.handleError(err, 'create')
        });
    }
  }

  handleSuccess(action: string) {
    this.messageService.add({ severity: 'success', summary: 'Success', detail: `Project ${action} successfully.` });
    this.onSaved.emit();
    this.close();
    this.showLoader = false;
    this.project = { id: null, name: '', description: '', menus: [{ name: '', permissionKey: '' }] };
  }

  handleError(err: any, action: string) {
    console.error(`Error ${action} project:`, err);
    this.messageService.add({ severity: 'error', summary: 'Error', detail: `Failed to ${action} project.` });
    this.showLoader = false;
  }

  close() {
    this.onClose.emit();
  }
}
