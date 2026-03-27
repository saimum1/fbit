// import { Component } from '@angular/core';

// @Component({
//   selector: 'app-zone-register',
//   imports: [],
//   templateUrl: './zone-register.html',
//   styleUrl: './zone-register.scss'
// })
// export class ZoneRegister {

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
import { Select } from "primeng/select";

@Component({
  selector: 'app-zone-register',
  templateUrl: './zone-register.html',
  styleUrl: './zone-register.scss',
  standalone: true,
  providers: [ConfirmationService],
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
export class ZoneRegister implements OnInit {

  zones: any[] = [];
  unitOptions: any[] = [];
  zoneForm!: FormGroup;

  showDialog = false;
  editingId: number | null = null;
  loading = false;
  isDisabled = false;

  private apiUrl = environment.productionApiUrl + '/api/v1/zone';
  private unitApiUrl = environment.productionApiUrl + '/api/v1/unit';

  constructor(
    private fb: FormBuilder,
    private http: HttpClient,
    private confirm: ConfirmationService,
    private msg: MessageService
  ) {}

  ngOnInit(): void {
    this.initForm();
    this.loadZones();
    this.loadUnits();
  }

  initForm(): void {
    this.zoneForm = this.fb.group({
      zoneName: ['', Validators.required],
      unitId: [null, Validators.required],
      isActive: [true]
    });
  }

  /* ---------------- DATA ---------------- */
  loadZones(): void {
    this.loading = true;
    this.http.get<any[]>(this.apiUrl).subscribe({
      next: res => {
        console.log("reszones",res)
        this.zones = res;
        this.loading = false;
      },
      error: () => this.loading = false
    });
  }

  loadUnits(): void {
    this.http.get<any[]>(this.unitApiUrl).subscribe({
      next: res => {
        this.unitOptions = res.map(u => ({ label: u.unitName, value: u.unitId }));
      },
      error: err => console.error('Error loading units', err)
    });
  }

  /* ---------------- UI ACTIONS ---------------- */
  openCreate(): void {
    this.editingId = null;
    this.zoneForm.reset({ isActive: true });
    this.showDialog = true;
  }

  openEdit(zone: any): void {
    this.editingId = zone.zoneId;
    this.zoneForm.patchValue({
      zoneName: zone.zoneName,
      unitId: zone.unitId,
      isActive: zone.isActive
    });
    this.showDialog = true;
  }

  save(): void {
    if (this.zoneForm.invalid) {
      this.zoneForm.markAllAsTouched();
      return;
    }

    const request$ = this.editingId
      ? this.http.put(`${this.apiUrl}/${this.editingId}`, this.zoneForm.value)
      : this.http.post(this.apiUrl, this.zoneForm.value);

    request$.subscribe(() => {
      this.msg.add({
        severity: 'success',
        summary: this.editingId ? 'Updated' : 'Created',
        detail: `Zone ${this.editingId ? 'updated' : 'created'} successfully`
      });
      this.closeDialog();
      this.loadZones();
    });
  }

  closeDialog(): void {
    this.showDialog = false;
    this.zoneForm.reset({ isActive: true });
    this.editingId = null;
  }

  confirmDelete(zone: any): void {
    this.confirm.confirm({
      header: 'Delete Zone',
      message: `Are you sure you want to delete <b>${zone.zoneName}</b>?`,
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Delete',
      rejectLabel: 'Cancel',
      acceptButtonStyleClass: 'p-button-danger',
      accept: () => this.delete(zone.zoneId)
    });
  }

  private delete(id: number): void {
    this.http.delete(`${this.apiUrl}/${id}`).subscribe(() => {
      this.msg.add({
        severity: 'success',
        summary: 'Deleted',
        detail: 'Zone deleted successfully'
      });
      this.loadZones();
    });
  }

  onGlobalFilter(table: any, event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    table.filterGlobal(value, 'contains');
  }

}
