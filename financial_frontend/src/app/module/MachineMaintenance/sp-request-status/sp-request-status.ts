import { Component } from '@angular/core';
import { Approvalpage } from "../approvalpage/approvalpage";

interface SpareItem {
  partName: string;
  unit: string;
  price: string;
  status: 'Waiting' | 'Processing' | 'Completed' | 'Rejected';
}

@Component({
  selector: 'app-sp-request-status',
  standalone: true,
  imports: [ Approvalpage],
  templateUrl: './sp-request-status.html',
  styleUrl: './sp-request-status.scss'
})
export class SpRequestStatusComponent {

 

}
