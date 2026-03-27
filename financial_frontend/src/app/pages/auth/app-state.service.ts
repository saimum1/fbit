import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AppStateService {

  // Dashboard state
  private dashboardSource = new BehaviorSubject<boolean>(false);
  isDashboard$ = this.dashboardSource.asObservable();

  constructor() {}

  setDashboardState(value: boolean) {
    this.dashboardSource.next(value);
  }

  getDashboardState(): boolean {
    return this.dashboardSource.value;
  }
}
