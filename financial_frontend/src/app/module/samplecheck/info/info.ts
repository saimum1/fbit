import { Component, Input, SimpleChanges } from '@angular/core';
import { TabsModule } from 'primeng/tabs';
import { environment } from 'src/environments/environment';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Csloader } from '@/elements/cloader/csloader/csloader';
import { CommonModule } from '@angular/common';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';

@Component({
    selector: 'app-info',
    standalone: true,
    imports: [TabsModule, TableModule, CommonModule, ButtonModule, Csloader],
    templateUrl: './info.html',
    styleUrls: ['./info.scss']
})
export class Info {
    activeTab: string = 'bomCheck';
    imageName: string = ''; // this will change dynamically
    baseUrl: string = 'http://192.168.10.231/AGDLERP/Content/Imageupload/';
    consumptionUrl: string = 'http://192.168.10.231/AGDLERP/CADConsumption/ConsumptionRDLC?ConsumptionID=';
    imageUrl: string = '';
    showBomCheckLoader: boolean = false;
    showbomLoader: boolean = false;
    imageLoading: boolean = false;
    showPoLoader: boolean = false;
    BOM: any[] = [];
    PO: any[] = [];
    @Input() OCBID!: string;
    ngOnChanges(changes: SimpleChanges): void {
        if (changes['OCBID'] && this.OCBID) {
            this.LoadBOMCheckDetails();
            this.LoadMissingExtraHistory();
            this.LoadBomDetails();
            this.LoadImage();
            this.LoadPoDetails();
        }
    }

    private apiUrl = environment.SampleCheckApiUrl;
    BOMdata: any[] = [];
    MissingExtraHistory: any[] = [];

    showloader: boolean = false;
    constructor(
        private http: HttpClient,
        private router: Router
    ) {}

    LoadBOMCheckDetails() {
        this.showBomCheckLoader = true;
        this.BOMdata = [];
        const params = {
            OCBID: this.OCBID
        };

        const url = `${this.apiUrl}/api/Info/BomDetails`;
        this.http.get<any>(url, { params }).subscribe({
            next: (res) => {
                // console.log(res);

                this.BOMdata = res;
                this.showBomCheckLoader = false;
                //console.log(res);
            },
            error: (err) => {
                this.BOMdata = [];
                this.showBomCheckLoader = false;
                console.log(err);
            }
        });
    }

    LoadMissingExtraHistory() {
        this.showloader = true;
        this.MissingExtraHistory = [];
        const params = {
            OCBID: this.OCBID
        };

        const url = `${this.apiUrl}/api/MissingExtraEntry/List`;
        this.http.get<any>(url, { params }).subscribe({
            next: (res) => {
                //console.log(res);
                this.MissingExtraHistory = res;
                this.showloader = false;
            },
            error: (err) => {
                this.MissingExtraHistory = [];
                this.showloader = false;
                console.log(err);
            }
        });
    }

    LoadBomDetails() {
        this.showbomLoader = true;
        this.BOM = [];
        const params = {
            OCBID: this.OCBID
        };

        const url = `${this.apiUrl}/api/Info/Bom`;
        this.http.get<any>(url, { params }).subscribe({
            next: (res) => {
                this.BOM = res;
                this.showbomLoader = false;
            },
            error: (err) => {
                this.BOM = [];
                this.showbomLoader = false;
                console.log(err);
            }
        });
    }

    LoadPoDetails() {
        this.showPoLoader = true;
        this.PO = [];
        const params = {
            OCBID: this.OCBID
        };

        const url = `${this.apiUrl}/api/Info/PO`;
        this.http.get<any>(url, { params }).subscribe({
            next: (res) => {
                this.PO = res;
                this.showPoLoader = false;
            },
            error: (err) => {
                this.PO = [];
                this.showPoLoader = false;
                console.log(err);
            }
        });
    }

    LoadImage() {
        this.imageLoading = true;
        this.imageUrl = '';
        const params = {
            OCBID: this.OCBID
        };

        const url = `${this.apiUrl}/api/Info/Image`;
        this.http.get<any>(url, { params }).subscribe({
            next: (res) => {
                this.imageLoading = false;
                this.imageName = res.fileName;
                this.imageUrl = this.baseUrl + this.imageName;
            },
            error: (err) => {
                this.BOM = [];
                this.imageLoading = false;
                console.log(err);
            }
        });
    }
    onImageError() {
        // optional: fallback image if not found
        this.imageName = 'no-image.png';
    }

    openConsumption() {
        const params = {
            OCBID: this.OCBID
        };
        const url = `${this.apiUrl}/api/Info/Consumption`;
        this.http.get<any>(url, { params }).subscribe({
            next: (res) => {
                window.open(this.consumptionUrl + res.consumptionID, '_blank'); // opens in new tab/window
                //console.log(this.consumptionUrl+res.consumptionID);
            },
            error: (err) => {
                console.log(err);
            }
        });
    }
}
