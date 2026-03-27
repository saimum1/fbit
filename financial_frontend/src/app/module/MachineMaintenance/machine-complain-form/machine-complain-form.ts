

import {
  Component, EventEmitter, Input, Output, OnInit, OnChanges,
  SimpleChanges, inject
} from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';

import { HttpClient } from '@angular/common/http';

// PrimeNG
import { SelectModule } from 'primeng/select';
import { ButtonModule } from 'primeng/button';
import { TextareaModule } from 'primeng/textarea';
import { ToastModule } from 'primeng/toast';
import { ConfirmationService, MessageService } from 'primeng/api';
import { FormsModule } from '@angular/forms';
import { ConfirmDialog } from 'primeng/confirmdialog';

import { environment } from 'src/environments/environment';
import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';
import { Fieldset } from "primeng/fieldset";

@Component({
  selector: 'app-machine-complain-form',
  standalone: true,
  imports: [
    FormsModule,
    ReactiveFormsModule,
    ButtonModule,
    SelectModule,
    TextareaModule,
    ToastModule,
    ConfirmDialog
],
  providers: [ConfirmationService],
  templateUrl: './machine-complain-form.html',
  styleUrls: ['./machine-complain-form.scss']
})
export class MachineComplainForm implements OnInit, OnChanges {

  /* ===================== BASICS ===================== */
  apiUrl = environment.productionApiUrl;
  userStore = inject(UserStore);
  user = this.userStore?.user()?.user;

  @Input() data: any = null;
  @Input() isEdit = false;
  @Output() saved = new EventEmitter<void>();

  form!: FormGroup;
  isLoading = false;
  isUpdateMode = false;
  isPopulating = false;
  isdisabled = false;

  /* ===================== DROPDOWNS ===================== */
  unitOptions: any[] = [];
  zoneOptions: any[] = [];
  machineOptions: any[] = [];
  operatorOptions: any[] = [];
  users: any[] = []; // technicians

  issueTypes = [
    { label: 'Production', value: 'Production' },
    { label: 'Mechanical', value: 'Mechanical' },
    { label: 'Electrical', value: 'Electrical' }
  ];

  shifts = [
    { label: 'Day', value: 'Day' },
    { label: 'Night', value: 'Night' }
  ];

  constructor(
    private fb: FormBuilder,
    private http: HttpClient,
    private messageService: MessageService
  ) {}

  /* ===================== LIFECYCLE ===================== */

  ngOnInit(): void {
    this.buildForm();
    this.setupListeners();
    this.loadUnits();
  }

  ngOnChanges(changes: SimpleChanges): void {
    this.isUpdateMode = this.isEdit;
    console.log("machinecomplaindataassa",this.data)
    if (!this.form) return;

    if (this.data && this.isUpdateMode && changes['data']) {
      this.populateEdit();
    }

    if (!this.isUpdateMode && changes['isEdit']) {
      this.resetForm();
    }
  }

  /* ===================== FORM ===================== */

  buildForm() {
    const now = new Date();
    now.setMinutes(now.getMinutes() - now.getTimezoneOffset());

    this.form = this.fb.group({
      unitId: [null, Validators.required],
      zoneId: [null, Validators.required],
      machineId: [null, Validators.required],
      shift: [null, Validators.required],
      issueType: [null, Validators.required],
      issueDate: [now.toISOString().slice(0, 16), Validators.required],
      issueDescription: ['', Validators.required],
      techassignedid: [null, Validators.required],
      operatorName: [null],
    });
  }

  /* ===================== LISTENERS ===================== */

setupListeners() {

  // ================= UNIT CHANGE =================
  this.form.get('unitId')?.valueChanges.subscribe((unitId) => {
    if (this.isPopulating) return;

    // reset everything below unit
    this.zoneOptions = [];
    this.machineOptions = [];
    this.operatorOptions = [];
    this.users = [];

    this.form.patchValue({
      zoneId: null,
      machineId: null,
      techassignedid: null
    });

    if (unitId) {
      this.loadZones(unitId); // ✅ THIS loads zones
    }
  });

  // ================= ZONE CHANGE =================
  this.form.get('zoneId')?.valueChanges.subscribe((zoneId) => {
    if (this.isPopulating) return;

    this.machineOptions = [];
    this.operatorOptions = [];
    this.users = [];

    this.form.patchValue({
      machineId: null,
      techassignedid: null
    });

    const unitId = this.form.get('unitId')?.value;

    if (unitId && zoneId) {
      this.loadMachinesOperators(zoneId); // ✅ machines only
      this.loadUsersByType('OPERATOR');   // ✅ operators
      this.loadUsersByType('TECHNICIAN'); // ✅ technicians
    }
  });
}


  /* ===================== LOADERS ===================== */

  loadUnits() {
    this.http.get<any[]>(`${this.apiUrl}/api/v1/unit/active`)
      .subscribe(res => {
        this.unitOptions = res.map(u => ({
          label: u.unitName,
          value: u.unitId
        }));
      });
  }

  loadZones(unitId: number) {
    this.http.get<any[]>(`${this.apiUrl}/api/v1/zone/by-unit/${unitId}`)
      .subscribe(res => {
        this.zoneOptions = res.map(z => ({
          label: z.zoneName,
          value: z.zoneId
        }));
      });
  }

  loadMachinesOperators(zoneId: number) {
    this.http.get<any>(`${this.apiUrl}/api/v1/dropdown/machine-operator/by-zone/${zoneId}`)
      .subscribe(res => {
        console.log("res for machines",res)
        this.machineOptions = res.machines.map((m: any) => ({
          label: `${m.text} - (${m.internalSlNo}) - ${m.machineKey}`,
          value: m.id
        }));
        // this.operatorOptions = res.operators.map((o: any) => ({
        //   label: o.text,
        //   value: o.id
        // }));
      });
  }

  loadUsersByType(type: 'OPERATOR' | 'TECHNICIAN') {
    const unitId = this.form.get('unitId')?.value;
    const zoneId = this.form.get('zoneId')?.value;
    if (!unitId ) return;

    const params = { unitId, zoneId, type };

    this.http.get<any>(`${this.apiUrl}/api/v1/MachineComplain/unitzoneuser`, { params })
      .subscribe(res => {
        console.log("new data user",res)
        const list = (res?.data || []).map((u: any) => ({
        label: `${u.fullName} (${u.userCode})`,
        value: u.id
      }));

      if (type === 'OPERATOR') {
        this.operatorOptions = list;
      } else {
        this.users = list; // technicians
      }
    });
  }

  /* ===================== EDIT ===================== */

  populateEdit() {
    const d = this.data;
    this.isPopulating = true;
    this.isdisabled = ['Completed', 'InProgress'].includes(d.status);

    this.loadZones(d.unitId);

    this.http.get<any>(`${this.apiUrl}/api/v1/dropdown/machine-operator/by-zone/${d.zoneId}`)
      .subscribe(res => {
        this.machineOptions = res.machines.map((m: any) => ({ label: `${m.text} - (${m.internalSlNo}) - ${m.machineKey}`, value: m.id }));
        // this.operatorOptions = res.operators.map((o: any) => ({ label: o.text, value: o.id }));

        const dt = new Date(d.issueDate);
        dt.setMinutes(dt.getMinutes() - dt.getTimezoneOffset());

        this.form.patchValue({
          unitId: d.unitId,
          zoneId: d.zoneId,
          machineId: d.machineId,
          // machineId:`${d.text} - (${d.internalSlNo}) - ${d.machineKey}`,
          operatorId: 1,
          operatorName: d.operatorName,
          shift: d.shift,
          issueType: d.issueType,
          issueDescription: d.issueDescription,
          issueDate: dt.toISOString().slice(0, 16),
          techassignedid: d.techAssignedId,
        });

        this.loadUsersByType('TECHNICIAN');
        this.loadUsersByType('OPERATOR'); 
        this.isPopulating = false;
      });
  }

  /* ===================== SAVE ===================== */

  save() {
    if (this.form.invalid) {
      this.messageService.add({ severity: 'warn', summary: 'Warning', detail: 'Fill all fields' });
      return;
    }

    const payload = {
      ...this.form.value,
      status: this.isEdit ? this.data?.status || 'Waiting' : 'Waiting',
      userId: this.user?.guid
    };

    const req = this.isEdit
      ? this.http.put(`${this.apiUrl}/api/v1/MachineComplain/${this.data.compId}`, payload)
      : this.http.post(`${this.apiUrl}/api/v1/MachineComplain`, payload);

    req.subscribe(() => {
      this.messageService.add({ severity: 'success', summary: 'Success', detail: 'Saved' });
      this.saved.emit();
    });
  }

  /* ===================== RESETS ===================== */

  resetAfterUnit() {
    this.zoneOptions = [];
    this.machineOptions = [];
    this.operatorOptions = [];
    this.users = [];

    this.form.patchValue({
      zoneId: null,
      machineId: null,
      operatorId: null,
      techassignedid: null
    });
  }

  resetAfterZone() {
    this.machineOptions = [];
    this.operatorOptions = [];
    this.users = [];

    this.form.patchValue({
      machineId: null,
      operatorId: null,
      techassignedid: null
    });
  }

  resetForm() {
    this.form.reset();
    this.resetAfterUnit();
    this.isEdit = false;
    this.data = null;
  }
}
