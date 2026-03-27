import { Component, inject, Input, OnInit, SimpleChanges, ViewChild, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { InputTextModule } from 'primeng/inputtext';
import { PasswordModule } from 'primeng/password';
import { ButtonModule } from 'primeng/button';
import { ToastModule } from 'primeng/toast';
import { HttpClient } from '@angular/common/http';
import { environment } from 'src/environments/environment';
import { MessageService } from 'primeng/api';
import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';

@Component({
    selector: 'app-registeruser',
    standalone: true,
    imports: [CommonModule, FormsModule, InputTextModule, PasswordModule, ButtonModule, ToastModule],
    templateUrl: './registeruser.html',
    styleUrls: ['./registeruser.scss']
})
export class RegisterUserComponent implements OnInit {
    @ViewChild('userCodeInput') userCodeInput!: ElementRef;
    @ViewChild('emailInput') emailInput!: ElementRef;
    @ViewChild('passwordInput') passwordInput!: ElementRef;
    @ViewChild('fullNameInput') fullNameInput!: ElementRef;

    user = {
        id: null as number | null,
        userCode: '',
        email: '',
        password: '',
        fullName: '',
        photoUrl: '',
        unitid: null as number | null,
        zoneid: null as number | null,
        permissionGroupId: null as number | null,
        roleid: null as number | null,
        userType: '',
        phone: ''
    };

    zoneOptions: any[] = [];
    unitOptions: any[] = [];

    userTypeOptions: any[] = [
        { label: 'Operator', value: 'OPERATOR' },
        { label: 'Technician', value: 'TECHNICIAN' },
        { label: 'SUPER ADMIN', value: 'SUPER_ADMIN' },
        { label: 'ADMIN', value: 'ADMIN' }
    ];

    @Input() selectedata: any = {};
    submitted: boolean = false;
    apiUrl = environment.productionApiUrl;
    updatemode: boolean = false;
    showLoader = false;
    roles: any[] = [];
    sendMail: boolean = true;
    protected userStore = inject(UserStore);

    constructor(
        private http: HttpClient,
        private messageService: MessageService
    ) {}

    ngOnChanges(changes: SimpleChanges) {
        console.log('selected data', this.selectedata);
        if (changes['selectedata'] && this.selectedata && Object.keys(this.selectedata).length > 0) {
            this.user = {
                id: this.selectedata.id || null,
                userCode: this.selectedata.userCode || '',
                email: this.selectedata.email || '',
                password: this.selectedata.password || '',
                unitid: this.selectedata.unitId || null,
                zoneid: this.selectedata.zoneId || null,
                fullName: this.selectedata.fullName || '',
                photoUrl: this.selectedata.photoUrl || '',
                permissionGroupId: this.selectedata.permissionGroupId || null,
                roleid: this.selectedata.roleId || null,
                userType: this.selectedata.userType || '',
                phone: this.selectedata.phone || ''
            };
            this.loadZones(this.selectedata.unitId || 0);
            this.updatemode = true;
        } else {
            this.resetForm();
        }
    }

    ngOnInit() {
        this.loadRoles();
        this.loadUnits();
    }

    loadZones(id: number) {
        console.log('unit id', id);
        this.http.get(`${this.apiUrl}/api/v1/zone/by-unit/${id}`).subscribe((res: any) => {
            console.log('zones data', res);
            this.zoneOptions = res.map((z: any) => ({ label: z.zoneName, value: z.zoneId }));
        });
    }

    loadUnits() {
        this.http.get(`${this.apiUrl}/api/v1/unit/active`).subscribe((res: any) => {
            console.log('unit data', res);
            this.unitOptions = res.map((u: any) => ({ label: u.unitName, value: u.unitId }));
        });
    }

    resetForm() {
        this.user = {
            id: null,
            userCode: '',
            email: '',
            password: '',
            unitid: null,
            zoneid: null,
            fullName: '',
            photoUrl: '',
            permissionGroupId: null,
            roleid: null,
            userType: '',
            phone: ''
        };
        this.updatemode = false;
        this.submitted = false;
    }

    loadRoles() {
        this.showLoader = true;
        let usertype = this.userStore?.user()?.user?.userType || '';
        const allowedProjectIds = this.userStore?.user()?.userContext?.Projects?.map((p) => p.Id) ?? [];
        this.http.get<any>(`${this.apiUrl}/api/v1/roles`).subscribe({
            next: (res) => {
                // this.roles = res?.data || [];
                // this.showLoader = false;

                const isSuperAdmin = usertype === 'SUPER_ADMIN';
                const allowedIds = allowedProjectIds || [];

                let roles = res?.data ?? [];

                if (!isSuperAdmin) {
                    roles = roles.filter((role : any) => !role.roleName?.toLowerCase().includes('super admin'));
                    // 1️⃣ Filter projects inside each role
                    roles.forEach((role: any) => {
                        role.projects = (role.projects ?? []).filter((p: any) => allowedIds.includes(p.projectId));
                    });

                    // 2️⃣ Remove roles with no projects left
                    roles = roles.filter((role: any) => (role.projects ?? []).length > 0);
                }

                this.roles = roles;
                this.showLoader = false;
            },
            error: (err) => {
                this.showLoader = false;
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load roles.' });
            }
        });
    }

    submitUser() {
        this.submitted = true;

        if (this.userStore?.user()?.user?.userType !== 'SUPER_ADMIN') {
            if (!this.user.roleid) {
                this.messageService.add({
                    severity: 'warn',
                    summary: 'Validation',
                    detail: 'Please select Role'
                });
                return;
            }
        }

        // Check required fields
        if (!this.user.userCode || !this.user.email || (!this.updatemode && !this.user.password) || !this.user.fullName) {
            let emptyFields = [];
            if (!this.user.userCode) emptyFields.push('User Code');
            if (!this.user.email) emptyFields.push('Email');
            if (!this.updatemode && !this.user.password) emptyFields.push('Password');
            if (!this.user.fullName) emptyFields.push('Full Name');

            this.messageService.add({
                severity: 'warn',
                summary: 'Validation',
                detail: `Please fill: ${emptyFields.join(', ')}`
            });

            // Focus first empty field
            if (!this.user.userCode) this.userCodeInput.nativeElement.focus();
            else if (!this.user.email) this.emailInput.nativeElement.focus();
            else if (!this.updatemode && !this.user.password) this.passwordInput.nativeElement.focus();
            else if (!this.user.fullName) this.fullNameInput.nativeElement.focus();

            return;
        }

        this.showLoader = true;

        const payload = { ...this.user, createdby: this.userStore?.user()?.user?.id, sendMail: this.sendMail, clientDomain: window.location.origin + '/unifillerp' };
        console.log('payload to update', payload);

        if (this.updatemode) {
            this.http.put(`${this.apiUrl}/api/v1/identity/user`, payload).subscribe({
                next: (res: any) => {
                    console.log('upadte result', res);
                    this.showLoader = false;
                    if (res.success) this.messageService.add({ severity: 'success', summary: 'Updated', detail: res.message });
                    else this.messageService.add({ severity: 'error', summary: 'Error', detail: res.message });
                },
                error: () => {
                    this.showLoader = false;
                    this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Update failed' });
                }
            });
        } else {
            this.http.post(`${this.apiUrl}/api/v1/identity/register`, payload).subscribe({
                next: (res: any) => {
                    this.showLoader = false;
                    if (res.success) {
                        this.messageService.add({ severity: 'success', summary: 'Success', detail: res.message });
                        this.resetForm();
                    } else {
                        this.messageService.add({ severity: 'error', summary: 'Error', detail: res.message });
                    }
                },
                error: () => {
                    this.showLoader = false;
                    this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Registration failed' });
                }
            });
        }
    }
}
