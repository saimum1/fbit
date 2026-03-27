import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

export interface ZoneI {
  zoneId: number;
  zoneName: string;
  unitId: number;
}


@Injectable({
  providedIn: 'root'
})
export class ZoneService {
  private baseUrl = environment.productionApiUrl + '/api/v1';

  constructor(private http: HttpClient) {}

  // getZonesByUnit(unitId: number) {
  // return this.http.get<ZoneI[]>(
  //   `${this.baseUrl}/zone/by-unit/${unitId}`
  // );

  getZonesByUnit(unitId: number): Observable<ZoneI[]> {
      return this.http.get<ZoneI[]>(`${this.baseUrl}/zone/by-unit/${unitId}`);
    }
    
}