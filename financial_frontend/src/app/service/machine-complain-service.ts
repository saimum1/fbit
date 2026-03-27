import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

export interface MachineComplainI {
  compId: number;

  unitId?: number;
  issueDate?: string;
  zoneId?: number;
  machineID?: number;
  operatorId?: number;

  shift?: string;
  issueType?: string;
  issueDescription?: string;
  status?: string;

  techResponsId?: number;
  techInChargeId?: number;
  techAssignedId?: number;
  techAssignedName?: string;

  repairStartTime?: string;
  repairEndTime?: string;
  totalDownTime?: string;

  repairRemarks?: string;

  isActive: boolean;

  crDt?: string;
  crBy?: string;
  editDt?: string;
  editBy?: string;
}

export interface MachineComplainViewI {
  compId: number;
  issueDate: string;
IssueDate: string;
  unitId: number;
  unitName: string;

  zoneId: number;
  zoneName: string;
    
  machineId: number;
  machineCode: string;

  operatorId: number;
  operatorName: string;

  shift: string;
  issueType: string;
  issueDescription: string;
  status: string;
  techResponsId: number;
  techInChargeId: number;
  techAssignedId: number;
  techAssignedName: string;
  assignDate: string;
  repairStartTime: string;
  repairEndTime: string;
  totalDownTime: string;
  repairRemarks: string;
  createdBy: string;
  editedBy: string;
  createdDate: string;
  editedDate: string;
  displaySlNo:number;
}


@Injectable({
  providedIn: 'root'
})
export class MachineComplainService {
  
  private apiUrl = environment.productionApiUrl + '/api/v1/MachineComplain';
  // private apiUrl = environment.productionApiUrl + '/api/v1/MachineComplain';
  //private apiUrlActive = 'http://localhost:5006/api/v1/MachineComplain/active';

  constructor(private http: HttpClient) {}

  getAll(): Observable<MachineComplainI[]> {
    return this.http.get<MachineComplainI[]>(this.apiUrl);
  }

  getActive(): Observable<MachineComplainI[]> {
    return this.http.get<MachineComplainI[]>(`${this.apiUrl}/active`);
  }

  getWithDetails() {
    return this.http.get<MachineComplainViewI[]>(
      `${this.apiUrl}/with-details`
    );
  }


  create(data: Partial<MachineComplainI>): Observable<any> {
    return this.http.post(this.apiUrl, data);
  }

  getById(compId: number): Observable<MachineComplainI> {
    return this.http.get<MachineComplainI>(`${this.apiUrl}/${compId}`);
  }

  update(compId: number, data: MachineComplainI): Observable<any> {
    return this.http.put(`${this.apiUrl}/${compId}`, data);
  }

  delete(compId: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${compId}`);
  }
}