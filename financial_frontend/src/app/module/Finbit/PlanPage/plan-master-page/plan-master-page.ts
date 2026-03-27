// import { Component } from '@angular/core';
// import { PlanInformationPage } from "../plan-information-page/plan-information-page";

// @Component({
//   selector: 'app-plan-master-page',
//   imports: [PlanInformationPage],
//   templateUrl: './plan-master-page.html',
//   styleUrl: './plan-master-page.scss',
// })
// export class PlanMasterPage {

// }


import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PlanInformationPage } from "../plan-information-page/plan-information-page";
export interface Plan {
  planName: string;
  shortName: string;
  industryProductType: string;
  linkWithRollupPlan: string;
  forecastStartMonth: string;
  year: number;
  forecastLength: number;
  forecastType: 'roll' | 'move';
  logoUrl?: string;
}

export interface Tab {
  key: 'info' | 'calendar' | 'reference';
  label: string;
}

@Component({
  selector: 'app-plan-master-page',
  standalone: true,
  imports: [
    CommonModule,
    PlanInformationPage
],
  templateUrl: './plan-master-page.html',
  styleUrl: './plan-master-page.scss',
})
export class PlanMasterPage implements OnInit {

  // ── State ────────────────────────────────────────────────
  activeTab: Tab['key'] = 'info';
  updateMode = false;
  showLoader = false;
  isExpanded = false;

  tabs: Tab[] = [
    { key: 'info',      label: 'Plan Information' },
    { key: 'calendar',  label: 'Plan calendar'    },
    { key: 'reference', label: 'Reference data'   },
  ];

  plan: Plan = {
    planName:            '',
    shortName:           '',
    industryProductType: '',
    linkWithRollupPlan:  '',
    forecastStartMonth:  'January',
    year:                new Date().getFullYear(),
    forecastLength:      5,
    forecastType:        'roll',
  };

  // ── Lifecycle ────────────────────────────────────────────
  ngOnInit(): void {
    // If editing an existing plan, set updateMode = true
    // and populate `this.plan` from a service, e.g.:
    // this.planService.get(id).subscribe(p => { this.plan = p; this.updateMode = true; });
  }

  // ── Tab ──────────────────────────────────────────────────
  selectTab(key: Tab['key']): void {
    this.activeTab = key;
  }

  toggleExpand(): void {
    this.isExpanded = !this.isExpanded;
  }

  // ── Actions ──────────────────────────────────────────────
  submitPlan(): void {
    this.showLoader = true;

    // Replace with real service call, e.g.:
    // this.planService.save(this.plan).subscribe({
    //   next: () => { this.showLoader = false; },
    //   error: () => { this.showLoader = false; },
    // });

    setTimeout(() => {
      this.showLoader = false;
      console.log('Plan saved:', this.plan);
    }, 800);
  }

  close(): void {
    // Navigate away or emit event to parent
    console.log('Closed');
  }
}