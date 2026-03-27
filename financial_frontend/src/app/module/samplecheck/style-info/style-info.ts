import { Component, Input, OnChanges, SimpleChange, SimpleChanges, EventEmitter, Output } from '@angular/core';
import { FieldsetModule } from 'primeng/fieldset';
import { environment } from 'src/environments/environment';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
    selector: 'app-style-info',
    imports: [FieldsetModule, CommonModule, FormsModule],
    templateUrl: './style-info.html',
    styleUrl: './style-info.scss'
})
export class StyleInfo {
    showloader: boolean = false;
    private apiUrl = environment.SampleCheckApiUrl;
    @Input() OCBID!: string;
    @Output() PhysicalRemrks = new EventEmitter<string>();
    data: any[] = [];
    constructor(private http: HttpClient) {}
    ngOnChanges(changes: SimpleChanges): void {
        if (changes['OCBID'] && this.OCBID?.trim()) {
            // console.log('Style Info Tables', this.OCBID);
            this.LoadStyleInfo(this.OCBID);
        }
    }
    PhysicalRemarksInput: string = '';
    styleInfo: any = {};
    LoadStyleInfo(OCBID: string) {
        const url = `${this.apiUrl}/api/Style/Info`;
        const params = {
            OCBID: this.OCBID
        };
        this.http.get<any>(url, { params }).subscribe({
            next: (res) => {
                this.data = res;
                this.showloader = false;
                //console.log(res);
                this.styleInfo = this.data;
                this.PhysicalRemarksInput = this.styleInfo.physicalRemarks || '';
                // console.log(this.styleInfo);
            },
            error: (err) => {
                this.data = [];
                this.showloader = false;
                console.log(err);
            }
        });
    }

    EmitPysicalRemarks() {
        //console.log(this.PhysicalRemarksInput);
        this.PhysicalRemrks.emit(this.PhysicalRemarksInput);
    }
}
