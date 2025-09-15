// movimientos.service.ts
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment.development';
import { Movimiento } from '../models/movimiento.model';

type SaveMovimientoDto = {
  numeroCuenta: string;
  tipoMovimiento: string;
  valor: number;
};

@Injectable({ providedIn: 'root' })
export class MovimientosService {
  private http = inject(HttpClient);
  private baseUrl = `${environment.apiBaseUrl}/Movimientos`;

  /** 🔹 Necesario para la grilla */
  getAll(): Observable<Movimiento[]> {
    return this.http.get<Movimiento[]>(this.baseUrl);
  }

  getById(id: number): Observable<Movimiento> {
    return this.http.get<Movimiento>(`${this.baseUrl}/${id}`);
  }

  create(body: SaveMovimientoDto): Observable<Movimiento> {
    return this.http.post<Movimiento>(this.baseUrl, body);
  }

  update(id: number, body: SaveMovimientoDto): Observable<Movimiento> {
    return this.http.put<Movimiento>(`${this.baseUrl}/${id}`, body);
  }

  /** 🔹 Necesario para eliminar desde la grilla */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
