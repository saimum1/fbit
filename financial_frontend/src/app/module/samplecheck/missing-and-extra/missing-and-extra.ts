import { Component, EventEmitter, Output } from '@angular/core';
import { FieldsetModule } from 'primeng/fieldset';
import { SelectModule } from 'primeng/select';
import { HttpClient } from '@angular/common/http';
import { InputTextModule } from 'primeng/inputtext';
import { MultiSelectModule } from 'primeng/multiselect';
import { ToggleButtonModule } from 'primeng/togglebutton';
import { FloatLabelModule } from 'primeng/floatlabel';
import { ButtonModule } from 'primeng/button';
import { SelectButtonModule } from 'primeng/selectbutton';

import { environment } from 'src/environments/environment';
import { FormsModule } from '@angular/forms';
import { MessageService } from 'primeng/api';
@Component({
    standalone: true,
    selector: 'app-missing-and-extra',
    imports: [FieldsetModule, SelectModule, InputTextModule, MultiSelectModule, ToggleButtonModule, ButtonModule, SelectButtonModule, FloatLabelModule, FormsModule],
    templateUrl: './missing-and-extra.html',
    styleUrl: './missing-and-extra.scss'
})
export class MissingAndExtra {
    private apiUrl = environment.SampleCheckApiUrl;
    mcatList: any[] = [];
    scatList: any[] = [];
    Color: string = '';
    Quantity: number = 0;
    Remarks: string = '';
    selectedOption: string | null = 'missing';
    selectButtonValues = [
        { name: 'Missing', value: 'missing' },
        { name: 'Extra', value: 'extra' }
    ];
    selectedMCat: any = null;
    selectedSCat: any = null;
    constructor(
        private http: HttpClient,
        private msg: MessageService
    ) {}
    ngOnInit(): void {
        this.LoadCat();
    }

    LoadCat() {
        const url = `${this.apiUrl}/api/Category/List`;
        this.http.get<CategoryModel[]>(url, {}).subscribe({
            next: (res) => {
                //console.log(res);
                this.mcatList = res.filter((x) => x.type === 'MainCat');
                this.scatList = res.filter((x) => x.type === 'SubCat');
            },
            error: (err) => {
                console.log(err);
            }
        });
    }

    @Output() AddedItem = new EventEmitter<FormDataModel>();
    AddItem() {
        const Payload: FormDataModel = {
            MainCatId: this.selectedMCat?.id ?? null,
            MainCatName: this.selectedMCat?.name ?? '',
            SubCatId: this.selectedSCat?.id ?? null,
            SubCatName: this.selectedSCat?.name ?? '',
            color: this.Color.trim(),
            remarks: this.Remarks.trim(),
            qty: this.Quantity,
            type: this.selectedOption
        };
        // console.log('Attempting to send', Payload);
        if (Payload.MainCatId === null || Payload.SubCatId === null || Payload.type === null) {
            this.msg.add({ severity: 'error', summary: 'Not Added', detail: 'Please Fill the required Fields.', life: 2000 });
            return;
        } else {
            this.AddedItem.emit(Payload);
            this.resetForm();
        }
    }

    resetForm() {
        this.selectedMCat = null;
        this.selectedSCat = null;
        this.Color = '';
        this.Remarks = '';
        this.Quantity = 0; // or 0 if you prefer
    }
}
export interface CategoryModel {
    id: number;
    val: string;
    type: string;
}
export interface FormDataModel {
    MainCatId: number | null;
    MainCatName: string | '';
    SubCatId: number | null;
    SubCatName: string | '';
    color: string | '';
    remarks: string | '';
    qty: number | 0;
    type: string | null;
}
