// import { Component } from '@angular/core';

// @Component({
//   selector: 'app-plan-information-page',
//   imports: [],
//   templateUrl: './plan-information-page.html',
//   styleUrl: './plan-information-page.scss',
// })
// export class PlanInformationPage {

// }



import {  Input, Output, EventEmitter, SimpleChanges, inject,Component  } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { ToastModule } from 'primeng/toast';
import { RadioButtonModule } from 'primeng/radiobutton';
import { HttpClient } from '@angular/common/http';
import { MessageService } from 'primeng/api';
import { environment } from 'src/environments/environment';
import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';
import { Select } from "primeng/select";

@Component({
  selector: 'app-plan-information-page',
  standalone: true,
  imports: [
    FormsModule,
    InputTextModule,
    ButtonModule,
    ToastModule,
    RadioButtonModule,
    CommonModule,
    Select
],
  templateUrl: './plan-information-page.html',
  styleUrls: ['./plan-information-page.scss'],
  providers: [MessageService]
})
export class PlanInformationPage {


   userStore = inject(UserStore);
    public user = this.userStore?.user()?.user;
    userId = this.user?.id ?? 0;

  @Input() selectedPlan: any = null;
  @Output() onSaved = new EventEmitter<void>();
  @Output() onClose = new EventEmitter<void>();

  showLoader = false;
  updateMode = false;
  apiUrl = environment.productionApiUrl;;
  unitOptions: any[] = [];
  constructor(private http: HttpClient, private messageService: MessageService) {}

  months = [
    { label: 'January', value: 'January' },
    { label: 'February', value: 'February' },
    { label: 'March', value: 'March' },
    { label: 'April', value: 'April' },
    { label: 'May', value: 'May' },
    { label: 'June', value: 'June' },
    { label: 'July', value: 'July' },
    { label: 'August', value: 'August' },
    { label: 'September', value: 'September' },
    { label: 'October', value: 'October' },
    { label: 'November', value: 'November' },
    { label: 'December', value: 'December' }
  ];


  productType = [
    { label: 'Knitting', value: '1' },
    { label: 'Woven', value: '2' },
  ];

  plan: any = {
    id: null,
    planName: '',
    shortName: '',
    industryProductType: '',
    linkWithRollupPlan: '',
    forecastStartMonth: '',
    year: new Date().getFullYear(),
    forecastLength: 1,
    forecastType: 'roll'
  };

  ngOnChanges(changes: SimpleChanges) {
    if (changes['selectedPlan'] && this.selectedPlan) {
      this.plan = { ...this.selectedPlan };
      this.updateMode = !!this.plan.id;
    } else {
      this.resetForm();
    }
  }



  ngOnInit() {
    this.loadUnits();
    this.loadProductType();
  }

    loadUnits(): void {
    this.http.get<any[]>(this.apiUrl+'/api/v1/unit').subscribe({
        next: res => {
          this.unitOptions = res.map(u => ({ label: u.unitName, value: u.unitId }));
        },
        error: err => console.error('Error loading units', err)
      });
    }


     loadProductType(): void {
    this.http.get<any[]>(this.apiUrl+'/api/v1/unit/allproduct').subscribe({
        next: res => {
          console.log("res forproduct",res)
          this.productType = res.map(u => ({ label: u.Gmttype, value: u.GmtTypeid }));
        },
        error: err => console.error('Error loading units', err)
      });
    }



submitProject() {

  if (!this.plan.planName.trim() || !this.plan.shortName.trim()) {
    this.messageService.add({
      severity: 'warn',
      summary: 'Validation',
      detail: 'Project Name and shortName is required.'
    });
    return;
  }

  this.showLoader = true;

const payload = {
  Name: this.plan.planName,
  ShortName: this.plan.shortName,
  ForeCastStartMonth: this.plan.forecastStartMonth,
  Flen: this.plan.forecastLength,
  Year: this.plan.year,
  LinkedwithRollupPlanId: this.plan.linkWithRollupPlan,
  IndustryProductTtype: this.plan.industryProductType,
  ForeCastType: this.plan.forecastType,
  CreatedBy: this.userId
};


  console.log("payload", payload);

  if (this.updateMode) {

    this.http.put(`${this.apiUrl}/api/v1/permissions/project/${this.plan.id}`, payload)
      .subscribe({
        next: () => this.handleSuccess('updated'),
        error: (err) => this.handleError(err, 'update')
      });

  } else {

    this.http.post(`${this.apiUrl}/api/v1/permissions/project`, payload)
      .subscribe({
        next: () => this.handleSuccess('created'),
        error: (err) => this.handleError(err, 'create')
      });

  }
}


  handleSuccess(action: string) {
    this.messageService.add({
      severity: 'success',
      summary: 'Success',
      detail: `Plan ${action} successfully.`
    });

    this.onSaved.emit();
    this.resetForm();
    this.showLoader = false;
  }

  handleError(err: any, action: string) {
    console.error(`Error ${action} plan:`, err);

    this.messageService.add({
      severity: 'error',
      summary: 'Error',
      detail: `Failed to ${action} plan.`
    });

    this.showLoader = false;
  }

  resetForm() {
    this.plan = {
      id: null,
      planName: '',
      shortName: '',
      industryProductType: '',
      linkWithRollupPlan: '',
      forecastStartMonth: '',
      year: new Date().getFullYear(),
      forecastLength: 1,
      forecastType: 'roll'
    };
    this.updateMode = false;
  }

  close() {
    this.onClose.emit();
  }
}
