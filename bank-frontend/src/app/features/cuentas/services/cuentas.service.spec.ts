import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { HttpErrorResponse } from '@angular/common/http';

import { CuentasService } from './cuentas.service';
import { environment } from '../../../../environments/environment.development';

describe('CuentasService', () => {
  let svc: CuentasService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
    });
    svc = TestBed.inject(CuentasService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('GET /Cuentas devuelve la lista', () => {
    const mock = [{ id: 1, numeroCuenta: '001' }];
    svc.getAll().subscribe(res => expect(res).toEqual(mock as any));
    const req = http.expectOne(`${environment.apiBaseUrl}/Cuentas`);
    expect(req.request.method).toBe('GET');
    req.flush(mock);
  });

  it('GET /Cuentas/{id} devuelve la cuenta', () => {
    const mock = { id: 7, numeroCuenta: '007' };
    svc.getById(7).subscribe(res => expect(res).toEqual(mock as any));
    const req = http.expectOne(`${environment.apiBaseUrl}/Cuentas/7`);
    expect(req.request.method).toBe('GET');
    req.flush(mock);
  });

  it('POST /Cuentas crea y retorna la cuenta', () => {
    const payload = { clienteId: 1, numeroCuenta: '001', tipoCuenta: 'Ahorros', saldoInicial: 1000 };
    const created = { id: 10, ...payload };

    svc.create(payload as any).subscribe(res => expect(res).toEqual(created as any));

    const req = http.expectOne(`${environment.apiBaseUrl}/Cuentas`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(payload);
    req.flush(created);
  });

  it('PUT /Cuentas/{id} actualiza y retorna la cuenta', () => {
    const payload = { clienteId: 1, numeroCuenta: '001', tipoCuenta: 'Corriente', saldoInicial: 2000 };
    const updated = { id: 5, ...payload };

    svc.update(5, payload as any).subscribe(res => expect(res).toEqual(updated as any));

    const req = http.expectOne(`${environment.apiBaseUrl}/Cuentas/5`);
    expect(req.request.method).toBe('PUT');
    expect(req.request.body).toEqual(payload);
    req.flush(updated);
  });

  it('DELETE /Cuentas/{id} elimina (void)', () => {
    svc.delete(3).subscribe(res => expect(res).toBeUndefined());
    const req = http.expectOne(`${environment.apiBaseUrl}/Cuentas/3`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });

  describe('getByNumeroCuenta', () => {
    it('200 → retorna la cuenta', () => {
      const numero = '001';
      const expectedUrl = `${environment.apiBaseUrl}/Cuentas/por-numero/${encodeURIComponent(numero)}`;
      const mock = { id: 1, numeroCuenta: '001' };

      svc.getByNumeroCuenta(numero).subscribe(res => expect(res).toEqual(mock as any));

      const req = http.expectOne(expectedUrl);
      expect(req.request.method).toBe('GET');
      req.flush(mock);
    });

    it('404 → retorna null (no lanza error)', () => {
      const numero = 'NO-EXISTE';
      const expectedUrl = `${environment.apiBaseUrl}/Cuentas/por-numero/${encodeURIComponent(numero)}`;

      svc.getByNumeroCuenta(numero).subscribe(res => {
        expect(res).toBeNull();
      });

      const req = http.expectOne(expectedUrl);
      expect(req.request.method).toBe('GET');
      req.flush({ mensaje: 'No encontrada' }, { status: 404, statusText: 'Not Found' });
    });

    it('500 → re-lanza el error', () => {
      const numero = '001';
      const expectedUrl = `${environment.apiBaseUrl}/Cuentas/por-numero/${encodeURIComponent(numero)}`;

      svc.getByNumeroCuenta(numero).subscribe({
        next: () => fail('debería fallar con 500'),
        error: (e: HttpErrorResponse) => {
          expect(e instanceof HttpErrorResponse).toBe(true);
          expect(e.status).toBe(500);
        }
      });

      const req = http.expectOne(expectedUrl);
      expect(req.request.method).toBe('GET');
      req.flush({ mensaje: 'Error interno' }, { status: 500, statusText: 'Server Error' });
    });

    it('encodea correctamente la URL (espacios y /)', () => {
      const numero = '001 02/03';
      const encoded = encodeURIComponent(numero); // '001%2002%2F03'
      const expectedUrl = `${environment.apiBaseUrl}/Cuentas/por-numero/${encoded}`;

      svc.getByNumeroCuenta(numero).subscribe(() => { /* no importa la respuesta */ });

      const req = http.expectOne(expectedUrl);
      expect(req.request.method).toBe('GET');
      req.flush(null, { status: 404, statusText: 'Not Found' }); // devolver 404 para cerrar el observable
    });
  });
});
