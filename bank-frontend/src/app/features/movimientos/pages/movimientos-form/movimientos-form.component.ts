// src/app/features/movimientos/pages/movimientos-form/movimientos-form.component.ts
import { Component, OnInit, inject, DestroyRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';

import { MovimientosService } from '../../services/movimientos.service';
import { CuentasService } from '../../../cuentas/services/cuentas.service';
import { Cuenta } from '../../../cuentas/models/cuenta.model';

import { of } from 'rxjs';
import { debounceTime, distinctUntilChanged, switchMap, catchError, finalize } from 'rxjs/operators';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

// utils reutilizables
import {
  parseServerError,
  applyServerValidation,
  clearServerErrors,
  setServerError
} from '../../../../shared/utils/form-error.utils';

@Component({
  selector: 'app-movimientos-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './movimientos-form.component.html',
  styleUrls: ['./movimientos-form.component.css']
})
export class MovimientosFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private svc = inject(MovimientosService);
  private cuentasSvc = inject(CuentasService);
  private destroyRef = inject(DestroyRef);

  id: number | null = null;
  saving = false;

  // Estado UI
  cuentaInfo: Cuenta | null = null;
  cuentaError = '';
  loadingCuenta = false;
  errorMsg = ''; //  banda de error de servidor

  form = this.fb.nonNullable.group({
    numeroCuenta: ['', [Validators.required]],
    tipoMovimiento: ['', [Validators.required]],
    valor: [0, [Validators.required, Validators.min(0)]],
    // informativos
    fecha: [''],
    saldo: [0]
  });

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    this.id = idParam ? +idParam : null;

    if (this.id) {
      this.svc.getById(this.id).subscribe({
        next: (m: any) => {
          // Si tu API ya devuelve numeroCuenta:
          if (m.numeroCuenta) {
            this.form.patchValue({
              numeroCuenta: m.numeroCuenta,
              tipoMovimiento: m.tipoMovimiento,
              valor: m.valor,
              fecha: m.fecha ?? '',
              saldo: m.saldo ?? 0
            }, { emitEvent: false });
          } else if (m.cuentaId) {
            // Si solo trae cuentaId, resuelve numeroCuenta
            this.cuentasSvc.getById(m.cuentaId).subscribe({
              next: (c) => {
                this.cuentaInfo = c;
                this.form.patchValue({
                  numeroCuenta: c.numeroCuenta,
                  tipoMovimiento: m.tipoMovimiento,
                  valor: m.valor,
                  fecha: m.fecha ?? '',
                  saldo: m.saldo ?? 0
                }, { emitEvent: false });
              },
              error: (e) => {
                console.error(e);
                this.errorMsg = parseServerError(e) || 'No se pudo cargar la cuenta asociada';
              }
            });
          }
        },
        error: (e) => {
          console.error(e);
          this.errorMsg = parseServerError(e) || 'No se pudo cargar el movimiento';
        }
      });
    }

    // Lookup por número de cuenta (para mostrar titular/validar)
    this.form.controls.numeroCuenta.valueChanges.pipe(
      debounceTime(300),
      distinctUntilChanged(),
      switchMap(num => {
        const n = (num ?? '').toString().trim();
        if (!n) { this.cuentaInfo = null; this.cuentaError = ''; return of<Cuenta | null>(null); }
        this.loadingCuenta = true; this.cuentaError = ''; this.cuentaInfo = null;
        return this.cuentasSvc.getByNumeroCuenta(n).pipe(
          catchError(() => {
            this.cuentaError = 'Cuenta no encontrada';
            this.loadingCuenta = false;
            return of<Cuenta | null>(null);
          })
        );
      }),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(c => { this.loadingCuenta = false; this.cuentaInfo = c; });
  }

  buscarCuenta(): void {
    const num = this.form.getRawValue().numeroCuenta?.toString().trim();
    if (!num) { this.cuentaError = 'Ingrese un N° de cuenta'; return; }
    this.loadingCuenta = true; this.cuentaError = ''; this.cuentaInfo = null;

    this.cuentasSvc.getByNumeroCuenta(num).pipe(
      catchError(err => {
        console.error(err);
        this.cuentaError = 'Cuenta no encontrada';
        return of<Cuenta | null>(null);
      }),
      finalize(() => this.loadingCuenta = false)
    ).subscribe(c => { this.cuentaInfo = c; });
  }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    if (!this.cuentaInfo) { this.cuentaError = 'Verifique el N° de cuenta'; return; }

    clearServerErrors(this.form);
    this.saving = true;
    this.errorMsg = '';

    const raw = this.form.getRawValue();
    const dto = { numeroCuenta: raw.numeroCuenta.trim(), tipoMovimiento: raw.tipoMovimiento, valor: raw.valor };

    const req = this.id ? this.svc.update(this.id, dto) : this.svc.create(dto);
    req.pipe(finalize(() => this.saving = false))
      .subscribe({
        next: () => this.router.navigate(['/movimientos']),
        error: (e: unknown) => {
          console.error(e);
          this.errorMsg = parseServerError(e);

          applyServerValidation(this.form, e, {
            NumeroCuenta: 'numeroCuenta',
            numeroCuenta: 'numeroCuenta', // por si viene en minúsculas
            TipoMovimiento: 'tipoMovimiento',
            Valor: 'valor'
          });

          // Caso especial: 400 con { mensaje } y SIN ModelState
          const http = e as HttpErrorResponse;
          const hasModelState = !!http?.error?.errors;
          if (http?.status === 400 && !hasModelState) {
            setServerError(this.form, 'numeroCuenta', this.errorMsg);
          }
        }
      });
  }

}
