import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../../../environments/environment.development';
import { Observable } from 'rxjs';

export interface ReporteQuery {
  clienteId: number;
  fechaInicio: string; // yyyy-MM-dd o yyyy-MM-ddTHH:mm:ss
  fechaFin:    string; // idem
  pdf: boolean;
}

export interface ReportePdfResp { reporteBase64: string; }

export interface ReporteDato {
  cliente: string;
  fechaInicio: string; // ISO
  fechaFin: string;    // ISO
  movimientos: Array<{
    fecha: string;
    cliente: string;
    numeroCuenta: string;
    tipo: string;
    saldoInicial: number;
    estado: boolean;
    movimiento: number;
    saldoDisponible: number;
    tipoMovimiento: string;
  }>;
}

@Injectable({ providedIn: 'root' })
export class ReportesService {
  private http = inject(HttpClient);
  private baseUrl = `${environment.apiBaseUrl}/Reportes`; // p.ej. /api/Reportes

  getReporte(q: ReporteQuery): Observable<ReportePdfResp | ReporteDato> {
    const params = new HttpParams()
      .set('clienteId', String(q.clienteId))
      .set('fechaInicio', q.fechaInicio)
      .set('fechaFin', q.fechaFin)
      .set('pdf', String(q.pdf));
    return this.http.get<ReportePdfResp | ReporteDato>(this.baseUrl, { params });
  }
}
