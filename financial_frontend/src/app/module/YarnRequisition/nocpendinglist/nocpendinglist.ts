import { statusMap, statusOptions } from '@/module/Fucntions/CommonFucntions/CommonFucntions';

import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, inject, Input, SimpleChanges } from '@angular/core';
import { FormGroup, FormsModule } from '@angular/forms';
import { ConfirmationService, MessageService, SharedModule } from 'primeng/api';
import { environment } from 'src/environments/environment';
import { Dialog } from 'primeng/dialog';
import { Tooltip } from 'primeng/tooltip';
// import { Reportview } from '../../reportview/reportview';
import { ConfirmDialog } from 'primeng/confirmdialog';
import { TableModule } from 'primeng/table';
// import { SpForm } from '../sp-form/sp-form';
import { Select } from 'primeng/select';
import { Textarea } from 'primeng/textarea';
import { computeAging } from '@/module/Fucntions/Aging';
import { IconField } from 'primeng/iconfield';
import { InputIcon } from 'primeng/inputicon';
import { Button, ButtonDirective } from 'primeng/button';

import { InputTextModule } from 'primeng/inputtext';
import { IconFieldModule } from 'primeng/iconfield';
import { InputIconModule } from 'primeng/inputicon';
import { DatePicker } from 'primeng/datepicker';
import { Nocform } from '../nocform/nocform';

@Component({
    selector: 'app-nocpendinglist',
    imports: [CommonModule, FormsModule, SharedModule, InputTextModule, IconFieldModule, InputIconModule, ConfirmDialog, TableModule, Select, IconField, InputIcon, Button, DatePicker, ButtonDirective, Dialog, Nocform],
    templateUrl: './nocpendinglist.html',
    styleUrl: './nocpendinglist.scss',
    providers: [ConfirmationService]
})
export class Nocpendinglist {
    statusOptions = statusOptions;

    yarnnoclist: any[] = [];
    showPartPopup = false;
    selectedPart: any = {};
    nocformdialog = false;

    userStore = inject(UserStore);
    public user = this.userStore?.user()?.user;
    showApprovalDialog = false;
    selectedNoc: any = null;

    selectedStatus: string = '';

    private apiUrl = environment.productionApiUrl;
    repairInfo: any | null = null; // will store the response from backend
    showDetails = false;
    selectedRow: any = null;
    showreportDialog = false;

    showStoreFormDialog = false;

    showRejectDialog = false;
    rejectRemarks = '';
    pendingRejectItem: any = null;

    showRejectForm = false;
    rejectedItem: any = null;

    approvalType = '';
    approvalTypeColumn = '';

    // Date range filter
    fromDate: Date | null = null;
    toDate: Date | null = null;

    selectedApprovalType: string | null = null;

    // Keep a copy of original data
    originalRepairInfo: any[] = [];

    constructor(
        private http: HttpClient,
        private msg: MessageService,
        private confirmationService: ConfirmationService
    ) {}

    ngOnChanges(changes: SimpleChanges): void {
        // this.loadYarnNocList();
        console.log('approval type', this.approvalType);
    }

    ngOnInit(): void {
        this.loadYarnNocApprovalType();
        // this.loadYarnNocList();
    }

    formatDateTimeLocal(date: string | Date): string {
        if (!date) return this.getCurrentDateTimeLocal(); // fallback to now if null
        const d = new Date(date);
        const pad = (n: number) => n.toString().padStart(2, '0');

        const year = d.getFullYear();
        const month = pad(d.getMonth() + 1);
        const day = pad(d.getDate());
        const hours = pad(d.getHours());
        const minutes = pad(d.getMinutes());

        return `${year}-${month}-${day}T${hours}:${minutes}`;
    }

    getCurrentDateTimeLocal(): string {
        const now = new Date();

        // Get components with leading zeros
        const year = now.getFullYear();
        const month = String(now.getMonth() + 1).padStart(2, '0'); // Months are 0-indexed
        const day = String(now.getDate()).padStart(2, '0');
        const hours = String(now.getHours()).padStart(2, '0');
        const minutes = String(now.getMinutes()).padStart(2, '0');

        // Format: YYYY-MM-DDTHH:MM
        return `${year}-${month}-${day}T${hours}:${minutes}`;
    }

    updateNocStatus(noc: any) {
        console.log('noc', noc);
        this.chnageApprovalType(noc.NocId, noc.approvalType, noc);
    }

    chnageApprovalType(nocid: number, approvalType: string, data: any) {
        const payload = {
            createdby: this.user?.id,
            nocid: nocid,
            approvalType: data[this.approvalTypeColumn],
            usertype: this.approvalType
        };

        console.log('payload to update', payload);
        this.http.post<any>(`${this.apiUrl}/api/v1/nocform/nocapprovalchange`, payload).subscribe({
            next: (data) => {
                this.loadYarnNocList(this.approvalType);
                this.msg.add({
                    severity: data?.success ? 'success' : 'warn',
                    summary: data?.success ? 'Success' : 'Warning',
                    detail: data?.message || 'Operation completed'
                });
            },
            error: (err) => {
                this.msg.add({
                    severity: 'error',
                    summary: 'Error',
                    detail: 'Failed to load yarn noc list'
                });
            }
        });
    }

    loadYarnNocApprovalType() {
        this.http.get<any>(`${this.apiUrl}/api/v1/styleandnoc/getnocapprovaltype/${this.user?.id}`).subscribe({
            next: (data) => {
                this.approvalType = data?.ApprovalType;
                console.log('yarn noc approval', data);
                if (data?.ApprovalType === 'DGM_TECH') this.approvalTypeColumn = 'DGMTechapprovalStatus';
                if (data?.ApprovalType === 'YC') this.approvalTypeColumn = 'YCapprovalStatus';

                this.loadYarnNocList(data?.ApprovalType);
            },
            error: (err) => {
                this.msg.add({
                    severity: 'error',
                    summary: 'Error',
                    detail: 'Failed to load yarn noc list'
                });
            }
        });
    }

    loadYarnNocList(type?: string) {
        const params: any = {};
        if (type) {
            params.approvalType = type;
        }
        this.http.get<any>(`${this.apiUrl}/api/v1/styleandnoc`, { params }).subscribe({
            next: (data) => {
                let syarnnoclist = data.map((r: any) => {
                    let waitingForKey = '';

                    // Example logic
                    
                    if (r.YCapprovalStatus !== 'APPROVED') {
                        waitingForKey = 'WAITING_FOR_YC';
                    } else if (r.DGMTechapprovalStatus !== 'APPROVED') {
                        waitingForKey = 'WAITING_FOR_DGM';
                    } else {
                        waitingForKey = 'FULLY_APPROVED';
                    }

                    return {
                        ...r,
                        aging: computeAging(r.KnittStartDate, r.RequisitionDate),
                        waitingFor: statusMap[waitingForKey].label,
                        waitingColor: statusMap[waitingForKey].color
                    };
                });
                this.originalRepairInfo = syarnnoclist; // ✅ store original
                this.yarnnoclist = syarnnoclist;

                console.log('yarn noc list', syarnnoclist);
            },
            error: (err) => {
                this.msg.add({
                    severity: 'error',
                    summary: 'Error',
                    detail: 'Failed to load yarn noc list'
                });
            }
        });
    }

    editNoc(item: any) {
        console.log('selcted noc', item);
        this.selectedNoc = item;
        this.nocformdialog = true;
    }

    closeDialog() {
        this.showDetails = false;
        this.selectedNoc = null;
    }

    onFormSaved() {
        this.showDetails = false;
        this.loadYarnNocList();
    }

    filterByDateRange() {
        const from = this.fromDate ? new Date(this.fromDate) : null;
        const to = this.toDate ? new Date(this.toDate) : null;
        if (to) to.setHours(23, 59, 59, 999);

        this.applyAllFilters();
    }

    applyDropdownFilters() {
        this.applyAllFilters();
    }

    onGlobalFilter(dt: any, event: Event) {
        const value = (event.target as HTMLInputElement)?.value || '';
        dt.filterGlobal(value, 'contains');
    }

    clearFilters() {
        this.fromDate = null;
        this.toDate = null;
        this.selectedStatus = '';
        this.selectedApprovalType = null;

        this.yarnnoclist = [...this.originalRepairInfo]; // ✅ correct
    }

    private applyAllFilters() {
        let filtered = [...this.originalRepairInfo];

        // ✅ Filter by Status
        if (this.selectedStatus) {
            filtered = filtered.filter((item) => item.NocStatus === this.selectedStatus);
        }

        // ✅ Filter by Date Range
        if (this.fromDate || this.toDate) {
            filtered = filtered.filter((item) => {
                if (!item.RequisitionDate) return false;

                const reqDate = new Date(item.RequisitionDate);

                if (this.fromDate && reqDate < new Date(this.fromDate)) return false;

                if (this.toDate) {
                    const to = new Date(this.toDate);
                    to.setHours(23, 59, 59, 999);
                    if (reqDate > to) return false;
                }

                return true;
            });
        }

        // ✅ Filter by Approval Type
        if (this.selectedApprovalType) {
            filtered = filtered.filter((item) => item.ApprovalType === this.selectedApprovalType);
        }

        this.yarnnoclist = filtered;
    }

    toggleSpare(repair: any) {
        repair.__expanded = !repair.__expanded;
    }
}
