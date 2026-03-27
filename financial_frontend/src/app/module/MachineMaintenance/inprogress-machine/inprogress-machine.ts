import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { DialogModule } from 'primeng/dialog';
import { MachineDetails } from '../machine-details/machine-details'; 
import { environment } from 'src/environments/environment';
import { Observable } from 'rxjs';
import { Toast } from "primeng/toast";
import { RepairTicketI } from '../waiting-machine/waiting-machine';
import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';
// Matching Backend RepairTicket Model
// export interface RepairTicketI {
//   compId: number;
//   issueDate?: string;
//   zoneId?: number;
//   machineId?: number;
//   machineCode?: string;
//   operatorId?: number;
//   operatorName?: string;
//   zoneName?: string;
//   shift?: string;
//   issueType?: string;
//   issueDescription?: string;
//   status?: string;
//   techResponsId?: number;
//   repairStartTime?: string;
//   repairEndTime?: string;
//   crDt?: string;
//   techassignedId?: number;
//   techAssignedName?: string;
//   assignDate?: string;

// }

// View Model for MachineDetails Component
export interface MachineDetailsVM {
  punchIn?: string | null;
  punchOut?: string | null;
  unit: string;
  zone: string;
  GG: string;
  machineId: string;
  machineCode: string; 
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
  machineKey?: string;
  machineStatus?: string;
  brand?: string | null;
  model?: string | null;
  gauge?: string | null;
  internalSlNo?: string | null;
  origin?: string | null;
}

@Component({
  selector: 'app-inprogress-machine',
  standalone: true,
  imports: [CommonModule, DialogModule, MachineDetails],
  templateUrl: './inprogress-machine.html',
  styleUrls: ['./inprogress-machine.scss']
})


export class InProgressMachine implements OnInit {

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
     const zoneId = this.user?.unitId?.toString() ?? '';
     const userType = this.user?.userType?.toString() ?? '';
     console.log("usert",userType)

    this.http.get<RepairTicketI[]>(`${this.apiUrl}/api/v1/WaitingMachine`, { params: { status: 'InProgress', areaid: zoneId, usertype: userType } }).subscribe({
      next: data => {
        console.log("inproeress  data", data);
        this.machines = data;
      },
      error: err => console.error('Failed to load waiting machines', err)
    });
  }

  // openDetails(item: RepairTicketI) {
  //   this.http.get<RepairTicketI>(`${this.apiUrl}/api/v1/WaitingMachine/${item.compId}`).subscribe({
  //     next: data => {
  //       this.selectedMachine = {
  //         compId: data.compId, // ID for API calls
  //         unit: data.compId.toString(),
  //         zone: data.zoneName ?? data.zoneId?.toString() ?? 'N/A',
  //         GG: 'N/A',
  //         machineId: data.machineCode ?? data.machineId?.toString() ?? 'N/A',
  //         mcBrand: 'N/A',
  //         factorySerial: 'N/A',
  //         issueType: data.issueType ?? 'N/A',
  //         issueDescription: data.issueDescription ?? 'N/A',
  //         shift: data.shift ?? 'N/A',
  //         technicianName: data.techResponsId?.toString() ?? 'N/A',
  //         operatorName: data.operatorName ?? data.operatorId?.toString() ?? 'N/A',
  //         issueRaisedTime: data.issueDate ?? 'N/A',
  //         status: data.status ?? 'N/A',
  //         startTime: data.repairStartTime,
  //         endTime: data.repairEndTime,
  //         punchIn: data.status === 'InProgress' ? data.repairStartTime : null,
  //         punchOut: data.status === 'Completed' ? data.repairEndTime : null,
  //         page: 'inprogress'
  //       };
  //       this.showDetails = true;
  //     },
  //     error: err => console.error('Failed to get details', err)
  //   });
  // }

  // Called when child updates database
 
 
 
   openDetails(item: RepairTicketI) {
  console.log('data selected', item);

  this.selectedMachine = {
    compId: item.compId,

    // Existing interface fields
    unit: item.unitName?? 'N/A',          // no unit in API yet
    zone: item.zoneName ?? 'N/A',

    GG: item.gauge ?? 'N/A',
    machineId: item.machineId?.toString() ?? 'N/A',
    machineCode: item.machineCode ?? 'N/A',
    mcBrand: item.brand ?? 'N/A',
    factorySerial: item.internalSlNo ?? 'N/A',

    issueType: item.issueType ?? 'N/A',
    issueDescription: item.issueDescription ?? 'N/A',
    shift: item.shift ?? 'N/A',
    machineKey: item.machineKey ?? 'N/A',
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
 
 
 
 
 
 
  onFormSaved() {
    this.showDetails = false;
    this.loadWaitingMachines(); // Refresh the list
  }

  closeDialog() {
    this.showDetails = false;
    this.selectedMachine = null;
  }
}