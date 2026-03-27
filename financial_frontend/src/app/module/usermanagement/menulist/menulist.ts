import { Component, OnInit } from '@angular/core';

import { HttpClient } from '@angular/common/http';
import { DialogModule } from 'primeng/dialog';
import { ButtonModule } from 'primeng/button';
import { TableModule } from 'primeng/table';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { ToastModule } from 'primeng/toast';
import { ConfirmationService, MessageService } from 'primeng/api';
import { environment } from 'src/environments/environment';
import { Createmenu } from "../createmenu/createmenu";
import { Csloader } from "@/elements/cloader/csloader/csloader";
import { Select } from "primeng/select";
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-menulist',
  standalone: true,
  imports: [
    TableModule,
    DialogModule,
    ButtonModule,
    ConfirmDialogModule,
    ToastModule,
    Createmenu,
    Csloader,
    Select,
    FormsModule
],
  providers: [ConfirmationService, MessageService ,FormsModule],
  templateUrl: './menulist.html',
  styleUrls: ['./menulist.scss']
})


// export class Menulist implements OnInit {

//   apiUrl = environment.productionApiUrl;
//   projects: any[] = [];
//   selectedProject: any = null;
//   showLoader = false;
//   showProjectPopup = false;

//   constructor(
//     private http: HttpClient,
//     private confirmationService: ConfirmationService,
//     private messageService: MessageService
//   ) {}

//   ngOnInit() {
//     this.loadProjects();
//   }

//   loadProjects() {
//     this.showLoader = true;
//     this.http.get<any>(`${this.apiUrl}/api/v1/permissions/projects`)
//       .subscribe({
//         next: (res) => {
//           console.log("new list",res)
//           // Ensure the structure matches { project: {...}, menus: [...] }
//           this.projects = (res?.data || []).map((p: any) => ({
//             project: p.project,
//             menus: p.menus || []
//           }));
//           this.showLoader = false;
//         },
//         error: (err) => {
//           console.error('Error fetching projects:', err);
//           this.showLoader = false;
//           this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load projects.' });
//         }
//       });
//   }

//   openProjectPopup(project: any = null) {
//     this.selectedProject = project ? JSON.parse(JSON.stringify(project)) : null;
//     this.showProjectPopup = true;
//   }

//   onProjectAction(event: any, project: any) {
//     const action = (event.target as HTMLSelectElement).value;
//     (event.target as HTMLSelectElement).value = '';

//     if (action === 'edit') {
//       this.openProjectPopup(project);
//     } else if (action === 'delete') {
//       this.confirmationService.confirm({
//         message: `Are you sure you want to delete the project "${project.project.name}"?`,
//         header: 'Confirm Deletion',
//         icon: 'pi pi-exclamation-triangle',
//         accept: () => this.deleteProject(project),
//         reject: () => this.messageService.add({ severity: 'info', summary: 'Cancelled', detail: 'Deletion cancelled.' })
//       });
//     }
//   }

//   async deleteProject(project: any) {
//     try {
//       console.log("projectid",project) 
//       await this.http.delete(`${this.apiUrl}/api/v1/permissions/projects/${project.project.id}`).toPromise();
//       this.messageService.add({ severity: 'success', summary: 'Deleted', detail: `Project "${project.project.name}" deleted.` });
//       this.loadProjects();
//     } catch (error) {
//       console.error('Error deleting project:', error);
//       this.messageService.add({ severity: 'error', summary: 'Error', detail: `Failed to delete project "${project.project.name}".` });
//     }
//   }

//   reloadProjects() {
//     this.loadProjects();
//   }

//   closePopup() {
//     console.log("menulist close")
//     this.showProjectPopup = false;
//     this.reloadProjects();
//   }

//   editMenu(project: any, menu: any) {
//     this.openProjectPopup(project);
//   }

//   deleteMenu(project: any, menu: any) {
//     const index = project.menus.indexOf(menu);
//     if (index >= 0) project.menus.splice(index, 1);
//   }

//     onDialogClose() {
//     console.log('Dialog closed!');
//     this.selectedProject = null;  // reset selected user
//     this.showProjectPopup = false;
//     // refresh list if needed
//   }
// }


export class Menulist implements OnInit {
  apiUrl = environment.productionApiUrl;
  projects: any[] = [];
  filteredProjects: any[] = [];
  selectedProject: any = null;
  showLoader = false;
  showProjectPopup = false;

  projectFilterOptions: any[] = [];
  selectedProjectFilter: any = null;

  projectActionOptions = [
    { label: 'Edit', value: 'edit' },
    { label: 'Delete', value: 'delete' }
  ];

  constructor(
    private http: HttpClient,
    private confirmationService: ConfirmationService,
    private messageService: MessageService
  ) {}

  ngOnInit() {
    this.loadProjects();
  }

  loadProjects() {
    this.showLoader = true;
    this.http.get<any>(`${this.apiUrl}/api/v1/permissions/projects`).subscribe({
      next: (res) => {
        this.projects = (res?.data || []).map((p: any) => ({
          project: p.project,
          menus: p.menus || []
        }));

        // Prepare filter dropdown
        this.projectFilterOptions = [
          { label: 'All Projects', value: null },
          ...this.projects.map(p => ({ label: p.project.name, value: p.project.id }))
        ];

        this.applyProjectFilter();
        this.showLoader = false;
      },
      error: (err) => {
        console.error('Error fetching projects:', err);
        this.showLoader = false;
        this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load projects.' });
      }
    });
  }

  applyProjectFilter() {
    if (!this.selectedProjectFilter) {
      this.filteredProjects = [...this.projects];
    } else {
      this.filteredProjects = this.projects.filter(p => p.project.id === this.selectedProjectFilter);
    }
  }

  openProjectPopup(project: any = null) {
    this.selectedProject = project ? JSON.parse(JSON.stringify(project)) : null;
    this.showProjectPopup = true;
  }

  onProjectAction(action: string, project: any) {
    if (action === 'edit') this.openProjectPopup(project);
    else if (action === 'delete') {
      this.confirmationService.confirm({
        message: `Are you sure you want to delete the project "${project.project.name}"?`,
        header: 'Confirm Deletion',
        icon: 'pi pi-exclamation-triangle',
        accept: () => this.deleteProject(project)
      });
    }
  }

  async deleteProject(project: any) {
    try {
      await this.http.delete(`${this.apiUrl}/api/v1/permissions/projects/${project.project.id}`).toPromise();
      this.messageService.add({ severity: 'success', summary: 'Deleted', detail: `Project "${project.project.name}" deleted.` });
      this.loadProjects();
    } catch (error) {
      console.error(error);
      this.messageService.add({ severity: 'error', summary: 'Error', detail: `Failed to delete project "${project.project.name}".` });
    }
  }

  reloadProjects() {
    this.loadProjects();
  }

  closePopup() {
    // Reset selection and reload
    this.selectedProject = null;
    this.selectedProjectFilter = null;
    this.showProjectPopup = false;
    this.loadProjects();
  }

  onDialogClose() {
    // Same as closePopup to reset & refresh
    this.closePopup();
  }
}
