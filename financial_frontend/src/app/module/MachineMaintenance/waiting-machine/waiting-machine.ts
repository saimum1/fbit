import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { DialogModule } from 'primeng/dialog';
import { MachineDetails } from '../machine-details/machine-details'; 
import { environment } from 'src/environments/environment';
import { Observable } from 'rxjs';
import { Toast } from "primeng/toast";
import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';

// Matching Backend RepairTicket Model
export interface RepairTicketI {
  compId: number;

  issueDate?: string;
  assignDate?: string;
  zoneId?: number;
  zoneName?: string;

  machineId?: number;
  machineCode?: string;
  machineKey?: string;
  machineStatus?: string;

  // 🔹 ADDED (missing but used / returned by API)
  brand?: string | null;
  model?: string | null;
  gauge?: string | null;
  internalSlNo?: string | null;
  origin?: string | null;
  purchaseDate?: string | null;

  operatorId?: number;
  operatorName?: string;

  shift?: string;
  issueType?: string;
  issueDescription?: string;
  status?: string;
  technicianName?: string | null;
  techResponsId?: number;
  techAssignedId?: number;
  techAssignedName?: string;
  techInChargeId?: number;

  repairStartTime?: string | null;
  repairEndTime?: string | null;
  repairRemarks?: string | null;

  crDt?: string;
  totalDownTime?: string | null;
  unitName?: string | null;
  unitId?: number | null;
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
  machineCode?: string;
  machineKey?: string;
  machineStatus?: string;
  brand?: string | null;
  model?: string | null;
  gauge?: string | null;
  internalSlNo?: string | null;
  origin?: string | null;
  purchaseDate?: string | null;
  unitName?: string | null;
  unitId?: number | null;
}

@Component({
  selector: 'waitingmachine',
  standalone: true,
  imports: [CommonModule, DialogModule, MachineDetails],
  templateUrl: './waiting-machine.html',
  styleUrls: ['./waiting-machine.scss']
})
export class WaitingMachine implements OnInit {

  apiUrl = environment.productionApiUrl;
  machines: RepairTicketI[] = [];
  showDetails = false;
  selectedMachine: MachineDetailsVM | null = null;

      userStore = inject(UserStore);
    public user =this.userStore?.user()?.user

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.loadWaitingMachines();
  }

  loadWaitingMachines() {
     const unitid = this.user?.unitId?.toString() ?? '';
     const userType = this.user?.userType?.toString() ?? '';

     console.log("unitid",unitid)
    this.http.get<RepairTicketI[]>(`${this.apiUrl}/api/v1/WaitingMachine`, { params: { status: 'Waiting', areaid: unitid ,usertype: userType } }).subscribe({
      next: data => {
        console.log("waiting data", data);
        this.machines = data;
      },
      error: err => console.error('Failed to load waiting machines', err)
    });
  }

  openDetails(item: RepairTicketI) {
  console.log('data selected', item);

  this.selectedMachine = {
    compId: item.compId,

    // Existing interface fields
    unit: item.unitName?.toString() ?? 'N/A',          // no unit in API yet
    zone: item.zoneName ?? 'N/A',

    GG: item.gauge ?? 'N/A',
    machineId: item.machineCode ?? item.machineId?.toString() ?? 'N/A',
    mcBrand: item.brand ?? 'N/A',
    factorySerial: item.internalSlNo ?? 'N/A',
    machineKey: item.machineKey ?? 'N/A',
    issueType: item.issueType ?? 'N/A',
    issueDescription: item.issueDescription ?? 'N/A',
    shift: item.shift ?? 'N/A',

    technicianName: item.techAssignedName ?? 'N/A',
    operatorName: item.operatorName ?? 'N/A',

    issueRaisedTime: item.issueDate ?? 'N/A',
    status: item.status ?? 'N/A',

    startTime: item.repairStartTime ?? 'N/A',
    endTime: item.repairEndTime ?? 'N/A',

    // Derived fields
    punchIn: item.repairStartTime ?? null,
    punchOut: item.repairEndTime ?? null,

    page: 'waiting'
  };

  this.showDetails = true;
}


  // Called when child updates database
  onFormSaved() {
    this.showDetails = false;
    this.loadWaitingMachines(); // Refresh the list
  }

  closeDialog() {
    this.showDetails = false;
    this.selectedMachine = null;
  }
}