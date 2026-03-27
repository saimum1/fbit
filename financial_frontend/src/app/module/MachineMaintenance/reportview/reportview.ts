import { Component, Input, OnChanges, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { CardModule } from 'primeng/card';
import { RouterModule } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { environment } from 'src/environments/environment';
import { buildFileUrl } from '@/module/usermanagement/profile/imagebuilder';

@Component({
  selector: 'app-reportview',
  standalone: true,
  imports: [CommonModule, TableModule, ButtonModule, TagModule, CardModule, RouterModule],
  templateUrl: './reportview.html',
  styleUrl: './reportview.scss'
})
export class Reportview implements OnInit,OnChanges {

  @Input() selecteddata: any;
  data: any = {};
  private apiUrl= environment.productionApiUrl


  approvalList: { label: string; status: string ;signature: string}[] = [];

    constructor(
    private http: HttpClient,
  ) {}


  ngOnInit(): void {}

  ngOnChanges(): void {
    if (!this.selecteddata) return;
    this.loadRportData(this.selecteddata?.compId)
    console.log("report data",this.selecteddata)

  }



  loadRportData(complainid: any) {
     this.http.get<any>(this.apiUrl+'/api/v1/dashboard/report?compId='+complainid+'').subscribe({
      next: data => {
         console.log("report dataxxx",data[0])
            this.data = data[0];
        this.prepareApprovals(data[0]);

      },
      error: err => console.error('Error loading units', err)
    });
  }

  prepareApprovals(reportdata:any) {
    const d = this.selecteddata;
    console.log("report approval data",d)
    this.approvalList = [];

    // if (d.technicalOfficerAppStatus) {
    //   this.approvalList.push({
    //     label: 'Technical Officer',
    //     status: d.technicalOfficerAppStatus
    //   });
    // }

      if (d.pmApvStatus) {
      this.approvalList.push({
        label: 'Unit Production Head',
        status: d.pmApvStatus,
        signature:buildFileUrl(reportdata.PMUserSignature) 
      });
    }

    if (d.technicalManagerAppStatus) {
      this.approvalList.push({
        label: 'Technical Manager',
        status: d.technicalManagerAppStatus,
        signature:buildFileUrl(reportdata.TechnicalManagerAppSignature)
      });
    }

    if (d.dgmApvStatus) {
      this.approvalList.push({
        label: 'Technical DGM',
        status: d.dgmApvStatus,
        signature:buildFileUrl(reportdata.DGMUserSignature)
      });
    }


    console.log("approval list",this.approvalList)
  
  }

  printPDF() {
    const printContent = document.getElementById('pdf-content');
    if (!printContent) return;

    const originalContents = document.body.innerHTML;

    const style = document.createElement('style');

    document.head.appendChild(style);

    document.body.innerHTML = printContent.innerHTML;

    window.print();

    document.body.innerHTML = originalContents;
    document.head.removeChild(style);
  }

}