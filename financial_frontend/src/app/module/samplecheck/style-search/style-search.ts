import { Component, Input, EventEmitter, Output } from '@angular/core';
import { environment } from 'src/environments/environment';
import { HttpClient } from '@angular/common/http';
import { FloatLabelModule } from 'primeng/floatlabel';
import { DatePickerModule } from 'primeng/datepicker';
import { FormsModule } from '@angular/forms';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { Table, TableModule } from 'primeng/table';
import { CommonModule } from '@angular/common';
import { Csloader } from '@/elements/cloader/csloader/csloader';
import { Router } from '@angular/router';

@Component({
    standalone: true,
    selector: 'app-style-search',
    imports: [FloatLabelModule, DatePickerModule, InputTextModule, FormsModule, ButtonModule, TableModule, CommonModule, Csloader],
    templateUrl: './style-search.html',
    styleUrl: './style-search.scss'
})
export class StyleSearch {
    private apiUrl = environment.SampleCheckApiUrl;
    data: any[] = [];
    showloader: boolean = false;
    StyleName: string = '';
    pcdFrom: Date | null = null;
    pcdTo: Date | null = null;
    constructor(
        private http: HttpClient,
        private router: Router
    ) {}

    ngOnInit(): void {
        this.LoadStyleSearchData();
    }

    LoadStyleSearchData() {
        this.showloader = true;
        this.data = [];
        const params = {
            Style: this.StyleName,
            PcdFrom: this.pcdFrom ? this.pcdFrom.toISOString() : '',
            PcdTo: this.pcdTo ? this.pcdTo.toISOString() : ''
        };

        const url = `${this.apiUrl}/api/Style/StyleList`;
        this.http.get<any>(url, { params }).subscribe({
            next: (res) => {
                this.data = res;
                this.showloader = false;
                //console.log(res);
            },
            error: (err) => {
                this.data = [];
                this.showloader = false;
                console.log(err);
            }
        });
    }

    @Output() StyleSelected = new EventEmitter<string>();

    SelectedStyle(OCBID: string) {
        this.StyleSelected.emit(OCBID);
        //console.log(OCBID);
    }
}
