import { TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';

// Opción 1: usar expect de Jest cuando necesites objectContaining / matchers de Jest
import { expect as jestExpect } from '@jest/globals';

import { ReportesHomeComponent } from './reportes-home.component';
import { ReportesService } from '../../services/reportes.service';
import { ClientesService } from '../../../clientes/services/clientes.service';

describe('ReportesHomeComponent', () => {
  let getReporteMock = jest.fn();
  let getAllClientesMock = jest.fn();

  // Spy para silenciar/asegurar console.error en este describe
  let consoleErrorSpy: jest.SpyInstance;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ReportesHomeComponent],
      providers: [
        { provide: ReportesService, useValue: { getReporte: getReporteMock } },
        { provide: ClientesService, useValue: { getAll: getAllClientesMock } },
      ],
    }).compileComponents();

    getReporteMock.mockReset();
    getAllClientesMock.mockReset();
    getAllClientesMock.mockReturnValue(of([{ id: 1, nombre: 'Alex', identificacion: 'DNI' }]));

    // Silencia console.error para evitar ruido por el 400 simulado
    consoleErrorSpy = jest.spyOn(console, 'error').mockImplementation(() => {});
  });

  afterEach(() => {
    consoleErrorSpy.mockRestore();
  });

  it('no llama getReporte si fechaInicio > fechaFin (validador rango)', () => {
    const fixture = TestBed.createComponent(ReportesHomeComponent);
    const cmp = fixture.componentInstance;
    fixture.detectChanges();

    cmp.form.patchValue({ clienteId: 1, fechaInicio: '2025-09-10', fechaFin: '2025-09-01', pdf: false });
    cmp.consultar();

    expect(getReporteMock).not.toHaveBeenCalled();
    expect(cmp.errorMsg).toContain('inicio');
  });

  it('400 {mensaje} que menciona fecha → error en fechaInicio/fechaFin', () => {
    const fixture = TestBed.createComponent(ReportesHomeComponent);
    const cmp = fixture.componentInstance;
    fixture.detectChanges();

    cmp.form.patchValue({ clienteId: 1, fechaInicio: '2025-09-01', fechaFin: '2025-09-10', pdf: false });

    const httpErr = new HttpErrorResponse({
      status: 400,
      error: { mensaje: 'Rango de fecha inválido.' }
    });
    getReporteMock.mockReturnValue(throwError(() => httpErr));

    cmp.consultar();

    expect(cmp.errorMsg).toContain('Rango');
    expect(cmp.form.get('fechaInicio')?.errors?.['server']).toBeTruthy();
    expect(cmp.form.get('fechaFin')?.errors?.['server']).toBeTruthy();

    // (opcional) afirmar que el error fue logueado
    jestExpect(consoleErrorSpy).toHaveBeenCalledWith(
      jestExpect.objectContaining({ name: 'HttpErrorResponse', status: 400 })
    );
  });
});
