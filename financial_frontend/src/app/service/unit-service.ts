import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

export interface UnitI {
  unitId: number;
  unitName: string;
  isActive: boolean;
}

@Injectable({ providedIn: 'root'})
export class UnitService {
   private baseUrl = environment.productionApiUrl;

  constructor(private http: HttpClient) {}

  getActiveUnits(): Observable<UnitI[]> {
    return this.http.get<UnitI[]>(`${this.baseUrl}/unit/active`);
  }
}
