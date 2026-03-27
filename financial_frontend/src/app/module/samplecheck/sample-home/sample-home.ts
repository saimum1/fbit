import { Component, inject, viewChild, ViewChild, SimpleChanges } from '@angular/core';

import { StyleSearch } from '../style-search/style-search';
import { ButtonModule } from 'primeng/button';
import { HttpClient } from '@angular/common/http';
import { DialogModule } from 'primeng/dialog';
import { environment } from 'src/environments/environment';
import { StyleInfo } from '../style-info/style-info';
import { FormDataModel, MissingAndExtra } from '../missing-and-extra/missing-and-extra';
import { MissingAndExtraList } from '../missing-and-extra-list/missing-and-extra-list';
import { Info } from '../info/info';
import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';
import { MessageService } from 'primeng/api';
@Component({
    standalone: true,
    selector: 'app-sample-home',
    imports: [Info, StyleSearch, StyleInfo, ButtonModule, DialogModule, MissingAndExtra, MissingAndExtraList, Info],
    templateUrl: './sample-home.html',
    styleUrl: './sample-home.scss'
})
export class SampleHome {
    isSubmitting = false;
    private apiUrl = environment.SampleCheckApiUrl;

    constructor(
        private http: HttpClient,
        private msg: MessageService
    ) {}

    userStore = inject(UserStore);
    public UserInfo = this.userStore?.user()?.user;
    // userdata: any = this.user
    displayStyleSearchModal: boolean = false;
    ShowStyleSearchModal() {
        this.displayStyleSearchModal = true;
    }

    selectedOcbId!: string;

    onStyleSelected(ocbId: string) {
        this.selectedOcbId = ocbId;
        console.log(ocbId);
        this.displayStyleSearchModal = false;
        this.tableComp.TableData = [];
    }

    receivedItems: FormDataModel | null = null;
    onItemAdd(item: FormDataModel) {
        this.receivedItems = item;
    }
    @ViewChild('tableComp')
    tableComp!: MissingAndExtraList;
    finalTableData: FormDataModel[] = [];
    onTableData(data: FormDataModel[]) {
        this.finalTableData = data;
        // console.log(data);
    }

    @ViewChild('styleInfoComp')
    ReamrksComp!: StyleInfo;
    physicalRemarks: string = '';
    OnPhysicalRemarks(remarks: string) {
        this.physicalRemarks = remarks;
    }

    async submit() {
        this.isSubmitting = true;
        this.tableComp.EmitTableData();
        this.ReamrksComp.EmitPysicalRemarks();
        const mappedItems: Items[] = (this.finalTableData || []).map((item) => ({
            MainCatId: item.MainCatId,
            SubCatId: item.SubCatId,
            Color: item.color || '',
            Qty: item.qty,
            AddedBy: this.UserInfo?.fullName || 'Unknown',
            Remarks: item.remarks || '',
            Type: item.type
        }));
        const payload: MissingAndExtraEntryModel = {
            OCBID: this.selectedOcbId,
            PhysicalRemarks: this.physicalRemarks || '',
            MissingExtraItems: mappedItems || [],
            AddedBy: this.UserInfo?.fullName || 'Unknown'
        };
        // console.log('Final Payload', payload);
        this.MissingExtraEntry(payload);
    }
    @ViewChild('infoComp')
    infoComp!: Info;
    async MissingExtraEntry(payload: MissingAndExtraEntryModel) {
        try {
            const response = await this.http.post<any>(`${this.apiUrl}/api/MissingExtraEntry/Entry`, payload).toPromise();
            this.infoComp.LoadMissingExtraHistory();
            console.log('API Response:', response);
            //alert('Data Submitted Successfully!');
            this.msg.add({ severity: 'success', summary: 'Success', detail: 'Data Submitted Successfully!', life: 2000 });
        } catch (error) {
            console.error('Submission Error:', error);
            this.msg.add({ severity: 'error', summary: 'Failed', detail: 'An error occurred while submitting data.', life: 2000 });
        }
        this.isSubmitting = false;
    }
}

export interface MissingAndExtraEntryModel {
    OCBID: string;
    PhysicalRemarks: string | '';
    AddedBy: string | null;
    MissingExtraItems: Items[];
}

export interface Items {
    MainCatId: number | null;
    SubCatId: number | null;
    Color: string | '';
    Remarks: string | '';
    Qty: number | 0;
    Type: string | null;
    AddedBy?: string | null;
}
