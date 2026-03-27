

import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TableModule } from 'primeng/table';
import { InputTextModule } from 'primeng/inputtext';
import { IconFieldModule } from 'primeng/iconfield';
import { InputIconModule } from 'primeng/inputicon';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { DatePickerModule } from 'primeng/datepicker';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';
// Import your Form component here
import { MachineComplainForm } from '../machine-complain-form/machine-complain-form';
// Import Service and Interfaces
import { MachineComplainI, MachineComplainService, MachineComplainViewI } from '../../../service/machine-complain-service';
import { environment } from 'src/environments/environment';
import { HttpClient } from '@angular/common/http';
import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';
import { Csloader } from "@/elements/cloader/csloader/csloader";

@Component({
  selector: 'app-machine-complain',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    TableModule,
    InputTextModule,
    IconFieldModule,
    InputIconModule,
    ButtonModule,
    DialogModule,
    DatePickerModule,
    ToastModule,
    MachineComplainForm,
    Csloader
],
  providers: [], // Added for messages
  templateUrl: './machine-complain.html',
  styleUrls: ['./machine-complain.scss']
})
export class MachineComplain implements OnInit {

  // Data Arrays
  originalRows: MachineComplainViewI[] = [];
  viewrows: MachineComplainViewI[] = [];
  apiUrl = environment.productionApiUrl;
      protected userStore = inject(UserStore);
  // Dialog State
  showForm: boolean = false;
  selectedRow: MachineComplainI | null = null;
  isEditMode = false;

  // Date Filters
  fromDate: Date | null = null;
  toDate: Date | null = null;
loading = false;

  constructor(
    private machineComplainService: MachineComplainService,
    private messageService: MessageService,
    private http: HttpClient,
  ) {}

  ngOnInit(): void {
    this.loadData();
  }



  // loadData() {
  //   this.machineComplainService.getWithDetails().subscribe({
  //     next: (data) => {
  //       console.log("data of complain",data)
  //       this.originalRows = data;
  //       this.viewrows = [...data];
  //     },
  //     error: (err) => this.handleError(err, 'loading data')
  //   });
  // }


loadData() {
  this.loading = true;
  this.machineComplainService.getWithDetails().subscribe({
    next: (data) => {
      console.log("machinecomplaindata",data)
      const enrichedData = data.map((r: any) => ({
        ...r,
        agingText: this.computeAging(r.createdDate, r.repairEndTime)
      }));

      this.originalRows = enrichedData;
      this.viewrows = [...enrichedData];
        this.loading = false;

    },
    error: (err) => {this.handleError(err, 'loading data'); this.loading = false;},
  });
}




private computeAging(createdDate: string, repairEndTime?: string): string {
  const start = new Date(createdDate).getTime();
  const end = repairEndTime ? new Date(repairEndTime).getTime() : Date.now();

  let diffMs = end - start;

  const minutes = Math.floor(diffMs / (1000 * 60));
  const hours = Math.floor(minutes / 60);
  const days = Math.floor(hours / 24);
  const years = Math.floor(days / 365);

  const remDays = days % 365;
  const remHours = hours % 24;
  const remMinutes = minutes % 60;

  const parts = [];
  if (years) parts.push(`${years}y`);
  if (remDays) parts.push(`${remDays}d`);
  if (remHours) parts.push(`${remHours}h`);
  if (remMinutes) parts.push(`${remMinutes}m`);

  return parts.join(' ');
}








  deleteRow(compId: number) {
    if (!confirm('Are you sure you want to delete this record?')) return;

    this.machineComplainService.delete(compId).subscribe({
      next: () => {
        this.messageService.add({ severity: 'success', summary: 'Deleted', detail: 'Record deleted successfully.' });
        this.loadData();
      },
      error: (err) => this.handleError(err, 'deleting')
    });
  }

  // --- FILTERS ---

  filterByDateRange() {
    if (!this.fromDate && !this.toDate) {
      this.viewrows = [...this.originalRows];
      return;
    }

    const from = this.fromDate ? new Date(this.fromDate) : null;
    const to = this.toDate ? new Date(this.toDate) : null;

    if (to) to.setHours(23, 59, 59, 999);

    this.viewrows = this.originalRows.filter(row => {
      const issueDate = new Date(row.issueDate);
      if (from && issueDate < from) return false;
      if (to && issueDate > to) return false;
      return true;
    });
  }

  clearDateFilter() {
    this.fromDate = null;
    this.toDate = null;
    this.viewrows = [...this.originalRows];
  }

  onGlobalFilter(dt: any, event: Event) {
    const input = event.target as HTMLInputElement | null;
    dt.filterGlobal(input?.value ?? '', 'contains');
  }

  // --- DIALOG HANDLERS ---

  openForm() {
    this.isEditMode = false;
    this.selectedRow = null; // Clear data for create
    this.showForm = true;
  }

  editRow(row: MachineComplainI) {
    this.isEditMode = true;
    this.selectedRow = { ...row }; // Clone data for edit
    this.showForm = true;
  }

  onFormSaved() {
    // Called when the child form emits (saved)
    this.showForm = false;
    this.loadData();
  }

  // --- HELPERS ---

  handleError(err: any, action: string) {
    console.error(`Error ${action}:`, err);
    this.messageService.add({ severity: 'error', summary: 'Error', detail: `Failed to ${action}.` });
  }
}