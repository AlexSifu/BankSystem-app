import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment.development';
import { Movimiento } from '../models/movimiento.model';

@Injectable({ providedIn: 'root' })
export class MovimientosService {
  private http = inject(HttpClient);

  // baseUrl apunta al recurso, sin repetir /api
  private baseUrl = `${environment.apiBaseUrl}/Movimientos`;

  createByNumero(dto: { numeroCuenta: string; tipoMovimiento: 'Deposito'|'Retiro'; valor: number; }): Observable<Movimiento> {
    return this.http.post<Movimiento>(this.baseUrl, dto); // POST http://localhost:8080/api/Movimientos
  }

  getAll(): Observable<Movimiento[]> {
    return this.http.get<Movimiento[]>(this.baseUrl);
  }
  getById(id: number): Observable<Movimiento> {
    return this.http.get<Movimiento>(`${this.baseUrl}/${id}`);
  }
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
