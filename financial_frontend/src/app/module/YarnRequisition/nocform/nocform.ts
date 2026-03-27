import { style } from '@angular/animations';
import { Component, inject, Input, OnInit, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RadioButton } from 'primeng/radiobutton';
import { DatePicker } from 'primeng/datepicker';
import { Select } from 'primeng/select';
import { ConfirmationService, MessageService } from 'primeng/api';
import { HttpClient } from '@angular/common/http';
import { environment } from 'src/environments/environment';
import { CommonModule } from '@angular/common';
import { TableModule } from 'primeng/table';
import { Csloader } from '@/elements/cloader/csloader/csloader';
import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';
import { Uniloader } from "@/elements/cloader/uniloader/uniloader";
import { Dialog } from "primeng/dialog";
import { ConfirmDialog } from "primeng/confirmdialog";

export interface YarnFormData {
    buyer: string;
    style: string;
    supplier: string;
    factoryName: string | null;
    qtyPcs: number | null;
    date: Date | null;
    cottonRemarks: string;

    knitMiss: number | null;
    good: number | null;

    aLine: number | null;
    knit: number | null;
    flat: number | null;
    poly: number | null;
    aop: number | null;
    bonOn: number | null;
    nylon: number | null;
    spandex: number | null;

    countBlueDizenWeight: string;
    countGreyDizenWeight: string;

    consumptionMadeBy: string;
    nocBasisBy: string;
    yc: string;

    process: 'ASM&TECH' | 'D GM&TECH';
}

@Component({
    selector: 'app-nocform',
    standalone: true,
    imports: [FormsModule, Select, CommonModule, TableModule, Csloader, Uniloader, Dialog, ConfirmDialog],
    providers: [ConfirmationService],
    templateUrl: './nocform.html',
    styleUrl: './nocform.scss'
})
export class Nocform implements OnInit {
    @Input() selecteditem: any = null;
    isUpdateMode = false;
    formData: YarnFormData = {
        buyer: '',
        style: '',
        supplier: '',
        factoryName: null,
        qtyPcs: null,
        date: null,
        cottonRemarks: '',

        knitMiss: null,
        good: null,

        aLine: null,
        knit: null,
        flat: null,
        poly: null,
        aop: null,
        bonOn: null,
        nylon: null,
        spandex: null,

        countBlueDizenWeight: '',
        countGreyDizenWeight: '',

        consumptionMadeBy: '',
        nocBasisBy: '',
        yc: '',
        process: 'ASM&TECH'
    };

    private apiUrl = environment.productionApiUrl;
    userStore = inject(UserStore);
    public user = this.userStore?.user()?.user;

    buyerlist: { label: any; value: any }[] = [];
    styleslist: any[] = [];
    companylist: any[] = [];
    selectedStyle: any = null;
    loader: boolean = false;
    subcategoryList: any[] = [];
    sizewisepcs: any[] = [];
    loading: boolean = false;

    factoryOptions = [
        { label: 'Amishi API Sweater Ltd', value: 'amishi_api' },
        { label: 'Factory 1', value: 'factory_1' },
        { label: 'Factory 2', value: 'factory_2' }
    ];

    partsList: any[] = [];
    processWastage: any[] = [];

    constructor(
        private http: HttpClient,
        private msg: MessageService,
        private confirmationService: ConfirmationService
    ) {}

    // ngOnChanges(changes: SimpleChanges): void {
    //     if (changes['selecteditem'] && this.selecteditem) {
    //         console.log('selecteditem', this.selecteditem);
    //         this.isUpdateMode = true;

    //         // 1️⃣ Pre-fill header fields from props
    //         this.formData.style = this.selecteditem.StyleCode || '';
    //         this.formData.buyer = this.selecteditem.BuyerId || '';

    //         // 2️⃣ Load buyer-wise styles first
    //         if (this.selecteditem.BuyerId) {
    //             this.onBuyerChange(Number(this.selecteditem.BuyerId), true);
    //         }

    //         // 3️⃣ Load full NOC data if NocId exists
    //         if (this.selecteditem.NocId) {
    //             this.loadNocData(this.selecteditem.NocId);
    //         }
    //     }
    // }



    ngOnChanges(changes: SimpleChanges): void {
    if (changes['selecteditem'] && this.selecteditem) {
        this.isUpdateMode = true;
        console.log("selectrd item",this.selecteditem)
        // 1️⃣ Pre-fill header fields
        this.formData.style = this.selecteditem.StlCode || '';
        this.formData.buyer = this.selecteditem.BuyerId || '';

        // 2️⃣ Load buyer-wise styles first
        if (this.selecteditem.BuyerId) {
            this.onBuyerChangeforupdate(Number(this.selecteditem.BuyerId), Number(this.selecteditem.StlCode))
                .then(() => {
                    // 3️⃣ Load NOC data after styles & subcategories are ready
                    if (this.selecteditem.NocId) {
                        this.loadNocData(this.selecteditem.NocId);
                    }
                });
        } else if (this.selecteditem.NocId) {
            this.loadNocData(this.selecteditem.NocId);
        }
    }
}

    ngOnInit(): void {
        this.loadCompanylist();
        this.loadBuyerlist();
        this.loadPartsAndWastage();
    }


onBuyerChangeforupdate(
    buyerId: number,
    styleCode: number
): Promise<void> {
    return new Promise((resolve, reject) => {
        if (!buyerId) return resolve();

        this.loader = true;
        console.log("dat for update",buyerId,styleCode)
        this.http
            .get<any[]>(`${this.apiUrl}/api/v1/styleandnoc/buyerwisestylelist/${buyerId}`)
            .subscribe({
                next: async (data) => {
                    this.styleslist = data;
                    this.loader = false;

                    if ( styleCode) {
                        const styleObj = this.styleslist.find(
                            (s) => s.StyleCode === this.formData.style
                        );

                        if (styleObj) {
                            this.selectedStyle = styleObj;
                            this.formData.style = styleObj.StyleCode;
                            this.formData.supplier = styleObj.SupplierName;
                            console.log("styleobj" , styleObj)

                            // 🔥 IMPORTANT FIX
                            await Promise.all([
                                this.loadsubcategoryUpdate(styleObj.StyleCode),
                                this.loadSizeWisePcsUpdate(styleObj.StyleCode)
                            ]);
                        }
                    }

                    resolve();
                },
                error: () => {
                    this.loader = false;
                    reject();
                }
            });
    });
}




loadsubcategoryUpdate(stlcode: number, yarnData?: any[]): Promise<void> {
    return new Promise((resolve, reject) => {
        this.loader = true;

        this.http
            .get<any[]>(`${this.apiUrl}/api/v1/nocform/section-one/subcategory?stlid=${stlcode}`)
            .subscribe({
                next: (data) => {
                    this.subcategoryList = data;

                    if (yarnData?.length) {
                        this.subcategoryList = this.subcategoryList.map((sub) => {
                            const found = yarnData.find(
                                (y: any) =>
                                    y.SubcatId === sub.subcatid &&
                                    y.ColorId === sub.colorid
                            );
                            return { ...sub, noc_lbs: found ? found.NocLbsQty : 0 };
                        });
                    }

                    this.loader = false;
                    resolve();
                },
                error: () => {
                    this.loader = false;
                    reject();
                }
            });
    });
}


loadSizeWisePcsUpdate(stlcode: number): Promise<void> {
    return new Promise((resolve, reject) => {
        this.sizewisepcs = [];

        this.http
            .get<any[]>(`${this.apiUrl}/api/v1/nocform/section-three/sizewisepcs?stlid=${stlcode}`)
            .subscribe({
                next: (data) => {
                    this.sizewisepcs = this.groupByColor(data);
                    resolve();
                },
                error: () => {
                    reject();
                }
            });
    });
}






    loadNocData(nocId: number) {
        console.log('Loading NOC ID:', nocId);
        this.loader = true;

        this.http.get<any>(`${this.apiUrl}/api/v1/nocform/getnoc/${nocId}`).subscribe({
            next: (res) => {
                console.log('Loaded NOC Data:', res);

                // Update header fields if not already
                this.formData.style = res.header?.StyleCode || this.formData.style;
                this.formData.buyer = res.header?.BuyerCode || this.formData.buyer;

                // 1️⃣ Yarn NOC LBS
                if (res.yarn?.length) {
                    // If subcategoryList is already loaded, map immediately
                    if (this.subcategoryList?.length) {
                        this.subcategoryList = this.subcategoryList.map((sub) => {
                            const found = res.yarn.find((y: any) => y.SubcatId === sub.subcatid && y.ColorId === sub.colorid);
                            return { ...sub, noc_lbs: found ? found.NocLbsQty : 0 };
                        });
                    } else {
                        // If subcategoryList not yet loaded, pass yarn data to loadsubcategory
                        this.loadsubcategory(Number(this.formData.style), res.yarn);
                    }
                }

                // 2️⃣ Size-wise PCS
                if (res.size?.length) {
                    this.sizewisepcs.forEach((color) => {
                        color.sizes.forEach((size: any) => {
                            const found = res.size.find((s: any) => s.SizeNameId === size.SizCod);
                            if (found) size.dzwt = found.DzWt;
                        });
                    });
                }

                // 3️⃣ Parts
                if (res.parts?.length) {
                    this.partsList = this.partsList.map((p) => {
                        const found = res.parts.find((x: any) => x.PartID === p.id);
                        return { ...p, value: found ? found.Value : 0 };
                    });
                }

                // 4️⃣ Process Wastage
                if (res.process?.length) {
                    this.processWastage = this.processWastage.map((p) => {
                        const found = res.process.find((x: any) => x.ProcessWastageID === p.id);
                        return {
                            ...p,
                            percent: found ? found.PercentValue : null,
                            lot: found ? found.Lot : null
                        };
                    });
                }

                this.loader = false;
            },
            error: () => {
                this.loader = false;
                this.msg.add({
                    severity: 'error',
                    summary: 'Error',
                    detail: 'Failed to load NOC data'
                });
            }
        });
    }

    private loadPartsAndWastage(): void {
        this.loader = true;

        this.http.get<any[]>(`${this.apiUrl}/api/v1/nocform/partsnameandwastage`).subscribe({
            next: (data) => {
                // Filter parts
                console.log('data for parts and wastage', data);
                this.partsList = data[0]?.parts.map((item: any) => ({
                    id: item.ID,
                    name: item.Name,
                    value: item.Qty ?? 0
                }));

                // Filter process wastage
                this.processWastage = data[0]?.processes.map((item: any) => ({
                    id: item.ID,
                    name: item.Name,
                    percent: item.PercentValue,
                    lot: item.Lot
                }));

                console.log('Parts List', this.partsList);
                console.log('Process Wastage', this.processWastage);

                this.loader = false;
            },
            error: (err) => {
                this.loader = false;
                this.msg.add({
                    severity: 'error',
                    summary: 'Error',
                    detail: 'Failed to load parts and process wastage'
                });
            }
        });
    }

    loadCompanylist() {
        this.http.get<any>(`${this.apiUrl}/api/v1/styleandnoc/companylist`).subscribe({
            next: (data) => {
                this.companylist = data;

                console.log('company list', this.companylist);
            },
            error: (err) => {
                this.msg.add({
                    severity: 'error',
                    summary: 'Error',
                    detail: 'Failed to load company list'
                });
            }
        });
    }

    trackByStyle(index: number, item: any): number {
        return index;
    }

    loadBuyerlist() {
        this.http.get<any>(`${this.apiUrl}/api/v1/styleandnoc/buyerlist`).subscribe({
            next: (data) => {
                this.buyerlist = data.map((b: any) => ({
                    label: b.BuyerName,
                    value: b.BuyerId
                }));

                console.log('buyer list', this.buyerlist);
            },
            error: (err) => {
                this.msg.add({
                    severity: 'error',
                    summary: 'Error',
                    detail: 'Failed to load buyer list'
                });
            }
        });
    }

    // onBuyerChange(buyerId: number) {
    //   this.formData.style = '';

    //   if (!buyerId) return;
    //   this.loader = true;

    //   this.http
    //     .get<any[]>(`${this.apiUrl}/api/v1/styleandnoc/buyerwisestylelist/${buyerId}`)
    //     .subscribe({
    //       next: (data) => {

    //          this.styleslist = data

    //           this.loader = false;

    //         console.log('styles for buyer', this.styleslist);

    //       },
    //       error: () => {
    //           this.loader = false;

    //         this.msg.add({
    //           severity: 'error',
    //           summary: 'Error',
    //           detail: 'Failed to load styles'
    //         });
    //       }
    //     },

    //   );
    // }

    onBuyerChange(buyerId: number, preselectStyle: boolean = false) {
        if (!buyerId) return;
        this.loader = true;
        console.log('buyerid', buyerId);
        this.http.get<any[]>(`${this.apiUrl}/api/v1/styleandnoc/buyerwisestylelist/${buyerId}`).subscribe({
            next: (data) => {
                this.styleslist = data;
                this.loader = false;
                console.log('Styles for buyer:', this.styleslist);

                if (preselectStyle && this.formData.style) {
                    // Pre-select style object
                    const styleObj = this.styleslist.find((s) => s.StyleCode === this.formData.style);
                    if (styleObj) {
                        this.selectedStyle = styleObj;
                        this.formData.style = styleObj.StyleCode;
                        this.formData.supplier = styleObj.SupplierName;

                        // Load subcategories and size-wise pcs for this style
                        this.loadsubcategory(Number(styleObj.StyleCode));
                        this.loadSizeWisePcs(Number(styleObj.StyleCode));
                    }
                }
            },
            error: () => {
                this.loader = false;
                this.msg.add({
                    severity: 'error',
                    summary: 'Error',
                    detail: 'Failed to load styles'
                });
            }
        });
    }

    onStyleSelect(event: any) {
        this.subcategoryList = [];
        this.loader = true;
        const style = event.value; // FULL OBJECT
        console.log('Selected style object:', style);

        // Example usage
        this.formData.style = style.StyleCode;
        this.formData.supplier = style.SupplierName;

        try {
            this.loadsubcategory(style.StyleCode);
            this.loadSizeWisePcs(style.StyleCode);
        } catch (error) {
            this.loader = false;
        }
    }

    loadsubcategory(stlcode: number, yarnData?: any[]) {
        this.loader = true;
        this.http.get<any[]>(`${this.apiUrl}/api/v1/nocform/section-one/subcategory?stlid=${stlcode}`).subscribe({
            next: (data) => {
                this.subcategoryList = data;
                if (yarnData?.length) {
                    this.subcategoryList = this.subcategoryList.map((sub) => {
                        const found = yarnData.find((y: any) => y.SubcatId === sub.subcatid && y.ColorId === sub.colorid);
                        return { ...sub, noc_lbs: found ? found.NocLbsQty : 0 };
                    });
                }
                this.loader = false;
                console.log('subcategory list for style', this.subcategoryList);
            },
            error: () => {
                this.loader = false;
                this.msg.add({
                    severity: 'error',
                    summary: 'Error',
                    detail: 'Failed to load styles'
                });
            }
        });
    }

    loadSizeWisePcs(stlcode: number) {
        // this.loader = true;

        this.sizewisepcs = [];
        console.log('inned');
        this.http.get<any[]>(`${this.apiUrl}/api/v1/nocform/section-three/sizewisepcs?stlid=${stlcode}`).subscribe({
            next: (data) => {
                console.log('raw siz data', data);
                this.sizewisepcs = this.groupByColor(data);
                //  this.loader = false;
                console.log('sizewizepcs', this.sizewisepcs);
            },
            error: () => {
                // this.loader = false;
                this.msg.add({
                    severity: 'error',
                    summary: 'Error',
                    detail: 'Failed to load size wise pcs'
                });
            }
        });
    }

    groupByColor(data: any[]) {
        const grouped = data.reduce(
            (acc, item) => {
                if (!acc[item.ColorCod]) {
                    acc[item.ColorCod] = {
                        ColorCod: item.ColorCod,
                        color_name: item.color_name,
                        StlCod: item.StlCod,
                        sizes: []
                    };
                }

                acc[item.ColorCod].sizes.push({
                    size_name: item.size_name,
                    total_qty: item.total_qty,
                    dzwt: item.dzwt,
                    SizCod: item.SizCod,
                    StlCod: item.StlCod,
                    ColorCod: item.ColorCod,
                    pcs: item.total_qty,
                    slid: item.Slno
                });

                return acc;
            },
            {} as Record<number, any>
        );

        return Object.values(grouped);
    }

    /* =======================
     TABLE ACTIONS
     ======================= */

    getTotalQty(color: any): number {
        return color.sizes.reduce((sum: number, s: any) => sum + (s.total_qty || 0), 0);
    }

    getTotalDzWt(color: any): number {
        return color.sizes.reduce((sum: number, s: any) => sum + (Number(s.dzwt) || 0), 0);
    }

    /* =======================
     FORM ACTIONS
     ======================= */

    submit() {
        console.log("submitting form")
        if (!this.formData.style || !this.sizewisepcs.length) {
            this.msg.add({ severity: 'warn', summary: 'Warning', detail: 'Please select a style and fill size-wise data' });
            return;
        }

        this.confirmationService.confirm({
            message: `Are you sure you want to ${this.selecteditem?.NocId ? 'update' : 'create'}   this Noc?`,
            header: `Confirm ${this.selecteditem?.NocId ? 'Update' : 'Create'} Noc`,
            icon: 'pi pi-exclamation-triangle',
            accept: () => {
                saveNoc();
            },
            reject: () => {
                this.msg.add({ severity: 'info', summary: 'Rejected', detail: 'You have rejected' });
            }
        })


      const saveNoc = () => {
    // function body

        // Build the payload for API
        const payload = {
            Createdby: this.user?.id,
            StlCod: this.formData.style,
            buyerid: this.formData.buyer,
            subcatnoc: this.subcategoryList,
            ColorCod: this.sizewisepcs[0]?.ColorCod,
            nocid: this.selecteditem?.NocId,
            sizes: this.sizewisepcs.flatMap((color) =>
                color.sizes.map((size: any) => ({
                    SizCod: size.SizCod,
                    dzwt: size.dzwt,
                    total_qty: size.total_qty,
                    Slno: size.slid
                }))
            ),
            parts: this.partsList.map((p) => ({
                id: p.id,
                value: p.value
            })),
            processWastage: this.processWastage.map((p) => ({
                id: p.id,
                percent: p.percent,
                lot: p.lot
            }))
        };

        console.log('Payload to save:', payload);

        // this.loader = true;
        // return
        let url
        if (this.isUpdateMode) {
            url = `${this.apiUrl}/api/v1/nocform/updateNocForm/${this.selecteditem.NocId}`
        } else {
            url = `${this.apiUrl}/api/v1/nocform/saveNocForm`
}

        this.http.post(url, payload).subscribe({
            next: (res: any) => {
                this.loader = false;
                if (res.success) {
                    this.msg.add({ severity: 'success', summary: 'Success', detail: 'Data saved successfully' });
                } else {
                    this.msg.add({ severity: 'error', summary: 'Error', detail: res.message });
                }
            },
            error: (err) => {
                this.loader = false;
                this.msg.add({ severity: 'error', summary: 'Error', detail: 'Failed to save data' });
                console.error(err);
            }
        });

        };
    }

    onCancel(): void {
        console.warn('NOC Form cancelled');
    }
}















