import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment.development';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { Cuenta } from '../models/cuenta.model';

type SaveCuentaDto = Pick<Cuenta,'clienteId'|'numeroCuenta'|'tipoCuenta'|'saldoInicial'>;

@Injectable({ providedIn: 'root' })
export class CuentasService {
  private http = inject(HttpClient);
  private baseUrl = `${environment.apiBaseUrl}/Cuentas`; // o '/api/Cuentas' con proxy

  getAll(): Observable<Cuenta[]> {
    return this.http.get<Cuenta[]>(this.baseUrl);
  }

  getById(id: number): Observable<Cuenta> {
    return this.http.get<Cuenta>(`${this.baseUrl}/${id}`);
  }

  getByNumeroCuenta(numeroCuenta: string): Observable<Cuenta | null> {
    const url = `${this.baseUrl}/por-numero/${encodeURIComponent(numeroCuenta)}`;
    return this.http.get<Cuenta>(url).pipe(
      catchError(err => (err.status === 404 ? of(null) : (() => { throw err; })()))
    );
  }

  create(body: SaveCuentaDto): Observable<Cuenta> {
    return this.http.post<Cuenta>(this.baseUrl, body);
  }

  update(id: number, body: SaveCuentaDto): Observable<Cuenta> {
    return this.http.put<Cuenta>(`${this.baseUrl}/${id}`, body);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
