// src/app/features/movimientos/services/movimientos.service.spec.ts
import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { HttpErrorResponse } from '@angular/common/http';

import { MovimientosService } from './movimientos.service';
import { environment } from '../../../../environments/environment.development';

describe('MovimientosService', () => {
  let svc: MovimientosService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
    });
    svc = TestBed.inject(MovimientosService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('GET /Movimientos devuelve la lista', () => {
    const mock = [
      { id: 1, numeroCuenta: '001', tipoMovimiento: 'Deposito', valor: 100 },
      { id: 2, numeroCuenta: '001', tipoMovimiento: 'Retiro', valor: 50 },
    ];

    svc.getAll().subscribe(res => expect(res).toEqual(mock as any));

    const req = http.expectOne(`${environment.apiBaseUrl}/Movimientos`);
    expect(req.request.method).toBe('GET');
    req.flush(mock);
  });

  it('GET /Movimientos/{id} devuelve el movimiento', () => {
    const mock = { id: 7, numeroCuenta: '123', tipoMovimiento: 'Deposito', valor: 200 };

    svc.getById(7).subscribe(res => expect(res).toEqual(mock as any));

    const req = http.expectOne(`${environment.apiBaseUrl}/Movimientos/7`);
    expect(req.request.method).toBe('GET');
    req.flush(mock);
  });

  it('POST /Movimientos crea y retorna el movimiento', () => {
    const payload = { numeroCuenta: '001', tipoMovimiento: 'Deposito', valor: 100 };
    const created = { id: 10, ...payload };

    svc.create(payload).subscribe(res => expect(res).toEqual(created as any));

    const req = http.expectOne(`${environment.apiBaseUrl}/Movimientos`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(payload);
    req.flush(created);
  });

  it('PUT /Movimientos/{id} actualiza y retorna el movimiento', () => {
    const payload = { numeroCuenta: '001', tipoMovimiento: 'Retiro', valor: 20 };
    const updated = { id: 5, ...payload };

    svc.update(5, payload).subscribe(res => expect(res).toEqual(updated as any));

    const req = http.expectOne(`${environment.apiBaseUrl}/Movimientos/5`);
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual(payload);
    req.flush(updated);
  });

  it('DELETE /Movimientos/{id} elimina (void)', () => {
    svc.delete(3).subscribe(res => expect(res).toBeUndefined());

    const req = http.expectOne(`${environment.apiBaseUrl}/Movimientos/3`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });

  describe('Errores', () => {
    it('propaga 400 con cuerpo del backend', () => {
      const errorBody = { mensaje: 'Movimiento inválido.' };

      svc.create({ numeroCuenta: 'x', tipoMovimiento: 'Deposito', valor: -1 }).subscribe({
        next: () => fail('debería fallar con 400'),
        error: (e: HttpErrorResponse) => {
          expect(e instanceof HttpErrorResponse).toBe(true);
          expect(e.status).toBe(400);
          expect(e.error).toEqual(errorBody);
        }
      });

      const req = http.expectOne(`${environment.apiBaseUrl}/Movimientos`);
      expect(req.request.method).toBe('POST');
      req.flush(errorBody, { status: 400, statusText: 'Bad Request' });
    });

    it('propaga 500', () => {
      svc.getById(999).subscribe({
        next: () => fail('debería fallar con 500'),
        error: (e: HttpErrorResponse) => {
          expect(e.status).toBe(500);
        }
      });

      const req = http.expectOne(`${environment.apiBaseUrl}/Movimientos/999`);
      expect(req.request.method).toBe('GET');
      req.flush({ mensaje: 'Error interno' }, { status: 500, statusText: 'Server Error' });
    });
  });
});
