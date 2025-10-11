import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../../../environments/environment.development';
import { Observable } from 'rxjs';

export interface ReportRow {
  fecha: string;
  cliente: string;
  numeroCuenta: string;
  tipo: string;
  saldoInicial: number;
  estado: boolean;
  movimiento: number;
  saldoDisponible: number;
  tipoMovimiento: string;
}

export interface ReportPayload {
  cliente: string;
  fechaInicio: string | Date;
  fechaFin: string | Date;
  movimientos: ReportRow[];
}

@Injectable({ providedIn: 'root' })
export class ReportesService {
  private http = inject(HttpClient);
  private baseUrl = `${environment.apiBaseUrl}/Reportes`; // <-- sin /api repetido

  get(clienteId: number, fechaInicio: string, fechaFin: string, pdf: boolean):
    Observable<ReportPayload | { reporteBase64: string }> {

    let params = new HttpParams()
      .set('clienteId', clienteId)
      .set('fechaInicio', fechaInicio)
      .set('fechaFin', fechaFin)
      .set('pdf', pdf);

    return this.http.get<ReportPayload | { reporteBase64: string }>(this.baseUrl, { params });
  }
}
