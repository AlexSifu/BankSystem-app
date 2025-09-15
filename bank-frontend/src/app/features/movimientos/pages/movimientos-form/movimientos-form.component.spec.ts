import { TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';

import { MovimientosFormComponent } from './movimientos-form.component';
import { MovimientosService } from '../../services/movimientos.service';
import { CuentasService } from '../../../cuentas/services/cuentas.service';
import { provideRouter } from '@angular/router';
import { expect as jestExpect } from '@jest/globals';


describe('MovimientosFormComponent', () => {
  let createMock = jest.fn();
  let updateMock = jest.fn();
  let getByNumeroMock = jest.fn();

  // Spy para silenciar/asegurar console.error en este describe
  let consoleErrorSpy: jest.SpyInstance;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MovimientosFormComponent],
      providers: [
        provideRouter([]),
        { provide: MovimientosService, useValue: { create: createMock, update: updateMock, getById: jest.fn() } },
        { provide: CuentasService, useValue: { getByNumeroCuenta: getByNumeroMock, getById: jest.fn() } },
      ],
    }).compileComponents();

    // reset de mocks por test
    createMock.mockReset();
    updateMock.mockReset();
    getByNumeroMock.mockReset();

    // Ailencia console.error (evita ruido por el 400 simulado)
    consoleErrorSpy = jest.spyOn(console, 'error').mockImplementation(() => {});
  });

  afterEach(() => {
    // Restaura el console.error original
    consoleErrorSpy.mockRestore();
  });

  it('debe mostrar error del backend (mensaje) y marcar numeroCuenta en 400', () => {
    const fixture = TestBed.createComponent(MovimientosFormComponent);
    const cmp = fixture.componentInstance;

    // simula que la cuenta existe (lookup OK)
    getByNumeroMock.mockReturnValue(of({ numeroCuenta: '001', estado: true }));

    fixture.detectChanges();

    // llena el form
    cmp.form.patchValue({ numeroCuenta: '001', tipoMovimiento: 'Deposito', valor: 100 });
    // set cuentaInfo porque el submit exige cuentaInfo
    cmp.cuentaInfo = { numeroCuenta: '001', estado: true } as any;

    // al guardar, el servicio responde 400 con {mensaje}
    const httpErr = new HttpErrorResponse({
      status: 400,
      error: { mensaje: 'La cuenta está desactivada y no permite movimientos.' }
    });
    createMock.mockReturnValue(throwError(() => httpErr));

    cmp.submit();

    // assert del mensaje
    expect(cmp.errorMsg).toContain('desactivada');

    // assert del error de servidor en el control
    const ctrl = cmp.form.get('numeroCuenta')!;
    expect(ctrl.errors?.['server']).toBeTruthy();

    // (opcional pero útil) afirmar que se logueó el error
    expect(consoleErrorSpy).toHaveBeenCalled(); // opcional

    // usa el expect de Jest para objectContaining:
    jestExpect(consoleErrorSpy).toHaveBeenCalledWith(
      jestExpect.objectContaining({ name: 'HttpErrorResponse', status: 400 })
    );
  });

  it('no debe llamar create/update si el form es inválido', () => {
    const fixture = TestBed.createComponent(MovimientosFormComponent);
    const cmp = fixture.componentInstance;
    fixture.detectChanges();

    cmp.form.patchValue({ numeroCuenta: '', tipoMovimiento: '', valor: 0 });
    cmp.submit();

    expect(createMock).not.toHaveBeenCalled();
    expect(updateMock).not.toHaveBeenCalled();
  });
});
