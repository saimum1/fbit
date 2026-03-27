import { Component, Input, Output, EventEmitter, OnInit, SimpleChanges, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { ToastModule } from 'primeng/toast';
import { HttpClient } from '@angular/common/http';
import { environment } from 'src/environments/environment';
import { BaseIcon } from 'primeng/icons/baseicon';
import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';
import { MessageService } from 'primeng/api';

export interface GroupModel {
    id?: number;
    groupName: string;
    createdAt?: string;
    projects?: {
        projectId: number;
        menus?: {
            id: number;
            permissionKeysText?: string;
            checked?: boolean; // optional for editing
        }[];
    }[];
}

@Component({
    selector: 'app-createrole',
    standalone: true,
    imports: [CommonModule, FormsModule, InputTextModule, ButtonModule, ToastModule],
    templateUrl: './createrole.html',
    styleUrls: ['./createrole.scss']
})
export class createrole implements OnInit {
    @Input() selectedRole: any = null; // null = create, object = edit
    @Output() onSaved = new EventEmitter<void>();
    @Output() onClose = new EventEmitter<void>();

    groups: GroupModel[] = [];

    role: any = {
        roleName: '',
        shortName: '',
        description: '',
        PermissionGroupId: ''
    };
    projects: any[] = [];

    
    // selectedProjectId: number | null = null;
    menus: any[] = [];
    updateMode = false;
    showLoader = false;
    apiUrl = environment.productionApiUrl;
    protected userStore = inject(UserStore);
     usertype=this.userStore?.user()?.user?.userType || '';
     allowedProjectIds = this.userStore?.user()?.userContext?.Projects?.map(p => p.Id) ?? [];
    constructor(
        private http: HttpClient,
        private messageService: MessageService
    ) {}

    ngOnInit() {
        this.loadProjects();
        this.loadGroups();
        this.menus = [];
        // this.selectedProjectId = null;
    }

    ngOnChanges(changes: SimpleChanges) {
        if (changes['selectedRole'] && this.selectedRole && Object.keys(this.selectedRole).length > 0) {
            console.log('Selected data updated:', this.selectedRole);

            // this.role = { ...this.selectedRole ,role.PermissionGroupId = this.selectedRole.PermissionGroupId || '' };
            this.role = {
                ...this.selectedRole,
                PermissionGroupId: this.selectedRole.permissionGroupId || ''
            };

            this.updateMode = true;
        }else{
            this.role = { roleName: '', shortName: '', description: '', PermissionGroupId: '' };
            this.updateMode = false;
        }
    }

    submitRole() {
        if (!this.role.roleName || this.role.roleName.trim() === '') {
            this.messageService.add({ severity: 'warn', summary: 'Validation', detail: 'Role Name is required.' });
            return;
        }

        this.showLoader = true;
        console.log('data for role', this.role);
        if (this.updateMode) {
            // Update role
            this.http.put(`${this.apiUrl}/api/v1/roles/${this.role.id}`, this.role).subscribe({
                next: () => {
                    this.messageService.add({ severity: 'success', summary: 'Updated', detail: 'Role updated successfully.' });
                    this.onSaved.emit();
                    this.close();
                    this.showLoader = false;
                },
                error: (err) => {
                    console.error('Error updating role:', err);
                    this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to update role.' });
                    this.showLoader = false;
                }
            });
        } else {
            // Create role
            this.http.post(`${this.apiUrl}/api/v1/roles`, this.role).subscribe({
                next: () => {
                    this.messageService.add({ severity: 'success', summary: 'Created', detail: 'Role created successfully.' });
                    this.onSaved.emit();
                    this.close();
                    this.showLoader = false;
                    this.role = { roleName: '', shortName: '', description: '' }; // reset form
                },
                error: (err) => {
                    console.error('Error creating role:', err);
                    this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to create role.' });
                    this.showLoader = false;
                }
            });
        }
    }

    loadGroups() {
        this.showLoader = true;
        this.http.get<{ data: GroupModel[] }>(`${this.apiUrl}/api/v1/permission-groups`).subscribe({
            next: (res) => {

                
                console.log('this group from role', res);
                
                // this.groups = res?.data ?? [];

                // this.showLoader = false;
                             let groups = res?.data ?? [];
          console.log("this group",res?.data,this.usertype,this.allowedProjectIds)
        
          if (this.usertype !== 'SUPER_ADMIN') {
          const allowedIds = this.allowedProjectIds || [];

                   groups.forEach(group => {
            group.projects = (group.projects ?? []).filter(p => allowedIds.includes(p.projectId));
          });

          // Remove groups with no allowed projects
          groups = groups.filter(group => (group.projects ?? []).length > 0);
        }
          // this.groups = res?.data ?? [];
              this.groups = groups;
        
          this.showLoader = false;
            },
            error: (err) => {
                console.error(err);
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load groups.' });
                this.showLoader = false;
            }
        });
    }

    loadProjects() {
        this.showLoader = true;
        this.http.get<any>(`${this.apiUrl}/api/v1/permissions/projects`).subscribe({
            next: (res) => {
                // Ensure the structure matches { project: {...}, menus: [...] }
                console.log('project list', res);
                this.projects = (res?.data || []).map((p: any) => ({
                    project: p.project,
                    menus: p.menus || []
                }));
                this.showLoader = false;
            },
            error: (err) => {
                console.error('Error fetching projects:', err);
                this.showLoader = false;
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load projects.' });
            }
        });
    }

    getProjectNames(projects: any[] | undefined): string {
        if (!projects || projects.length === 0) {
            return '';
        }
        return projects.map((p) => p.projectName).join(', ');
    }

    close() {
        this.onClose.emit();
    }
}
