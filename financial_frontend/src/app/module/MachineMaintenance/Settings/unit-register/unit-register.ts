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
import { IconField } from "primeng/iconfield";
import { InputIcon } from "primeng/inputicon";

@Component({
  selector: 'app-unit-register',
  templateUrl: './unit-register.html',
  styleUrl: './unit-register.scss',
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
    InputIcon
]
})
export class UnitRegister implements OnInit {

  units: any[] = [];
  unitForm!: FormGroup;

  showDialog = false;
  editingId: number | null = null;
  loading = false;

  private apiUrl = environment.productionApiUrl + '/api/v1/unit';

  constructor(
    private fb: FormBuilder,
    private http: HttpClient,
    private confirm: ConfirmationService,
    private msg: MessageService
  ) {}

  ngOnInit(): void {
    this.initForm();
    this.loadUnits();
  }

  /* ---------------- FORM ---------------- */

  initForm(): void {
    this.unitForm = this.fb.group({
      unitName: ['', Validators.required],
      isActive: [true]
    });
  }

  /* ---------------- DATA ---------------- */

  loadUnits(): void {
    this.loading = true;
    this.http.get<any[]>(this.apiUrl).subscribe({
      next: res => {
        this.units = res;
        this.loading = false;
      },
      error: () => (this.loading = false)
    });
  }

  /* ---------------- UI ACTIONS ---------------- */

  openCreate(): void {
    this.editingId = null;
    this.unitForm.reset({ isActive: true });
    this.showDialog = true;
  }

  openEdit(unit: any): void {
    this.editingId = unit.unitId;
    this.unitForm.patchValue(unit);
    this.showDialog = true;
  }

  save(): void {
    if (this.unitForm.invalid) {
      this.unitForm.markAllAsTouched();
      return;
    }

    const request$ = this.editingId
      ? this.http.put(`${this.apiUrl}/${this.editingId}`, this.unitForm.value)
      : this.http.post(this.apiUrl, this.unitForm.value);

    request$.subscribe(() => {
      this.msg.add({
        severity: 'success',
        summary: this.editingId ? 'Updated' : 'Created',
        detail: `Unit ${this.editingId ? 'updated' : 'created'} successfully`
      });
      this.closeDialog();
      this.loadUnits();
    });
  }

  closeDialog(): void {
    this.showDialog = false;
    this.unitForm.reset({ isActive: true });
    this.editingId = null;
  }

  confirmDelete(unit: any): void {
    this.confirm.confirm({
      header: 'Delete Unit',
      message: `Are you sure you want to delete <b>${unit.unitName}</b>?`,
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Delete',
      rejectLabel: 'Cancel',
      acceptButtonStyleClass: 'p-button-danger',
      accept: () => this.delete(unit.unitId)
    });
  }

  private delete(id: number): void {
    this.http.delete(`${this.apiUrl}/${id}`).subscribe(() => {
      this.msg.add({
        severity: 'success',
        summary: 'Deleted',
        detail: 'Unit deleted successfully'
      });
      this.loadUnits();
    });
  }

  onGlobalFilter(table: any, event: Event): void {
  const value = (event.target as HTMLInputElement).value;
  table.filterGlobal(value, 'contains');
}

}
