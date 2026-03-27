import {
  Component,
  Input,
  Output,
  EventEmitter,
  OnChanges,
  SimpleChanges,
  inject
} from '@angular/core';

import { HttpClient } from '@angular/common/http';
import { ButtonModule } from 'primeng/button';
import { ConfirmationService, MessageService } from 'primeng/api';
import { environment } from 'src/environments/environment';
import { ConfirmDialog } from "primeng/confirmdialog";
import { Dialog } from "primeng/dialog";
import {  SpForm } from "../sp-form/sp-form";
import { TableModule } from "primeng/table";
import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';
import { CommonModule } from '@angular/common';

export interface MachineDetailsVM {
  compId?: number;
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
  punchIn?: string | null;
  punchOut?: string | null;
  startTime?: string;
  endTime?: string;
  machineKey?: string;
}

@Component({
  selector: 'app-machine-details',
  standalone: true,
  imports: [ButtonModule, ConfirmDialog, SpForm, Dialog, TableModule,CommonModule], 
  providers: [ConfirmationService],
  templateUrl: './machine-details.html'
})
export class MachineDetails implements OnChanges {

  @Input() item: any | null = null;
  @Input() pageType: string = '';
  @Output() saved = new EventEmitter<void>();
  @Output() refresh = new EventEmitter<void>();
  
  editingRepair: any = null;  

  
    userStore = inject(UserStore);
    public user =this.userStore?.user()?.user

repairInfo: any | null = null; 

  apiUrl = environment.productionApiUrl;
  showDetails = false;
  
  constructor(
    private http: HttpClient,
    private msg: MessageService,
    private confirmationService: ConfirmationService
  ) {}

  // 🔥 KEY PART
  ngOnChanges(changes: SimpleChanges): void {
      console.log('MachineDetails item updated:', this.item);
    if (changes['item'] && this.item) {
      console.log('MachineDetails item updated:', this.item);
      this.loadRepairInfo(); 
    }
  }

  private now(): string {
    return new Date().toISOString().slice(0, 16).replace('T', ' ');
  }


  punchInOut(type: string) {
    const allReceived = this.repairInfo.every((item:any) => item.isReceived === true);
    if(allReceived === false){
      this.msg.add({ severity: 'warn', summary: 'Please receive all parts before punching out' });
    }else{
  this.confirmationService.confirm({
    message: `Are you sure you want to  "${type}"?`,
    header: 'Confirm Deletion',
    icon: 'pi pi-exclamation-triangle',
    accept: () => {
      if (type === 'Punch In') {
        this.punchIn();
      } else if (type === 'Punch Out') {
        this.punchOut();
      }
      this.msg.add({ severity: 'info', summary: `${type} confirmed` });
      this.saved.emit();
    },
    reject: () => {
      // Do nothing on reject
      this.msg.add({ severity: 'info', summary: `${type} Cancelled` });

    }
  });
    }

console.log("punchinout",allReceived)

}


  punchIn(): void {
    if (!this.item?.compId) return;
    const time = this.now();
    console.log("punch in cal",this.user  )
    this.http
      .post(`${this.apiUrl}/api/v1/WaitingMachine/${this.item.compId}/punch-in`, {techId:this.user?.id})
      .subscribe({
        next: () => {
          this.item!.punchIn = time;
          this.item!.startTime = time;
          this.item!.status = 'InProgress';
          this.msg.add({ severity: 'success', summary: 'Job Started' });
          this.saved.emit();

          this.refresh.emit();
        }
      });
  }





  punchOut(): void {
    if (!this.item?.compId) return;

    const time = this.now();

    this.http
      .post(`${this.apiUrl}/api/v1/WaitingMachine/${this.item.compId}/punch-out`,  {techId:this.user?.id})
      .subscribe({
        next: () => {
          this.item!.punchOut = time;
          this.item!.endTime = time;
          this.item!.status = 'Completed';
          this.msg.add({ severity: 'success', summary: 'Job Completed' });
           this.saved.emit();

          this.refresh.emit();
        }
      });
  }




  hasAnyRejection(repair: any): boolean {
  const r = repair;
  console.log("repairinfo",r,!!(
    r.techInChargeRejectDate ||
    r.technicalOfficerRejectDate ||
    r.technicalManagerRejectDate ||
    r.pmRejectDate ||
    r.dgmRejectDate
  ))
  return !!(
    r.techInChargeRejectDate ||
    r.technicalOfficerRejectDate ||
    r.technicalManagerRejectDate ||
    r.pmRejectDate ||
    r.dgmRejectDate
  );
}




editRepair(repair: any) {
  console.log("editg replair info",repair,this.item)
  var data= {...repair,unit:this.item.unit,zone:this.item.zone,machineId:this.item.machineId,shift:this.item.shift};
  this.editingRepair = data;  // set repair info
  this.showDetails = true;       

}




 loadRepairInfo() {
  console.log("compoijnd", this.item);
  if (!this.item?.compId) return;

  this.http
    .get<any>(`${this.apiUrl}/api/v1/SpareParts/${this.item.compId}/details`)
    .subscribe({
      next: (data) => {
        this.repairInfo = data?.sort((a: { crDt: string }, b: { crDt: string }) => {
          return new Date(a.crDt).getTime() - new Date(b.crDt).getTime();
        });

          //  this.repairInfo = data; 
        console.log('Repair info loaded:', data);
      },
      error: (err) => {
        this.msg.add({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to load repair info',
        });
      }
    });
}




deleteRepair(repairid: number): void {
  this.confirmationService.confirm({
    message: 'Are you sure you want to delete this repair info?',
    header: 'Confirm Delete',
    icon: 'pi pi-exclamation-triangle',
    accept: () => {
      this.http
        .delete(`${this.apiUrl}/api/v1/SpareParts/${repairid}`)
        .subscribe({
          next: () => {
            this.msg.add({
              severity: 'success',
              summary: 'Deleted',
              detail: 'Repair info deleted successfully'
            });

            // remove deleted row from UI
            this.repairInfo = this.repairInfo.filter(
              (r: any) => r.repairId !== repairid
            );

            this.refresh.emit();
          },
          error: () => {
            this.msg.add({
              severity: 'error',
              summary: 'Error',
              detail: 'Failed to delete repair info'
            });
          }
        });
    }
  });
}






  openDetails () {  
    this.showDetails = true;
    this.loadRepairInfo();
  }



    onFormSaved() {
    this.showDetails = false;
  this.editingRepair = null;   // clear after edit
  this.refresh.emit();   
   
    }

    closeDialog() {
      this.showDetails = false;
    }
}
