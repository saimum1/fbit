

// import { Component, OnInit, Input, SimpleChanges, Output, EventEmitter, inject } from '@angular/core';
// import { FormBuilder, FormGroup, FormArray, Validators, ReactiveFormsModule, FormsModule } from '@angular/forms';

// import { InputTextModule } from 'primeng/inputtext';
// import { InputNumberModule } from 'primeng/inputnumber';
// import { TextareaModule } from 'primeng/textarea';
// import { ButtonModule } from 'primeng/button';
// import { SelectModule } from 'primeng/select';
// import { ToastModule } from 'primeng/toast';
// import { MessageService } from 'primeng/api';
// import { DialogModule } from 'primeng/dialog';
// import { HttpClient } from '@angular/common/http';
// import { environment } from 'src/environments/environment';
// import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';
// import { CommonModule } from '@angular/common';





// export interface RepairInfoDTO {
//   compId: number;
//   damagePart: string;
//   problemDescription: string;
//   availableInHouse: boolean;
//   repairableInHouse: boolean;
//   purchaseNew: boolean;
//   partsPriority: string;
//   rootCause?: string;
//   userId?: number;
//   spareParts: {
//     partId: number;
//     qty: number;
//   }[];
// }





// @Component({
//   selector: 'app-sp-form',
//   standalone: true,
//   imports: [
//     ReactiveFormsModule,
//     FormsModule,
//     InputTextModule,
//     InputNumberModule,
//     TextareaModule,
//     ButtonModule,
//     SelectModule,
//     ToastModule,
//     DialogModule,
//     CommonModule 
// ],
//   providers: [],
//   templateUrl: './sp-form.html',
//   styleUrls: ['./sp-form.scss']
// })



// export class SpForm implements OnInit {
//   SpForm!: FormGroup;
//   @Input() machine: any = null;
//   @Input() selecteditem: any = null;
//   @Input() updatemode: boolean = false;
//   @Input() pageType: string = '';

// @Output() saved = new EventEmitter<void>();

//   unitOptions: any[] = [];
//   zoneOptions: any[] = [];
//   machineOptions: any[] = [];
//   form!: FormGroup;

 

//   private api  = environment.productionApiUrl;

//   yesNoOptions = [
//     { label: 'Yes', value: true },
//     { label: 'No', value: false }
//   ];
//   damageReasons = [
//     { label: 'Incident', value: 'Incident' },
//     { label: 'Occurrence', value: 'Occurrence' }
//   ];
//   spareParts: any[] = [ ];


//   unitDisplay = '';
//   machineDisplay = '';
//   unitId: number | null = null;
//   machineId: number | null = null;

//     userStore = inject(UserStore);
//      public user =this.userStore?.user()?.user

//   constructor(private fb: FormBuilder, private toast: MessageService, private http: HttpClient) {}

//   ngOnInit() {
//     this.initForm();
//     this.loadSpareParts();
//     this.loadUnits();
//     // Optional: bind selected item if already set on init
//     if (this.selecteditem) {
//       this.bindSelectedItem(this.selecteditem);
//     }
//   }

//   ngOnChanges(changes: SimpleChanges) {
//     if (changes['selecteditem'] && this.selecteditem) {
//       console.log("selectedrepairitem",this.updatemode)
//   console.log("selcted",this.selecteditem,this.pageType)

//       // ✅ Ensure form exists before patching
//       if (!this.SpForm) {
//         this.initForm();
//       }
//       this.bindSelectedItem(this.selecteditem);
//     }
//   }


//     buildForm() {
//     const now = new Date();
//     now.setMinutes(now.getMinutes() - now.getTimezoneOffset());

//     this.form = this.fb.group({
//       unitId: [null, Validators.required],
//       zoneId: [null, Validators.required],
//       machineId: [null, Validators.required],
//       shift: [null, Validators.required],
//       issueType: [null, Validators.required],
//       issueDate: [now.toISOString().slice(0, 16), Validators.required],
//       issueDescription: ['', Validators.required],
//       techassignedid: [null, Validators.required],
//       operatorName: [null],
//     });
//   }


// setupListeners() {

//   /* ========== UNIT CHANGE ========== */
//   this.form.get('unitId')?.valueChanges.subscribe(unitId => {

//     // reset below unit
//     this.zoneOptions = [];
//     this.machineOptions = [];

//     this.form.patchValue({
//       zoneId: null,
//       machineId: null
//     });

//     if (unitId) {
//       this.loadZones(unitId);
//     }
//   });

//   /* ========== ZONE CHANGE ========== */
//   this.form.get('zoneId')?.valueChanges.subscribe(zoneId => {

//     // reset machines
//     this.machineOptions = [];

//     this.form.patchValue({
//       machineId: null
//     });

//     if (zoneId) {
//       this.loadMachinesOperators(zoneId);
//     }
//   });
// }




//   private initForm() {
//     this.SpForm = this.fb.group({
//       damagePart: [null, Validators.required],
//       problemDescription: [null, Validators.required],
//       availableInHouse: [null, Validators.required],
//       repairableInHouse: [null, Validators.required],
//       purchaseNew: [null, Validators.required],
//       partsPriority: [null, Validators.required],
//       rootCause: [null],
//       spareParts: this.fb.array([this.createSparePart()])
//     });
//   }

//   // private bindSelectedItem(item: any) {
//   //   console.log("selecteditemrepair",item)
//   //   // Display-only fields
//   //   this.unitDisplay = item.unit ?? '';
//   //   this.machineDisplay = item.machineId ?? '';

//   //   // Patch only form-related fields
//   //   this.SpForm.patchValue({
//   //     problemDescription: item.issueDescription ?? null,
//   //     rootCause: item.issueType ?? null
//   //   });

//   //   // Reset spare parts
//   //   this.sparePartsArray.clear();
//   //   this.addSparePart();
//   // }
// private bindSelectedItem(item: any) {
//   if (!item) return;

//   console.log("Editing repair item:", item);

//   this.unitDisplay = item.unit ?? '';
//   this.machineDisplay = item.machineId ?? '';

//   this.SpForm.patchValue({
//     damagePart: item.damagePart ?? null,
//     problemDescription: item.problemDescription ?? null,
//     availableInHouse: item.availableInHouse ?? null,
//     repairableInHouse: item.repairableInHouse ?? null,
//     purchaseNew: item.purchaseNew ?? null,
//     partsPriority: item.partsPriority ?? null,
//     rootCause: item.rootCause ?? null
//   });

//   // Reset spare parts array
//   this.sparePartsArray.clear();

//   // Patch existing spare parts if any
//   if (item.spareParts && item.spareParts.length > 0) {
//     item.spareParts.forEach((sp: any) => {
//       this.sparePartsArray.push(this.fb.group({
//         partId: [sp.partId, Validators.required],
//         qty: [sp.qty, [Validators.required, Validators.min(1)]]
//       }));
//     });
//   } else {
//     this.addSparePart(); // at least one row
//   }
// }



//   private loadSpareParts() {
//   this.http.get<any[]>(this.api + '/api/v1/spareparts')
//     .subscribe({
//       next: (data) => {
//          console.log('Spare parts loaded', data);
//         // Map to dropdown format: { label, value }
//         this.spareParts = data.map(sp => ({
//           label: sp.parts,
//           value: sp.partId
//         }));
       
//       },
//       error: (err) => {
//         console.error('Failed to load spare parts', err);
//         this.toast.add({ severity: 'error', summary: 'Error', detail: 'Failed to load spare parts', life: 3000 });
//       }
//     });
// }

//   createSparePart(): FormGroup {
//     return this.fb.group({
//       partId: [null, Validators.required],
//       qty: [1, [Validators.required, Validators.min(1)]]
//     });
//   }

//   get sparePartsArray(): FormArray {
//     return this.SpForm.get('spareParts') as FormArray;
//   }

//   addSparePart() {
//     this.sparePartsArray.push(this.createSparePart());
//   }

//   removeSparePart(index: number) {
//     this.sparePartsArray.removeAt(index);
//   }

// save() {
//   if (this.SpForm.invalid) {
//     this.toast.add({
//       severity: 'info',
//       summary: 'Validation',
//       detail: 'Please fill all required fields',
//       life: 3000
//     });
//     return;
//   }

//   // Prepare payload
//   const payload: RepairInfoDTO = {
//     compId: this.selecteditem?.compId ?? 0, // use selected item compId
//     damagePart: this.SpForm.value.damagePart,
//     problemDescription: this.SpForm.value.problemDescription,
//     availableInHouse: this.SpForm.value.availableInHouse,
//     repairableInHouse: this.SpForm.value.repairableInHouse,
//     purchaseNew: this.SpForm.value.purchaseNew,
//     partsPriority: this.SpForm.value.partsPriority  ?? "",
//     rootCause: this.SpForm.value.rootCause,
//     userId: this.user?.id,

//     spareParts: this.SpForm.value.spareParts.map((sp: any) => ({
//       partId: sp.partId,
//       qty: sp.qty
//     }))
//   };
// console.log("payload of spareparts",payload)
//   // Call API
//   // this.http.post(this.api + '/api/v1/spareparts', payload)
//    const request$ = this.selecteditem?.repairId
//     ? this.http.put(`${this.api}/api/v1/spareparts/${this.selecteditem.repairId}`, payload)  // UPDATE
//     : this.http.post(`${this.api}/api/v1/spareparts`, payload);                             // CREATE

//     request$.subscribe({
//       next: (res) => {
//         console.log('Saved successfully', res);
//         this.toast.add({
//           severity: 'success',
//           summary: 'Saved',
//           detail: 'Repair info' + (this.selecteditem?.repairId ? ' updated' : ' saved') + '  successfully',
//           life: 3000
//         });
//         this.saved.emit(); // Notify parent component
//       },
//       error: (err) => {
//         console.error('Failed to save', err);
//         this.toast.add({
//           severity: 'error',
//           summary: 'Error',
//           detail: 'Failed to ' + (this.selecteditem?.repairId ? 'update' : 'save') + '  repair info',
//           life: 3000
//         });
//       }
//     });
// }




//   loadUnits() {
//     this.http.get<any[]>(`${this.api}/api/v1/unit/active`)
//       .subscribe(res => {
//         this.unitOptions = res.map(u => ({
//           label: u.unitName,
//           value: u.unitId
//         }));
//       });
//   }

//   loadZones(unitId: number) {
//     this.http.get<any[]>(`${this.api}/api/v1/zone/by-unit/${unitId}`)
//       .subscribe(res => {
//         this.zoneOptions = res.map(z => ({
//           label: z.zoneName,
//           value: z.zoneId
//         }));
//       });
//   }

//   loadMachinesOperators(zoneId: number) {
//     this.http.get<any>(`${this.api}/api/v1/dropdown/machine-operator/by-zone/${zoneId}`)
//       .subscribe(res => {
//         this.machineOptions = res.machines.map((m: any) => ({
//           label: m.text,
//           value: m.id
//         }));
//         // this.operatorOptions = res.operators.map((o: any) => ({
//         //   label: o.text,
//         //   value: o.id
//         // }));
//       });
//   }



//   clear() {
//     this.SpForm.reset();
//     this.sparePartsArray.clear();
//     this.addSparePart();
//     this.toast.add({ severity: 'info', summary: 'Cleared', detail: 'Form reset', life: 3000 });
//   }
// }













import {
  Component,
  OnInit,
  OnChanges,
  Input,
  SimpleChanges,
  Output,
  EventEmitter,
  inject
} from '@angular/core';

import {
  FormBuilder,
  FormGroup,
  FormArray,
  Validators,
  ReactiveFormsModule,
  FormsModule
} from '@angular/forms';

import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';

// PrimeNG
import { InputTextModule } from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { TextareaModule } from 'primeng/textarea';
import { ButtonModule } from 'primeng/button';
import { SelectModule } from 'primeng/select';
import { ToastModule } from 'primeng/toast';
import { DialogModule } from 'primeng/dialog';
import { MessageService } from 'primeng/api';

import { environment } from 'src/environments/environment';
import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';

/* ===================== DTO ===================== */

export interface RepairInfoDTO {
  compId: number;
  damagePart: string;
  problemDescription: string;
  machineId: string; 
  availableInHouse: boolean;
  repairableInHouse: boolean;
  purchaseNew: boolean;
  partsPriority: string;
  rootCause?: string;
  userId?: number;
  spareParts: {
    partId: number;
    qty: number;
  }[];
}

/* ===================== COMPONENT ===================== */

@Component({
  selector: 'app-sp-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    InputTextModule,
    InputNumberModule,
    TextareaModule,
    ButtonModule,
    SelectModule,
    ToastModule,
    DialogModule
  ],
  templateUrl: './sp-form.html',
  styleUrls: ['./sp-form.scss']
})
export class SpForm implements OnInit, OnChanges {

  /* ===================== INPUT / OUTPUT ===================== */

  @Input() selecteditem: any = null;
  @Input() updatemode = false;
  @Input() pageType: string = '';

  @Output() saved = new EventEmitter<void>();

  /* ===================== FORM ===================== */

  SpForm!: FormGroup;

  /* ===================== DROPDOWNS ===================== */

  unitOptions: any[] = [];
  zoneOptions: any[] = [];
  machineOptions: any[] = [];
  spareParts: any[] = [];

  /* ===================== DISPLAY ===================== */

  unitDisplay = '';
  machineDisplay = '';

  /* ===================== SERVICES ===================== */

  private api = environment.productionApiUrl;
  private http = inject(HttpClient);
  private fb = inject(FormBuilder);
  private toast = inject(MessageService);

  userStore = inject(UserStore);
  user = this.userStore?.user()?.user;

  /* ===================== CONSTANTS ===================== */

  yesNoOptions = [
    { label: 'Yes', value: true },
    { label: 'No', value: false }
  ];

  damageReasons = [
    { label: 'Incident', value: 'Incident' },
    { label: 'Occurrence', value: 'Occurrence' }
  ];

  /* ===================== LIFECYCLE ===================== */

  ngOnInit() {
    this.initForm();
    this.loadSpareParts();

    if (this.isTechInCharge()) {
      this.loadUnits();
      this.setupUnitZoneMachineListeners();
    }

    if (this.selecteditem) {
      this.bindSelectedItem(this.selecteditem);
    }
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['selecteditem'] && this.selecteditem) {
      console.log("selecteddataforspareparts",this.selecteditem)
      this.bindSelectedItem(this.selecteditem);
    }
  }

  /* ===================== HELPERS ===================== */

  private isTechInCharge(): boolean {
    return this.pageType?.toLowerCase() === 'techincharge';
  }

  /* ===================== FORM INIT ===================== */

  private initForm() {

    const tech = this.isTechInCharge();

    this.SpForm = this.fb.group({

      unitId: tech ? [null, Validators.required] : [null],
      zoneId: tech ? [null, Validators.required] : [null],
      machineId:  [null, Validators.required] ,

      damagePart: [null, Validators.required],
      problemDescription: [null, Validators.required],
      availableInHouse: [null, Validators.required],
      repairableInHouse: [null, Validators.required],
      purchaseNew: [null, Validators.required],
      partsPriority: [null, Validators.required],
      rootCause: [null],

      spareParts: this.fb.array([this.createSparePart()])
    });
  }

  /* ===================== LISTENERS ===================== */

  private setupUnitZoneMachineListeners() {

    // UNIT → ZONE
    this.SpForm.get('unitId')?.valueChanges.subscribe(unitId => {

      this.zoneOptions = [];
      this.machineOptions = [];

      this.SpForm.patchValue({
        zoneId: null,
        machineId: null
      });

      if (unitId) {
        this.loadZones(unitId);
      }
    });

    // ZONE → MACHINE
    this.SpForm.get('zoneId')?.valueChanges.subscribe(zoneId => {

      this.machineOptions = [];
      this.SpForm.patchValue({ machineId: null });

      if (zoneId) {
        this.loadMachines(zoneId);
      }
    });
  }

  /* ===================== LOADERS ===================== */

  loadUnits() {
    this.http.get<any[]>(`${this.api}/api/v1/unit/active`)
      .subscribe(res => {
        this.unitOptions = res.map(u => ({
          label: u.unitName,
          value: u.unitId
        }));
      });
  }

  loadZones(unitId: number) {
    this.http.get<any[]>(`${this.api}/api/v1/zone/by-unit/${unitId}`)
      .subscribe(res => {
        this.zoneOptions = res.map(z => ({
          label: z.zoneName,
          value: z.zoneId
        }));
      });
  }

  loadMachines(zoneId: number) {
    this.http.get<any>(`${this.api}/api/v1/dropdown/machine-operator/by-zone/${zoneId}`)
      .subscribe(res => {
        this.machineOptions = res.machines.map((m: any) => ({
          label: m.text,
          value: m.id
        }));
      });
  }

  private loadSpareParts() {
    this.http.get<any[]>(`${this.api}/api/v1/spareparts`)
      .subscribe(res => {
        this.spareParts = res.map(sp => ({
          label: sp.parts,
          value: sp.partId
        }));
      });
  }

  /* ===================== SPARE PARTS ===================== */

  createSparePart(): FormGroup {
    return this.fb.group({
      partId: [null, Validators.required],
      qty: [1, [Validators.required, Validators.min(1)]]
    });
  }

  get sparePartsArray(): FormArray {
    return this.SpForm.get('spareParts') as FormArray;
  }

  addSparePart() {
    this.sparePartsArray.push(this.createSparePart());
  }

  removeSparePart(index: number) {
    this.sparePartsArray.removeAt(index);
  }

  /* ===================== EDIT ===================== */

  private bindSelectedItem(item: any) {
    console.log("selcetd parts",item)
    this.unitDisplay = item.unit ?? '';
    this.machineDisplay = item.machineCode || item.machineId ;

    this.SpForm.patchValue({
      damagePart: item.damagePart ?? null,
      problemDescription: item.problemDescription ?? null,
      availableInHouse: item.availableInHouse ?? null,
      repairableInHouse: item.repairableInHouse ?? null,
      purchaseNew: item.purchaseNew ?? null,
      partsPriority: item.partsPriority ?? null,
      rootCause: item.rootCause ?? null,
      machineId: item.machineId ?? null
    });

    this.sparePartsArray.clear();

    if (item.spareParts?.length) {
      item.spareParts.forEach((sp: any) => {
        this.sparePartsArray.push(
          this.fb.group({
            partId: [sp.partId, Validators.required],
            qty: [sp.qty, [Validators.required, Validators.min(1)]]
          })
        );
      });
    } else {
      this.addSparePart();
    }
  }

  /* ===================== SAVE ===================== */

  save() {

    if (this.SpForm.invalid) {
      this.toast.add({
        severity: 'warn',
        summary: 'Validation',
        detail: 'Please fill required fields'
      });
      return;
    }

    const payload: RepairInfoDTO = {
         ...this.SpForm.value,
      compId: this.selecteditem?.compId ?? 0,
      userId: this.user?.id,
      // machineId: this.selecteditem?.machineId,
   
    };


    console.log("payload for sparepart creation",payload,this.selecteditem,this.selecteditem?.machineId)

    const req$ = this.selecteditem?.repairId
      ? this.http.put(`${this.api}/api/v1/spareparts/${this.selecteditem.repairId}`, payload)
      : this.http.post(`${this.api}/api/v1/spareparts`, payload);

    req$.subscribe(() => {
      this.toast.add({
        severity: 'success',
        summary: 'Saved',
        detail: this.updatemode ? 'Updated successfully' : 'Saved successfully'
      });
      this.saved.emit();
    });
  }

  /* ===================== RESET ===================== */

  clear() {
    this.SpForm.reset();
    this.sparePartsArray.clear();
    this.addSparePart();
  }
}
