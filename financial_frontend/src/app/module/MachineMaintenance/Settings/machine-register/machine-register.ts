// import { Component } from '@angular/core';

// @Component({
//   selector: 'app-machine-register',
//   imports: [],
//   templateUrl: './machine-register.html',
//   styleUrl: './machine-register.scss'
// })
// export class MachineRegister {

// }



import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { ConfirmationService, MessageService } from 'primeng/api';
import { environment } from 'src/environments/environment';

// PrimeNG standalone imports
import { Dialog } from 'primeng/dialog';
import { TableModule } from 'primeng/table';
import { Checkbox } from 'primeng/checkbox';
import { ConfirmDialog } from 'primeng/confirmdialog';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { ToastModule } from 'primeng/toast';
import { TooltipModule } from 'primeng/tooltip';
import { IconField } from 'primeng/iconfield';
import { InputIcon } from 'primeng/inputicon';
import { Select } from 'primeng/select';

@Component({
  selector: 'app-machine-register',
  templateUrl: './machine-register.html',
  styleUrl: './machine-register.scss',
  standalone: true,
  providers: [ConfirmationService, MessageService],
  imports: [
    ReactiveFormsModule,
    Dialog,
    TableModule,
    Checkbox,
    ConfirmDialog,
    ButtonModule,
    InputTextModule,

    ToastModule,
    TooltipModule,
    IconField,
    InputIcon,
    Select
  ]
})
export class MachineRegister implements OnInit {

  machines: any[] = [];
  zoneOptions: any[] = [];
  machineForm!: FormGroup;

  showDialog = false;
  editingId: number | null = null;
  loading = false;
  isDisabled = false;

  private apiUrl = environment.productionApiUrl + '/api/v1/machine';
  private zoneApiUrl = environment.productionApiUrl + '/api/v1/zone';

  constructor(
    private fb: FormBuilder,
    private http: HttpClient,
    private confirm: ConfirmationService,
    private msg: MessageService
  ) {}

  ngOnInit(): void {
    this.initForm();
    this.loadMachines();
    this.loadZones();
  }

  initForm(): void {
    this.machineForm = this.fb.group({
      machineCode: ['', Validators.required],
      zoneId: [null, Validators.required],
      gauge: [''],
      internalSlNo: [null],
      brand: [''],
      origin: [''],
      model: [''],
      machineKey: [''],
      purchaseDate: [null],
      status: ['', Validators.required],
      isActive: [true]
    });
  }

  /* ---------------- DATA ---------------- */
  loadMachines(): void {
    this.loading = true;
    this.http.get<any[]>(this.apiUrl).subscribe({
      next: res => {
        console.log("dataformachines",res)
        this.machines = res;
        this.loading = false;
      },
      error: () => this.loading = false
    });
  }

  loadZones(): void {
    this.http.get<any[]>(this.zoneApiUrl).subscribe({
      next: res => {
        this.zoneOptions = res.map(z => ({ label: z.zoneName, value: z.zoneId }));
      },
      error: err => console.error('Error loading zones', err)
    });
  }

  /* ---------------- UI ACTIONS ---------------- */
  openCreate(): void {
    this.editingId = null;
    this.machineForm.reset({ isActive: true });
    this.showDialog = true;
  }

  openEdit(machine: any): void {
    this.editingId = machine.machineId;
    this.machineForm.patchValue({
      machineCode: machine.machineCode,
      zoneId: machine.zoneId,
      gauge: machine.gauge,
      internalSlNo: machine.internalSlNo,
      brand: machine.brand,
      origin: machine.origin,
      model: machine.model,
      machineKey: machine.machineKey,
      purchaseDate: machine.purchaseDate,
      status: machine.status,
      isActive: machine.isActive
    });
    this.showDialog = true;
  }

  save(): void {
    if (this.machineForm.invalid) {
      this.machineForm.markAllAsTouched();
      return;
    }

    const dto = { ...this.machineForm.value, machineId: this.editingId };
    const request$ = this.editingId
      ? this.http.put(`${this.apiUrl}/${this.editingId}`, dto)
      : this.http.post(this.apiUrl,      dto);

    request$.subscribe(() => {
      this.msg.add({
        severity: 'success',
        summary: this.editingId ? 'Updated' : 'Created',
        detail: `Machine ${this.editingId ? 'updated' : 'created'} successfully`
      });
      this.closeDialog();
      this.loadMachines();
    });
  }

  closeDialog(): void {
    this.showDialog = false;
    this.machineForm.reset({ isActive: true });
    this.editingId = null;
  }

  confirmDelete(machine: any): void {
    this.confirm.confirm({
      header: 'Delete Machine',
      message: `Are you sure you want to delete <b>${machine.machineCode}</b>?`,
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Delete',
      rejectLabel: 'Cancel',
      acceptButtonStyleClass: 'p-button-danger',
      accept: () => this.delete(machine.machineId)
    });
  }

  private delete(id: number): void {
    this.http.delete(`${this.apiUrl}/${id}`).subscribe(() => {
      this.msg.add({
        severity: 'success',
        summary: 'Deleted',
        detail: 'Machine deleted successfully'
      });
      this.loadMachines();
    });
  }

  onGlobalFilter(table: any, event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    table.filterGlobal(value, 'contains');
  }

}
