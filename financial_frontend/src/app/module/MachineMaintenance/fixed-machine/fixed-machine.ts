

import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { DialogModule } from 'primeng/dialog';
import { MachineDetails } from '../machine-details/machine-details'; 
import { environment } from 'src/environments/environment';
import { Observable } from 'rxjs';
import { Toast } from "primeng/toast";
import { TableModule } from "primeng/table";
import { IconField } from "primeng/iconfield";

// Matching Backend RepairTicket Model
export interface RepairTicketI {
  compId: number;
  issueDate?: string;
  zoneId?: number;
  machineId?: number;
  machineCode?: string;
  operatorId?: number;
  operatorName?: string;
  zoneName?: string;
  shift?: string;
  issueType?: string;
  issueDescription?: string;
  status?: string;
  techResponsId?: number;
  repairStartTime?: string;
  repairEndTime?: string;
  crDt?: string;
  techassignedId?: number;
  techAssignedName?: string;
  assignDate?: string;
  fixedBy?: string;

}

// View Model for MachineDetails Component
export interface MachineDetailsVM {
  punchIn?: string | null;
  punchOut?: string | null;
  unit: string;
  zone: string;
  GG: string;
  machineId: string;
  mcBrand: string;
  factorySerial: string;
  issueType: string;
  issueDescription: string;
  shift: string;
  technicianName: string;
  operatorName: string;
  issueRaisedTime: string;
  status: string;
  startTime?: string;
  endTime?: string;
  compId?: number;
  page: string;
  totalDownTime?: string;
  repairRemarks?: string;
}

@Component({
  selector: 'app-fixed-machine',
  standalone: true,
  imports: [CommonModule, DialogModule,  TableModule, IconField],
    templateUrl: './fixed-machine.html',
    styleUrl: './fixed-machine.scss'
})


export class FixedMachine implements OnInit {

  apiUrl = environment.productionApiUrl;
  machines: RepairTicketI[] = []; 
  showDetails = false;
  selectedMachine: MachineDetailsVM | null = null;

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.loadFixedMachines();
  }

  loadFixedMachines() {
    this.http.get<RepairTicketI[]>(`${this.apiUrl}/api/v1/WaitingMachine`, { params: { status: 'Completed' } }).subscribe({
      next: data => {
        console.log("fixed  data", data);
        this.machines = data;
      },
      error: err => console.error('Failed to load waiting machines', err)
    });
  }

  openDetails(item: RepairTicketI) {
    this.http.get<RepairTicketI>(`${this.apiUrl}/api/v1/WaitingMachine/${item.compId}`).subscribe({
      next: data => {
        this.selectedMachine = {
          compId: data.compId, // ID for API calls
          unit: data.compId.toString(),
          zone: data.zoneName ?? data.zoneId?.toString() ?? 'N/A',
          GG: 'N/A',
          machineId: data.machineCode ?? data.machineId?.toString() ?? 'N/A',
          mcBrand: 'N/A',
          factorySerial: 'N/A',
          issueType: data.issueType ?? 'N/A',
          issueDescription: data.issueDescription ?? 'N/A',
          shift: data.shift ?? 'N/A',
          technicianName: data.techResponsId?.toString() ?? 'N/A',
          operatorName: data.operatorName ?? data.operatorId?.toString() ?? 'N/A',
          issueRaisedTime: data.issueDate ?? 'N/A',
          status: data.status ?? 'N/A',
          startTime: data.repairStartTime,
          endTime: data.repairEndTime,
          punchIn: data.status === 'InProgress' ? data.repairStartTime : null,
          punchOut: data.status === 'Completed' ? data.repairEndTime : null,
          page: 'waiting'
        };
        this.showDetails = true;
      },
      error: err => console.error('Failed to get details', err)
    });
  }

  // Called when child updates database
  onFormSaved() {
    this.showDetails = false;
    this.loadFixedMachines(); // Refresh the list
  }

  closeDialog() {
    this.showDetails = false;
    this.selectedMachine = null;
  }



    onGlobalFilter(dt: any, event: Event) {
    const input = event.target as HTMLInputElement | null;
    dt.filterGlobal(input?.value ?? '', 'contains');
  }
}