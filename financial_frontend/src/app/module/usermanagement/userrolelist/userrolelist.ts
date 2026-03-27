import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { DialogModule } from 'primeng/dialog';
import { ButtonModule } from 'primeng/button';
import { TableModule } from 'primeng/table';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { ToastModule } from 'primeng/toast';
import { ConfirmationService, MessageService } from 'primeng/api';
import { Csloader } from '@/elements/cloader/csloader/csloader';
import { environment } from 'src/environments/environment';
import { createrole } from "../createrole/createrole";
import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';
import { Select } from "primeng/select";
import { FormsModule } from '@angular/forms';


@Component({
  selector: 'app-userrolelist',
  standalone: true,
  imports: [
    CommonModule,
    TableModule,
    DialogModule,
    Csloader,
    ButtonModule,
    ConfirmDialogModule,
    ToastModule,
    createrole,
    Select,
    FormsModule
],
  providers: [ConfirmationService , FormsModule],
  templateUrl: './userrolelist.html',
  styleUrls: ['./userrolelist.scss']
})
export class Userrolelist implements OnInit {

  userStore = inject(UserStore);
  apiUrl = environment.productionApiUrl;
  roles: any[] = [];
  selectedRole: any = null;
  showLoader = false;
  showRolePopup = false;
  selectedoptions: any = null;


  selectedProjectFilter: number | null = null;
projectFilterOptions: { label: string; value: number | null }[] = [];

  constructor(
    private http: HttpClient,
    private confirmationService: ConfirmationService,
    private messageService: MessageService
  ) {}

  ngOnInit() {
    this.loadRoles();
  }

  loadRoles() {
        let usertype=this.userStore?.user()?.user?.userType || '';
    const allowedProjectIds = this.userStore?.user()?.userContext?.Projects?.map(p => p.Id) ?? [];
    this.showLoader = true;
    this.http.get<any>(`${this.apiUrl}/api/v1/roles`)
      .subscribe({
        next: (res) => {
          // console.log("new role data",res)
          // this.roles = res?.data || [];
          // this.showLoader = false;

           const isSuperAdmin = usertype === 'SUPER_ADMIN';
      const allowedIds = allowedProjectIds || [];

      let roles = res?.data ?? [];

      if (!isSuperAdmin) {
        // 1️⃣ Filter projects inside each role
        roles.forEach((role: any) => {
          role.projects = (role.projects ?? []).filter((p: any) => allowedIds.includes(p.projectId));
        });

        // 2️⃣ Remove roles with no projects left
        roles = roles.filter((role : any) => (role.projects ?? []).length > 0);
      }

      this.roles = roles;
     const projectMap = new Map<number, string>();
      roles.forEach((role: any) => {
        role.projects?.forEach((p: any) => projectMap.set(p.projectId, p.projectName));
      });

            this.projectFilterOptions = [
        { label: 'All Projects', value: null },
        ...Array.from(projectMap.entries()).map(([id, name]) => ({ label: name, value: id }))
      ];

            this.selectedProjectFilter = null;
      this.showLoader = false;
        },
        error: (err) => {
          console.error('Error fetching roles:', err);
          this.showLoader = false;
          this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load roles.' });
        }
      });
  }





  applyProjectFilter() {
  if (!this.selectedProjectFilter) {
    this.roles = [...this.roles]; // show all
    this.loadRoles(); // Or keep original list if you store it
    return;
  }

  // Filter roles by projectId
  this.roles = this.roles
    .map(role => ({
      ...role,
      projects: role.projects?.filter((p : any) => p.projectId === this.selectedProjectFilter)
    }))
    .filter(role => (role.projects?.length ?? 0) > 0);
}



onAction(action: string, role: any) {
  if (!action) return; // do nothing if user selects placeholder

  if (action === 'edit') {
    this.editRole(role);
  } else if (action === 'delete') {
    this.confirmDelete(role);
  }

  setTimeout(() => {
    this.selectedoptions = null; // reset dropdown after action
   }, 300);


}


  editRole(role: any) {
    console.log("role popup",role)
    this.selectedRole = role;
    this.showRolePopup = true;
    this.messageService.add({ severity: 'info', summary: 'Edit', detail: `Editing role "${role.roleName}"` });
  }

  confirmDelete(role: any) {
    this.confirmationService.confirm({
      message: `Are you sure you want to delete the role "${role.roleName}"?`,
      header: 'Confirm Deletion',
      icon: 'pi pi-exclamation-triangle',
      accept: () => this.deleteRole(role),
      reject: () => this.messageService.add({ severity: 'info', summary: 'Cancelled', detail: 'Deletion cancelled.' })
    });
  }

  async deleteRole(role: any) {
    try {
      await this.http.delete(`${this.apiUrl}/api/v1/roles/${role.id}`).toPromise();
      this.messageService.add({ severity: 'success', summary: 'Deleted', detail: `Role "${role.roleName}" deleted.` });
      this.loadRoles();
    } catch (error) {
      console.error('Error deleting role:', error);
      this.messageService.add({ severity: 'error', summary: 'Error', detail: `Failed to delete role "${role.roleName}".` });
    }
  }

  openRolePopup() {
    this.selectedRole = null;
    this.showRolePopup = true;
  }

  closePopup() {
    console.log("rol section")
      this.selectedRole = null;
    this.reloadRoles();




  }

  reloadRoles() {
    this.loadRoles();
  }
}
