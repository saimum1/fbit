import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { TableModule } from 'primeng/table';
import { DialogModule } from 'primeng/dialog';
import { ButtonModule } from 'primeng/button';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { ToastModule } from 'primeng/toast'; // <-- IMPORT THIS INSTEAD OF MessagesModule
import { ConfirmationService, MessageService } from 'primeng/api';
import { Csloader } from '@/elements/cloader/csloader/csloader';
import { environment } from 'src/environments/environment';
import { Tooltip } from "primeng/tooltip";
import { IconField } from "primeng/iconfield";
import { InputIcon } from "primeng/inputicon";
import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';
import { Select } from "primeng/select";
import { FormsModule } from '@angular/forms';


@Component({
  selector: 'app-approvalsettings',
  imports: [
     CommonModule,
     TableModule,
     DialogModule,
     Csloader,
     ButtonModule,
     ConfirmDialogModule,
     ToastModule,
     Tooltip,
     IconField,
     Select,
     FormsModule 
 ],
   providers: [ConfirmationService, MessageService],
  templateUrl: './approvalsettings.html',
  styleUrl: './approvalsettings.scss',
})
export class Approvalsettings implements OnInit {



  apiUrl = environment.productionApiUrl;
  users: any[] = [];
  usersApprovalType: any[] = [
    { label: 'Select', value: 'null' },
    { label: 'YC', value: 'YC' },
    { label: 'DGM(TECH)', value: 'DGM_TECH' },
    { label: 'AGM(TECH)', value: 'AGM_TECH' },
  ];
  selectedusers: any = null;
  showloader = false;
  showRegisterPopup: boolean = false;
  userStore = inject(UserStore);
  
 public user = this.userStore?.user();
 usertype=this.user?.user?.userType || '';
 allowedProjectIds = this.userStore?.user()?.userContext?.Projects?.map(p => p.Id) ?? [];
 role=this.user?.userContext?.Role?.Id || '';

  constructor(
    private http: HttpClient,
    private confirmationService: ConfirmationService,
    private messageService: MessageService
  ) {}

  ngOnInit() {
    this.loadUsers();
  }




  loadUsers() {
  
    this.showloader = true;
    this.http.get<any>(`${this.apiUrl}/api/v1/identity/user/byproduct`,{
      params: {
        productCode: 3012
      }
    })
      .subscribe({
        next: (res) => {
          console.log("dataloaded of users by product",res?.data)
          this.users = res?.data || [];
          this.showloader = false;
        },
        error: (err) => {
          console.error("Error fetching user list:", err);
          this.showloader = false;
          this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load users.' });
        }
      });
  }


  onGlobalFilter(table: any, event: Event): void {
  const input = event.target as HTMLInputElement;
  table.filterGlobal(input.value, 'contains');
}



onStatusChange(event: any ,userx: any , ) {
  console.log("user type",event.value, userx, this.user?.user?.id);




  const payload = {
    createdby: this.user?.user?.id,
    userid: userx.id,
    approvalType: event.value
  };

  console.log("payload for apporfval settings",payload)
        let url = `${this.apiUrl}/api/v1/nocform/nocapproval`
     
        this.http.post(url, payload).subscribe({
            next: (res: any) => {
                if (res.success) {
                    this.messageService.add({ severity: 'success', summary: 'Success', detail: 'Upated successfully' });
                } else {
                    this.messageService.add({ severity: 'error', summary: 'Error', detail: res.message });
                }
            },
            error: (err) => {
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to save data' });
                console.error(err);
            }
        });

        
}



}
