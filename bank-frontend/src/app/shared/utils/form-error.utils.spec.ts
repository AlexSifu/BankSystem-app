import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { applyServerValidation, clearServerErrors, parseServerError } from './form-error.utils';

describe('form-error.utils', () => {
  let fb: FormBuilder;
  let form: FormGroup;

  beforeEach(() => {
    fb = new FormBuilder();
    form = fb.group({
      nombre: ['', Validators.required],
      edad: [0],
      numeroCuenta: ['']
    });
  });

  it('parseServerError debe leer {mensaje} (ES) en 400', () => {
    const err = new HttpErrorResponse({
      status: 400,
      error: { mensaje: 'La cuenta está desactivada y no permite movimientos.' }
    });
    expect(parseServerError(err)).toContain('desactivada');
  });

  it('applyServerValidation mapea ModelState a controles', () => {
    const err = new HttpErrorResponse({
      status: 400,
      error: { errors: { Nombre: ['Requerido'], Edad: ['Debe ser mayor a 0'] } }
    });
    applyServerValidation(form, err, { Nombre: 'nombre', Edad: 'edad' });
    expect(form.get('nombre')?.errors?.['server']).toBeTruthy();
    expect(form.get('edad')?.errors?.['server']).toBeTruthy();
  });

  it('clearServerErrors limpia solo errores server', () => {
    form.get('nombre')?.setErrors({ required: true, server: 'X' });
    clearServerErrors(form);
    const errs = form.get('nombre')?.errors;
    expect(errs?.['server']).toBeUndefined();
    expect(errs?.['required']).toBe(true);
  });
});
