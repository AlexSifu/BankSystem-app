import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { HttpErrorResponse } from '@angular/common/http';

import {
  ReportesService,
  ReporteQuery,
  ReportePdfResp,
  ReporteDato
} from './reportes.service';

import { environment } from '../../../../environments/environment.development';

describe('ReportesService', () => {
  let svc: ReportesService;
  let http: HttpTestingController;
  const baseUrl = `${environment.apiBaseUrl}/Reportes`;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
    });
    svc = TestBed.inject(ReportesService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('GET /Reportes con params (pdf=false) retorna ReporteDato', () => {
    const q: ReporteQuery = {
      clienteId: 1,
      fechaInicio: '2025-09-01',
      fechaFin: '2025-09-10',
      pdf: false
    };

    const mock: ReporteDato = {
      cliente: 'Alex',
      fechaInicio: '2025-09-01T00:00:00Z',
      fechaFin: '2025-09-10T00:00:00Z',
      movimientos: [
        {
          fecha: '2025-09-03T10:00:00Z',
          cliente: 'Alex',
          numeroCuenta: '001',
          tipo: 'Ahorros',
          saldoInicial: 1000,
          estado: true,
          movimiento: 100,
          saldoDisponible: 1100,
          tipoMovimiento: 'Deposito'
        }
      ]
    };

    svc.getReporte(q).subscribe(res => {
      // Narrowing runtime: debe tener 'movimientos'
      expect((res as ReporteDato).movimientos).toBeDefined();
      expect((res as ReporteDato).movimientos!.length).toBe(1);
    });

    const req = http.expectOne(r => r.url === baseUrl);
    expect(req.request.method).toBe('GET');
    expect(req.request.params.get('clienteId')).toBe('1');
    expect(req.request.params.get('fechaInicio')).toBe('2025-09-01');
    expect(req.request.params.get('fechaFin')).toBe('2025-09-10');
    expect(req.request.params.get('pdf')).toBe('false');

    req.flush(mock);
  });

  it('GET /Reportes con params (pdf=true) retorna ReportePdfResp', () => {
    const q: ReporteQuery = {
      clienteId: 2,
      fechaInicio: '2025-08-01',
      fechaFin: '2025-08-31',
      pdf: true
    };
    const mock: ReportePdfResp = { reporteBase64: 'JVBERi0xLjQKJ...' };

    svc.getReporte(q).subscribe(res => {
      expect((res as ReportePdfResp).reporteBase64).toBeTruthy();
    });

    const req = http.expectOne(r => r.url === baseUrl);
    expect(req.request.method).toBe('GET');
    expect(req.request.params.get('clienteId')).toBe('2');
    expect(req.request.params.get('fechaInicio')).toBe('2025-08-01');
    expect(req.request.params.get('fechaFin')).toBe('2025-08-31');
    expect(req.request.params.get('pdf')).toBe('true');

    req.flush(mock);
  });

  it('propaga 400 con mensaje del backend', () => {
    const q: ReporteQuery = {
      clienteId: 1,
      fechaInicio: '2025-09-10',
      fechaFin: '2025-09-01',
      pdf: false
    };
    const errorBody = { mensaje: 'Rango de fecha inválido.' };

    svc.getReporte(q).subscribe({
      next: () => fail('debería fallar con 400'),
      error: (e: HttpErrorResponse) => {
        expect(e.status).toBe(400);
        expect(e.error).toEqual(errorBody);
      }
    });

    const req = http.expectOne(r => r.url === baseUrl);
    expect(req.request.method).toBe('GET');
    expect(req.request.params.get('clienteId')).toBe('1');
    expect(req.request.params.get('pdf')).toBe('false');

    req.flush(errorBody, { status: 400, statusText: 'Bad Request' });
  });

  it('envía fechas exactamente como se pasan (con T/HH:mm:ss si aplica)', () => {
    const q: ReporteQuery = {
      clienteId: 3,
      fechaInicio: '2025-09-01T00:00:00',
      fechaFin: '2025-09-30T23:59:59',
      pdf: false
    };

    svc.getReporte(q).subscribe(res => {
      // respuesta mínima válida para el caso pdf=false
      expect(res).toBeTruthy();
    });

    const req = http.expectOne(r => r.url === baseUrl);
    expect(req.request.method).toBe('GET');
    expect(req.request.params.get('fechaInicio')).toBe('2025-09-01T00:00:00');
    expect(req.request.params.get('fechaFin')).toBe('2025-09-30T23:59:59');
    expect(req.request.params.get('pdf')).toBe('false');

    // Respuesta mínima como ReporteDato
    req.flush({ cliente: '', fechaInicio: '', fechaFin: '', movimientos: [] } as ReporteDato);
  });
});
