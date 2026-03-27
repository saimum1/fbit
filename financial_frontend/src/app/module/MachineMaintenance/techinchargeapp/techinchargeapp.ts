
import { HttpClient } from '@angular/common/http';
import { Component, SimpleChanges } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { environment } from 'src/environments/environment';
import { Approvalpage } from "../approvalpage/approvalpage";


@Component({
  selector: 'app-techinchargeapp',
  imports: [FormsModule, Approvalpage],
  templateUrl: './techinchargeapp.html',
  styleUrl: './techinchargeapp.scss'
})
export class Techinchargeapp {


  constructor(private http: HttpClient, private msg: MessageService) {}

  ngOnChanges(changes: SimpleChanges): void {

  }

  ngOnInit(): void {
  }



}
