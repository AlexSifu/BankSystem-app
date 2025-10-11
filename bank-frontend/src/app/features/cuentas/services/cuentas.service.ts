import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment.development';
import { Cuenta, CreateCuentaDto, UpdateCuentaDto, UpdateEstadoCuentaRequest } from '../models/cuenta.model';

@Injectable({ providedIn: 'root' })
export class CuentasService {
  private http = inject(HttpClient);
  private baseUrl = `${environment.apiBaseUrl}/Cuentas`;

  getAll(): Observable<Cuenta[]> {
    return this.http.get<Cuenta[]>(this.baseUrl);
  }

  getById(id: number): Observable<Cuenta> {
    return this.http.get<Cuenta>(`${this.baseUrl}/${id}`);
  }

  // nuevo: buscar por número (para compatibilidad con backend)
  getByNumero(numeroCuenta: string): Observable<Cuenta | null> {
    return this.http.get<Cuenta>(`${this.baseUrl}/por-numero/${encodeURIComponent(numeroCuenta)}`);
  }
  // Alias para compatibilidad con componentes que llaman getByNumeroCuenta
getByNumeroCuenta(numero: string) {
  return this.http.get<any>(`${this.baseUrl}/por-numero/${encodeURIComponent(numero)}`);
}



  create(dto: CreateCuentaDto): Observable<Cuenta> {
    return this.http.post<Cuenta>(this.baseUrl, dto);
  }

  update(id: number, dto: UpdateCuentaDto): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, dto);
  }

  // nuevo: actualizar solo el estado
  updateEstado(id: number, body: UpdateEstadoCuentaRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}/estado`, body);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
