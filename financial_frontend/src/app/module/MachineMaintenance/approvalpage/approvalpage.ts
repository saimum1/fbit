import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, inject, Input, SimpleChanges } from '@angular/core';
import { FormGroup, FormsModule } from '@angular/forms';
import { ConfirmationService, MessageService, SharedModule } from 'primeng/api';
import { environment } from 'src/environments/environment';
import { Dialog } from 'primeng/dialog';
import { Tooltip } from 'primeng/tooltip';
import { Reportview } from '../reportview/reportview';
import { ConfirmDialog } from 'primeng/confirmdialog';
import { TableModule } from 'primeng/table';
import { SpForm } from '../sp-form/sp-form';
import { Select } from 'primeng/select';
import { Textarea } from 'primeng/textarea';
import { computeAging } from '@/module/Fucntions/Aging';
import { IconField } from "primeng/iconfield";
import { InputIcon } from "primeng/inputicon";
import { Button } from "primeng/button";

import { InputTextModule } from 'primeng/inputtext';
import { IconFieldModule } from 'primeng/iconfield';
import { InputIconModule } from 'primeng/inputicon';
@Component({
    selector: 'app-approvalpage',
    imports: [CommonModule, FormsModule, Dialog, Reportview, SharedModule,
           InputTextModule,
            IconFieldModule,
            InputIconModule, ConfirmDialog, TableModule, SpForm, Select, Textarea, IconField, InputIcon, Button],
    templateUrl: './approvalpage.html',
    styleUrl: './approvalpage.scss',
    providers: [ConfirmationService]
})
export class Approvalpage {
    showPartPopup = false;
    selectedPart: any = {};

    yesNoOptions = [
        { label: 'Yes', value: true },
        { label: 'No', value: false }
    ];

    storeOptions = []; // load from API

    categoryOptions = [
        { label: 'Technical Manager', value: 'TECHNICAL_MANAGER' },
        { label: 'Production Manager', value: 'PM' },
        { label: 'Tech DGM', value: 'DGM' }
    ];

    sprecCategoryOptions = [
        { label: 'Yes', value: true },
        { label: 'No', value: false }
    ];

    userStore = inject(UserStore);
    public user = this.userStore?.user()?.user;
     userType = this.user?.userType;
    showApprovalDialog = false;
    selectedRepair: any = null;

    selectedStatus: string = '';
    statusOptions = [
        { label: 'Pending', value: 'PENDING' },
        { label: 'Approved', value: 'APPROVED' },
        { label: 'Rejected', value: 'REJECTED' }
    ];

    actionOptions = [
        { label: 'Approval Status', value: 'APPS' },
        { label: 'Download', value: 'DOWNLOAD' },
        { label: 'Edit', value: 'EDIT' },
        { label: 'Delete', value: 'DELETE' },
        { label: 'Parts Info', value: 'PARTS_INFO' },
        { label: 'Parts Recieve', value: 'PARTS_RECIEVE' },
    ];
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

    unitOptions: any[] = [];

    showsparepartdialog = false;










    // Date range filter
fromDate: Date | null = null;
toDate: Date | null = null;

// Dropdown filters
selectedUnit: string= '' ;
selectedApprovalType: string | null = null;


approvalTypeOptions = [
    { label: 'Technical Officer', value: 'TECHNICAL_OFFICER' },
    { label: 'Tech In-Charge', value: 'TECH_IN_CHARGE' },
    { label: 'Production Manager', value: 'PM' },
    { label: 'DGM', value: 'DGM' },
    { label: 'Technical Manager', value: 'TECHNICAL_MANAGER' }
];

// Keep a copy of original data
originalRepairInfo: any[] = [];

    @Input() approvalType: string = '';
    @Input() approvalEmpId!: number;
    @Input() selectedcompid: string  = 'null';
    constructor(
        private http: HttpClient,
        private msg: MessageService,
        private confirmationService: ConfirmationService
    ) {}

    ngOnChanges(changes: SimpleChanges): void {
        // this.loadRepairInfo();
        console.log('approval type', this.approvalType,this.userType);
    }

    ngOnInit(): void {
        this.loadRepairInfo();
        this.loadUnits();
    }



    getActionOptionsByRole(approvalType: string): any[] {

  switch (approvalType) {

    // case 'TECH_IN_CHARGE':
    //   return this.actionOptions.filter(a =>
        
    //     ['APPS', 'DOWNLOAD', 'EDIT'].includes(a.value)
    //   );

    case 'TECH_IN_CHARGE':
  return this.actionOptions.filter(option => {
    if (option.value === 'EDIT') {
      return this.userStore.hasFunctionPermission('sparepart_create');
      // or 'sparepart_edit'
    }

    return ['APPS', 'DOWNLOAD'].includes(option.value);
  });


    case 'STORE_OFFICER':
      return this.actionOptions.filter(a =>
        ['PARTS_INFO'].includes(a.value)
      );

 


    default:
      return [];
  }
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

    //    loadRepairInfo() {
    //     var userId = this.user?.id ?? 0;
    //   this.http
    //     .get<any>(`${this.apiUrl}/api/v1/SpareParts/details`, { params: {
    //         approvalType: this.approvalType,
    //         userId:   userId.toString()
    //       }
    //     })
    //     .subscribe({
    //       // next: (data) => {
    //       //      this.repairInfo = data;
    //       //   console.log('Repair info loaded:ALL', data);
    //       // },`
    //       next: (data) => {
    //       this.repairInfo = data.map((r: any) => ({
    //         ...r,
    //     approvalCategories: this.mapApprovalCategories(r),
    //     showDropdown: false
    //   }));
    //   console.log('Repair info loaded:ALL', data);
    //   },
    //       error: (err) => {
    //         this.msg.add({
    //           severity: 'error',
    //           summary: 'Error',
    //           detail: 'Failed to load repair info',
    //         });
    //       }
    //     });
    // }

    loadRepairInfo() {
        const userId = this.user?.id ?? 0;
        //  const zoneId = this.user?.zoneId?.toString() ?? '';
        const params: any = {
        approvalType: this.approvalType,
        userId: userId.toString(),
        compId: this.selectedcompid
        };

        if (this.user?.unitId && this.user.unitId !== 0) {
        params.unitId = this.user.unitId;
        }
            console.log("compiddd",this.selectedcompid)
        this.http
            .get<any>(`${this.apiUrl}/api/v1/SpareParts/details`,{params})
            .subscribe({
                next: (data) => {
                    this.repairInfo = data.map((r: any) => {
                        // Compute aging based on compliandetails
                        const createdDate = r.compliandetails?.crDt || r.createdDate;
                        const repairEnd = r.repairEndTime || r.compliandetails?.repairEndTime;
                        let currentUserStatus = '';
                        switch (this.approvalType) {
                            case 'TECHNICAL_OFFICER':
                                currentUserStatus = r.technicalOfficerAppStatus;
                                break;

                            case 'TECH_IN_CHARGE':
                                currentUserStatus = r.techInChargeAppStatus;
                                break;
                            case 'PM':
                                currentUserStatus = r.pmApvStatus;
                                break;
                            case 'DGM':
                                currentUserStatus = r.dgmApvStatus;
                                break;
                            case 'TECHNICAL_MANAGER':
                                currentUserStatus = r.technicalManagerAppStatus;
                                break;
                        }
                        return {
                            ...r,
                            approvalCategories: this.mapApprovalCategories(r),
                            showDropdown: false,
                            aging: computeAging(createdDate, repairEnd),
                            
                            currentUserStatus,
                            technicianApprovalUI: this.resolveTechnicianApprovalUI(r)
                        };
                    });
                            this.originalRepairInfo = [...this.repairInfo];
                    console.log('Repair info loaded:ALL', this.repairInfo);
                },
                error: (err) => {
                    this.msg.add({
                        severity: 'error',
                        summary: 'Error',
                        detail: 'Failed to load repair info'
                    });
                }
            });
    }

    //  computeAging(createdDate: string, repairEndTime?: string): string {
    //     const start = new Date(createdDate).getTime();
    //     const end = repairEndTime ? new Date(repairEndTime).getTime() : Date.now();

    //     let diffMs = end - start;

    //     const minutes = Math.floor(diffMs / (1000 * 60));
    //     const hours = Math.floor(minutes / 60);
    //     const days = Math.floor(hours / 24);
    //     const years = Math.floor(days / 365);

    //     const remDays = days % 365;
    //     const remHours = hours % 24;
    //     const remMinutes = minutes % 60;

    //     const parts = [];
    //     if (years) parts.push(`${years}y`);
    //     if (remDays) parts.push(`${remDays}d`);
    //     if (remHours) parts.push(`${remHours}h`);
    //     if (remMinutes) parts.push(`${remMinutes}m`);

    //     return parts.join(' ');
    // }

    mapApprovalCategories(repair: any): string[] {
        const selected: string[] = [];

        if (repair.technicalManagerAppStatus) {
            selected.push('TECHNICAL_MANAGER');
        }

        if (repair.pmApvStatus) {
            selected.push('PM');
        }

        if (repair.dgmApvStatus) {
            selected.push('DGM');
        }

        return selected;
    }



    onActionSelection(item: any, event: Event | any) {
        const status = (event.target as HTMLSelectElement).value;
        if (!status) return;

        switch (status) {
            case 'EDIT':
                this.openSpareParts(item);
                break;
            case 'DOWNLOAD':
                this.openReport(item);
                break;
            case 'APPS':
                this.openApprovalDetails(item);  
                break;
            case 'PARTS_INFO':
                this.openStoreForm(item);  
                break;      
        }
        
    }

    onApprovalChange(item: any, event: Event | any) {
        const status = (event.target as HTMLSelectElement).value;
        if (!status) return;

        if (status === 'REJECTED') {
            this.pendingRejectItem = item;
            this.rejectRemarks = '';
            this.showRejectDialog = true;
            return;
        }


     

        if(this.approvalType === 'TECHNICAL_OFFICER' && status === 'APPROVED') {
            const partsValid = item?.spareParts?.every((part: any) => {
                        console.log("parts store",part)

                    if (part.availableINStore === true)  if(part.partsAvailableStore === null || part.partsAvailableStore === undefined || part.partsAvailableStore === '') return false  
                    if (part.availableINStore === false)if(part.revisedRemarkedby === null || part.revisedRemarkedby === undefined || part.revisedRemarkedby === '') return false
                    return true; 
                });

                if (!partsValid) {
                    this.msg.add({
                        severity: 'error',
                        summary: 'Error',
                        detail: 'Spare parts validation failed. Please check Parts Available or Remarks.'
                    })

                    this.confirmationService.confirm({
                        message: 'Spare parts validation failed. Please check Parts Available or Remarks',
                        header: 'Alert',
                        icon: 'pi pi-exclamation-triangle',
                            acceptLabel: 'Ok',
                            acceptVisible: true, 
                            rejectVisible: false 
                     
                    })
                    this.loadRepairInfo();  
               
                    return;
                }
            }




      
        


       let approvedatafnc=():void=>{

    
        const payload = {
            repairId: item.repairId,
            approvalType: this.approvalType,
            approvalStatus: status,
            approvalEmpId: this.user?.id
        };

        console.log('payload for approval', item);
        this.http.put(`${this.apiUrl}/api/v1/SpareParts/approval`, payload).subscribe({
            next: () => {
                this.msg.add({
                    severity: 'success',
                    summary: 'Success',
                    detail: `${status} updated successfully`
                });
                this.loadRepairInfo();
            },
            error: () => {
                this.msg.add({
                    severity: 'error',
                    summary: 'Error',
                    detail: 'Failed to update approval'
                });
                    this.loadRepairInfo();  

            }
        });
            }




                   if(status === 'APPROVED') {
            this.confirmationService.confirm({
                message: 'Are you sure you want to approve this item?',
                header: 'Confirmation',
                icon: 'pi pi-exclamation-triangle',
                acceptLabel: 'Yes',
                acceptVisible: true,
                rejectLabel: 'No',
                rejectVisible: true,
                accept: () => {
                    approvedatafnc();
                },
            })
        }else{
            approvedatafnc();
        }
    }

    loadUnits() {
        this.http.get<any[]>(`${this.apiUrl}/api/v1/unit/active`).subscribe((res) => {
            this.unitOptions = res.map((u) => ({
                label: u.unitName,
                value: u.unitId
            }));
        });
    }

    submitRejection() {
        if (!this.rejectRemarks.trim()) {
            this.msg.add({
                severity: 'warn',
                summary: 'Remarks Required',
                detail: 'Please enter rejection remarks'
            });
            return;
        }

        const payload = {
            repairId: this.pendingRejectItem.repairId,
            approvalType: this.approvalType,
            approvalStatus: 'REJECTED',
            approvalEmpId: this.user?.id,
            remarks: this.rejectRemarks
        };

        this.http.put(`${this.apiUrl}/api/v1/SpareParts/approvalreject`, payload).subscribe({
            next: () => {
                this.msg.add({
                    severity: 'success',
                    summary: 'Rejected',
                    detail: 'Repair rejected successfully'
                });

                this.showRejectDialog = false;
                this.pendingRejectItem = null;
                this.rejectRemarks = '';
                this.loadRepairInfo();
            },
            error: () => {
                this.msg.add({
                    severity: 'error',
                    summary: 'Error',
                    detail: 'Failed to reject'
                });
            }
        });
    }

    hasAnyRejection(repair: any): boolean {
        const r = repair;
        return !!(r.techInChargeRejectDate || r.technicalOfficerRejectDate || r.technicalManagerRejectDate || r.pmRejectDate || r.dgmRejectDate);
    }

    openRejectForm(item: any) {
        this.rejectedItem = item;
        this.showRejectForm = true;
    }

    openApprovalDetails(repair: any) {
        this.selectedRepair = repair;
        this.showApprovalDialog = true;
    }

    openReport(repair: any) {
        this.selectedRepair = repair;
        this.showreportDialog = true;
    }

    onFormsaved() {
        this.showRejectForm = false;
        this.showsparepartdialog = false;
        this.loadRepairInfo();
    }

    toggleDropdown(row: any, event: Event) {
        event.stopPropagation();
        row.showDropdown = !row.showDropdown;
    }

    // toggleOption(row: any, value: string, event: Event) {
    //   event.stopPropagation();

    //   row.approvalCategories ??= [];

    //   const i = row.approvalCategories.indexOf(value);
    //   i > -1
    //     ? row.approvalCategories.splice(i, 1)
    //     : row.approvalCategories.push(value);
    // }

    toggleOption(row: any, value: string, event: Event) {
        event.stopPropagation();

        row.approvalCategories ??= [];

        const isChecked = row.approvalCategories.includes(value);

        // Determine the current DB status for this approval type
        let currentStatus: string | null = null;
        switch (value) {
            case 'PM':
                currentStatus = row.pmApvStatus;
                break;
            case 'DGM':
                currentStatus = row.dgmApvStatus;
                break;
            case 'TECHNICAL_MANAGER':
                currentStatus = row.technicalManagerAppStatus;
                break;
            case 'TECHNICAL_OFFICER':
                currentStatus = row.technicalOfficerAppStatus;
                break;
            case 'TECH_IN_CHARGE':
                currentStatus = row.techInChargeAppStatus;
                break;
        }

        // If already APPROVED or REJECTED, block toggle
        if (currentStatus && currentStatus !== 'PENDING') {
            this.msg.add({
                severity: 'warn',
                summary: 'Cannot Change',
                detail: `${this.getLabel(value)} already ${currentStatus}`
            });
            return; // exit, no toggle or API call
        }

        // Toggle locally
        if (isChecked) {
            row.approvalCategories = row.approvalCategories.filter((v: string) => v !== value);
        } else {
            row.approvalCategories.push(value);
        }

        // Prepare payload for backend
        const payload = {
            repairId: row.repairId,
            approvalType: value,
            status: isChecked ? null : 'PENDING'
        };

        // Call backend only if allowed
        this.http.put(`${this.apiUrl}/api/v1/spareparts/set-waiting`, payload).subscribe({
            next: () => {
                this.msg.add({
                    severity: 'success',
                    summary: 'Updated',
                    detail: isChecked ? `${this.getLabel(value)} removed` : `${this.getLabel(value)} marked as waiting`
                });
            },
            error: () => {
                this.msg.add({
                    severity: 'error',
                    summary: 'Error',
                    detail: 'Failed to update approval status'
                });
            }
        });
    }

    getLabel(value: string): string {
        return this.categoryOptions.find((o) => o.value === value)?.label ?? value;
    }

    openStoreForm(repair: any) {
        console.log('strore data', repair);
        this.selectedRepair = repair;

        this.showStoreFormDialog = true;
    }

    saveStoreDetails() {
        if (!this.selectedRepair) return;

        const payload = {
            repairId: this.selectedRepair.repairId,
            spChallanNo: this.selectedRepair.storeDeliveryChallanNo,
            spIssuedBy: this.selectedRepair.storeSPIssuedPerson,
            userId: this.user?.id
        };

        console.log('store save payload', payload);
        this.http.put(`${this.apiUrl}/api/v1/SpareParts/store-details`, payload).subscribe({
            next: () => {
                this.msg.add({ severity: 'success', summary: 'Saved', detail: 'Store details updated successfully' });
                this.showStoreFormDialog = false;
                this.loadRepairInfo(); // refresh table
            },
            error: () => {
                this.msg.add({ severity: 'error', summary: 'Error', detail: 'Failed to save store details' });
            }
        });
    }

    onSPRecvChange(repair: any, event: Event) {
        const value = (event.target as HTMLSelectElement).value;
        this.confirmationService.confirm({
            message: 'Are you sure you want to update the SP Receive Category?',
            header: 'Confirm Update',
            icon: 'pi pi-exclamation-triangle',
            accept: () => {
                const parsedValue: boolean = value === 'true';
                var payload = {
                    repairId: repair.repairId,
                    spReceiveCategory: parsedValue,
                    userId: this.user?.id
                };
                console.log('recieving payload', payload);
                this.http.put(`${this.apiUrl}/api/v1/SpareParts/sp-receive-category`, payload).subscribe({
                    next: () => {
                        this.msg.add({ severity: 'success', summary: 'Updated', detail: 'SP Receive Category updated successfully' });
                        this.loadRepairInfo(); // refresh table
                    },
                    error: () => {
                        this.msg.add({ severity: 'error', summary: 'Error', detail: 'Failed to update SP Receive Category' });
                    }
                });
            },
            reject: () => {
                // this.msg.add({ severity: 'info', summary: 'Rejected', detail: 'You have rejected' });
            }
        });
    }

    hasApproval(stage: string): boolean {
        return this.selectedRepair?.approvalCategories?.includes(stage);
    }

    openPartPopup(part: any) {
        console.log('selcetd part', part);
        this.selectedPart = { ...part };
        this.showPartPopup = true;
    }

    // store parts
    savePartDetails() {
        if (!this.selectedPart) return;

        // Validate remarks if not available
        if (this.selectedPart.availableInHouse === false && !this.selectedPart.remarks?.trim()) {
            this.msg.add({
                severity: 'warn',
                summary: 'Validation',
                detail: 'Remarks are required if the part is not available in store.'
            });
            return;
        }

        const payload = {
            SparePartId: this.selectedPart.sparePartId,
            RepairId: this.selectedPart.repairId,
            PartId: this.selectedPart.partId,
            AvailableINStore: this.selectedPart.availableINStore,
            PartsAvailableStore: this.selectedPart.partsAvailableStore || null,
            Remarks: this.selectedPart.remarks || null,
            userId: this.user?.id
        };

        console.log('store parts details', payload, this.selectedPart);
        this.http.put(`${this.apiUrl}/api/v1/spareparts/partsupdate`, payload).subscribe({
            next: (res: any) => {
                this.msg.add({ severity: 'success', summary: 'Success', detail: res.message });
                // Optionally refresh the table
                this.loadRepairInfo();
                this.showPartPopup = false;
            },
            error: (err) => {
                this.msg.add({ severity: 'error', summary: 'Error', detail: 'Failed to save part details' });
            }
        });
    }

    private resolveTechnicianApprovalUI(repair: any) {
        const steps = [
            { key: 'techInChargeAppStatus', label: 'Tech In-Charge' },
            { key: 'technicalOfficerAppStatus', label: 'Technical Officer' },
            { key: 'technicalManagerAppStatus', label: 'Technical Manager' },
            { key: 'pmApvStatus', label: 'Production Manager' },
            { key: 'dgmApvStatus', label: 'DGM' }
        ];

        // 🔴 Rejection has highest priority
        for (const s of steps) {
            if (repair[s.key] === 'REJECTED') {
                return {
                    text: `Rejected by ${s.label}`,
                    bg: '#FEE2E2',
                    color: '#991B1B',
                    opacity: '1'
                };
            }
        }

        // 🟡 First REQUIRED & pending
        for (const s of steps) {
            const status = repair[s.key];

            // null = NOT REQUIRED → skip
            if (status === null) continue;

            if (status === 'PENDING') {
                return {
                    text: `Waiting for ${s.label}`,
                    bg: '#FEF3C7',
                    color: '#92400E',
                    opacity: '0.75'
                };
            }
        }

        // 🟢 All required approvals done
        return {
            text: 'Approved',
            bg: '#DCFCE7',
            color: '#166534',
            opacity: '1'
        };
    }





    openSpareParts(repair: any) {       
        this.selectedRepair = repair;
        this.showsparepartdialog = true;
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
    this.selectedUnit = '';
    this.selectedApprovalType = null;
    this.repairInfo = [...this.originalRepairInfo];
}

private applyAllFilters() {
    console.log("selected unit",this.selectedUnit,typeof(this.selectedUnit),this.originalRepairInfo);
    this.repairInfo = this.originalRepairInfo.filter(row => {
        console.log("new row",typeof(row?.compliandetails?.unitId))
        const crDate = new Date(row.compliandetails?.crDt || row.createdDate);
        if (this.fromDate && crDate < this.fromDate) return false;
        if (this.toDate && crDate > new Date(this.toDate.setHours(23, 59, 59, 999))) return false;

        if (this.selectedStatus && row.currentUserStatus !== this.selectedStatus) return false;

        if (this.selectedUnit && row?.compliandetails?.unitId !==  this.selectedUnit) return false;

        if (this.selectedApprovalType) {
            const approvalKeyMap: any = {
                TECHNICAL_OFFICER: 'technicalOfficerAppStatus',
                TECH_IN_CHARGE: 'techInChargeAppStatus',
                PM: 'pmApvStatus',
                DGM: 'dgmApvStatus',
                TECHNICAL_MANAGER: 'technicalManagerAppStatus'
            };
            const key = approvalKeyMap[this.selectedApprovalType];
            if (row[key] !== 'PENDING' && row[key] !== 'APPROVED') return false;
        }

        return true;
    });
}



toggleSpare(repair: any) {
  repair.__expanded = !repair.__expanded;
}


    
}
