


import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { ButtonModule } from 'primeng/button';
import { ToastModule } from 'primeng/toast';
import { ConfirmationService, MessageService } from 'primeng/api';
import { environment } from 'src/environments/environment';
import { ConfirmDialog } from "primeng/confirmdialog";
import { Csloader } from "@/elements/cloader/csloader/csloader";
import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';
import { TableModule } from "primeng/table";
import { Select } from "primeng/select";
import { Dialog } from "primeng/dialog";

// --- INTERFACES ---

interface ProjectFromApi {
  project: { id: number; name: string; description?: string };
  menus: Array<{ 
    id: number; 
    name: string; 
    permissionKey?: string; 
    route?: string; 
    functionPermissionKeys?: string; 
  }>;
}

interface MenuItem {
  id: number;
  name: string;
  checked: boolean;
  permissionKeysText: string;
  availablePermissions: string[];
}

interface ProjectEntry {
  projectId: number;
  projectName: string;
  checked: boolean;
  collapsed: boolean;
  menus: MenuItem[];
}

export interface MenuModel {
  id: number;
  name: string;
  checked: boolean;            
  permissionKeysText: string;  
}

export interface ProjectModel {
  projectId: number;
  projectName: string;
  checked: boolean;
  collapsed: boolean;
  menus: MenuModel[];
}

export interface GroupModel {
  id?: number;
  groupName: string;
  createdAt?: string;
  projects?: {
    projectId: number;
    projectName: string;
    menus?: {
      id: number;
      permissionKeysText?: string;
      checked?: boolean;       
    }[];
  }[];
}

interface BackendMenu {
  menuId: number;
  menuName: string;
  permissionKeys: string;
  functionPermissionKeys: string;
  isSelected: boolean;
}

interface BackendProject {
  projectId: number;
  projectName: string;
  groupProjectId: number;
  menus: BackendMenu[];
}

interface BackendGroup {
  id: number;
  groupName: string;
  createdAt: string;
  projects: BackendProject[];
}

@Component({
  selector: 'app-createpermission',
  standalone: true,
  imports: [CommonModule, FormsModule, ButtonModule, ToastModule, ConfirmDialog, Csloader, TableModule, Select, Dialog],
  templateUrl: './createpermission.html',
  styleUrls: ['./createpermission.scss'],
  providers: [ConfirmationService]
})
export class CreatePermissionComponent implements OnInit {
  apiUrl = environment.productionApiUrl; 
   userStore = inject(UserStore);
     usertype=this.userStore?.user()?.user?.userType || '';
     allowedProjectIds = this.userStore?.user()?.userContext?.Projects?.map(p => p.Id) ?? [];
  groups: GroupModel[] = []; 
  groupsCollapsed: { [id: number]: boolean } = {};

  projects: ProjectFromApi[] = [];
  selectedProjects: ProjectEntry[] = [];

  showCreateForm = false;
  editingGroupId: number | null = null;
  
  groupName = '';
  loading = false;



  filteredGroups: GroupModel[] = [];
selectedProjectFilter: number | null = null;

projectFilterOptions: { label: string; value: number | null }[] = [];



  constructor(private http: HttpClient, private messageService: MessageService ,  private confirmationService: ConfirmationService) {}

  ngOnInit(): void {
    this.loadGroups();
    this.loadProjects();
  }



  // ----------------- Load Groups -----------------
loadGroups() {
  this.loading = true;
  this.http.get<{ data: GroupModel[] }>(`${this.apiUrl}/api/v1/permission-groups`)
    .subscribe({
      next: res => {
        let groups: GroupModel[] = res?.data ?? [];

        // if (this.usertype !== 'SUPER_ADMIN') {
        //   const allowedIds = this.allowedProjectIds || [];
        //   console.log("allowed",allowedIds)


        //       groups.forEach(group => {
        //       group.projects = (group.projects ?? []).filter(p => allowedIds.map(Number).includes(Number(p.projectId)));
        //       console.log(`Group ${group.groupName} filtered projects:`, group.projects);
        //     });

        //         // Keep only groups that have at least one allowed project
        //   groups = groups.filter(group => (group.projects?.length ?? 0) > 0);

        //   console.log("Filtered groups for normal user:", groups);
        // }

        this.groups = groups;

        // Initialize collapse states
        this.groups.forEach(g => {
          if (g.id != null) this.groupsCollapsed[g.id] = true;
        });

        // For table rendering
        this.filteredGroups = [...this.groups];

        // Prepare dropdown for filter
        this.prepareProjectFilterOptions();

        this.loading = false;
      },
      error: err => {
        console.error(err);
        this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load groups.' });
        this.loading = false;
      }
    });
}





prepareProjectFilterOptions() {
  const projectMap = new Map<number, string>();

  // Map projectId → projectName, only from available projects
  this.groups.forEach(group => {
    group.projects?.forEach(p => {
      if (!projectMap.has(p.projectId)) {
        projectMap.set(p.projectId, p.projectName);
      }
    });
  });

  console.log("[rojects]",projectMap)

  // Build dropdown options
  this.projectFilterOptions = [
    { label: 'All Projects', value: null },
    ...Array.from(projectMap.entries()).map(([id, name]) => ({
      label: name,  // show actual project name
      value: id
    }))
  ];
}

applyProjectFilter() {
  if (!this.selectedProjectFilter) {
    this.filteredGroups = [...this.groups];
    return;
  }

  this.filteredGroups = this.groups
    .map(group => ({
      ...group,
      projects: group.projects?.filter(
        p => p.projectId === this.selectedProjectFilter
      )
    }))
    .filter(group => (group.projects?.length ?? 0) > 0);
}


  // ----------------- Load Projects -----------------
  loadProjects() {

    console.log("thicontex",this.userStore?.user()?.userContext);

  
    this.http.get<{ data: ProjectFromApi[] }>(`${this.apiUrl}/api/v1/permissions/projects`)
      .subscribe({
        next: res => {
        
          console.log('project list', res);
          if (this.usertype === 'SUPER_ADMIN') {
            this.projects = res?.data ?? [];
          } else {
            this.projects = res?.data?.filter(proj => this.allowedProjectIds.includes(proj.project.id)) ?? [];
          }
          // this.projects = res?.data ?? []; 
          //  this.projects = res?.data?.filter(proj => allowedProjectIds.includes(proj.Id)) ?? [];
          this.resetSelectedProjects();
        },
        error: err => {
          console.error(err);
          this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load projects.' });
        }
      });
  }



  openCreateDialog() {
  this.showCreateForm = true;
  this.editingGroupId = null;
  this.groupName = '';
  this.resetSelectedProjects();
}

  // ----------------- Reset Selected Projects -----------------
  resetSelectedProjects() {
    this.selectedProjects = this.projects.map(p => ({
      projectId: p.project.id,
      projectName: p.project.name,
      checked: false,
      collapsed: true,
      menus: (p.menus || []).map(m => {
        const rawKeys = m.functionPermissionKeys || '';
        const availableList = rawKeys.split(/[,;]+/).map(k => k.trim()).filter(k => k);

        return {
          id: m.id,
          name: m.name,
          checked: false,
          permissionKeysText: '',
          availablePermissions: availableList
        };
      })
    }));
  }

  // ----------------- UI Helpers -----------------
  toggleGroupCollapse(group: GroupModel) {
    if (!group.id) return;
    this.groupsCollapsed[group.id] = !this.groupsCollapsed[group.id];
  }

  toggleProject(project: ProjectEntry) {
    if (project.checked) {
      project.collapsed = false;
    } else {
      project.collapsed = true;
      project.menus.forEach(m => m.checked = false);
    }
  }

  toggleProjectCollapsed(project: ProjectEntry) {
    project.collapsed = !project.collapsed;
    console.log("project collapese",project)
  }

  toggleMenu(project: ProjectEntry, menu: MenuItem) {
    if (menu.checked) {
      project.checked = true;
      project.collapsed = false;
    } else {
      if (!project.menus.some(m => m.checked)) {
        project.checked = false;
        project.collapsed = true;
      }
    }
  }

  duplicateGroup(group: GroupModel) {
    if (!group.id) return;

    this.showCreateForm = true;
    this.editingGroupId = null; 
    this.groupName = '';
    this.resetSelectedProjects();
    this.loading = true;

    this.http.get<{ success: boolean, data: BackendGroup }>(`${this.apiUrl}/api/v1/permission-groups/${group.id}`)
      .subscribe({
        next: res => {
          if (!res.success) return;
          const fullGroup = res.data;

          this.groupName = fullGroup.groupName ?? '';

          fullGroup.projects?.forEach((proj: BackendProject) => {
            const selProj = this.selectedProjects.find(p => p.projectId === proj.projectId);
            if (!selProj) return;

            selProj.checked = true;
            selProj.collapsed = false;

            proj.menus?.forEach((menu: BackendMenu) => {
              const selMenu = selProj.menus.find(m => m.id === menu.menuId);
              if (!selMenu) return;

              selMenu.checked = menu.isSelected ?? false;
              selMenu.permissionKeysText = menu.permissionKeys ?? '';
              selMenu.name = menu.menuName ?? selMenu.name;
            });
          });

          this.loading = false;
        },
        error: err => {
          console.error(err);
          this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to fetch group data.' });
          this.loading = false;
        }
      });
  }

  // ----------------- Edit Group -----------------
  editGroup(group: GroupModel): void {
    if (!group.id) return;

    this.editingGroupId = group.id;
    this.showCreateForm = true;
    this.loading = true;

    this.groupName = '';
    this.resetSelectedProjects();

    this.http.get<{ success: boolean, data: BackendGroup }>(`${this.apiUrl}/api/v1/permission-groups/${group.id}`)
    .subscribe({
      next: res => {
        if (!res.success) return;
        console.log("data for edit",res)
        const fullGroup: BackendGroup = res.data;
        this.groupName = fullGroup.groupName ?? '';

        fullGroup.projects?.forEach((proj: BackendProject) => {
          const selProj = this.selectedProjects.find(p => p.projectId === proj.projectId);
          if (!selProj) return;

          selProj.checked = true;
          selProj.collapsed = false;

          proj.menus?.forEach((menu: BackendMenu) => {
            const selMenu = selProj.menus.find(m => m.id === menu.menuId);
            if (!selMenu) return;

            selMenu.checked = menu.isSelected ?? false;
            selMenu.permissionKeysText = menu.permissionKeys ?? '';
            selMenu.name = menu.menuName ?? selMenu.name;
          });
        });

        this.loading = false;
      },
      error: err => {
        console.error(err);
        this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load group details.' });
        this.loading = false;
      }
    });

  }

  // ----------------- Checkbox Logic -----------------

  getPermissionKeysArray(menu: MenuItem): string[] {
    if (!menu.permissionKeysText) return [];
    return menu.permissionKeysText.split(/[,;]+/).map(k => k.trim()).filter(k => k);
  }

  isKeyChecked(menu: MenuItem, key: string): boolean {
    return this.getPermissionKeysArray(menu).includes(key);
  }

  updatePermissionKeys(menu: MenuItem, key: string, checked: boolean) {
    let keys = this.getPermissionKeysArray(menu);
    if (checked) {
      if (!keys.includes(key)) keys.push(key);
    } else {
      keys = keys.filter(k => k !== key);
    }
    menu.permissionKeysText = keys.join('; ');
  }

  // ----------------- Create / Update Group -----------------
  submitCreateGroup() {
    if (!this.groupName?.trim()) {
      this.messageService.add({ severity: 'warn', summary: 'Validation', detail: 'Group name is required.' });
      return;
    }

    const projectsPayload = this.selectedProjects
    .filter(p => p.checked)
    .map(p => ({
      projectId: p.projectId,
      menus: p.menus
        .map(m => ({
          menuId: m.id,
          permissionKeysText: m.permissionKeysText.trim(), 
          permissionKeys: m.permissionKeysText.trim(),
          isSelected: m.checked
        }))
    }));


    if (projectsPayload.length === 0) {
      this.messageService.add({ severity: 'warn', summary: 'Validation', detail: 'Select at least one project and menu.' });
      return;
    }

    const payload = {
      groupName: this.groupName.trim(),
      projects: projectsPayload
    };

    this.loading = true;

    console.log("updategroupPermission",payload)

    if (this.editingGroupId) {
      this.http.put<any>(`${this.apiUrl}/api/v1/permission-groups/${this.editingGroupId}`, payload)
        .subscribe({
          next: () => {
            this.messageService.add({ severity: 'success', summary: 'Updated', detail: 'Permission group updated.' });
            this.resetFormAfterSubmit();
            this.loadGroups();
          },
          error: err => {
            console.error(err);
            this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to update permission group.' });
            this.loading = false;
          }
        });
    } else {
      console.log("payload to create ",payload)
      this.http.post<any>(`${this.apiUrl}/api/v1/permission-groups`, payload)
        .subscribe({
          next: () => {
            this.messageService.add({ severity: 'success', summary: 'Created', detail: 'Permission group created.' });
            this.resetFormAfterSubmit();
            this.loadGroups();
          },
          error: err => {
            console.error(err);
            this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to create permission group.' });
            this.loading = false;
          }
        });
    }
  }

  private resetFormAfterSubmit() {
    this.groupName = '';
    this.editingGroupId = null;
    this.resetSelectedProjects();
    this.showCreateForm = false;
    this.loading = false;
  }

  deleteGroup(group: GroupModel) {
  if (!group?.id) return;

  this.confirmationService.confirm({
    message: `Are you sure you want to delete the group "${group.groupName}"?`,
    header: 'Confirm Deletion',
    icon: 'pi pi-exclamation-triangle',
    accept: () => this.deleteGroupConfirmed(group),
    reject: () => {
      this.messageService.add({
        severity: 'info',
        summary: 'Cancelled',
        detail: 'Deletion cancelled.'
      });
    }
  });
}

deleteGroupConfirmed(group: GroupModel) {
  if (!group.id) return;

  this.http.delete<any>(`${this.apiUrl}/api/v1/permission-groups/${group.id}`)
    .subscribe({
      next: () => {
        this.messageService.add({
          severity: 'success',
          summary: 'Deleted',
          detail: 'Group deleted.'
        });
        this.loadGroups();
      },
      error: err => {
        console.error(err);
        this.messageService.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to delete group.'
        });
      }
    });
}
}