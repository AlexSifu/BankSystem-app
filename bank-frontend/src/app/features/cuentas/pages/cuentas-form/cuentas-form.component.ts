// src/app/features/cuentas/pages/cuentas-form/cuentas-form.component.ts
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { finalize } from 'rxjs/operators';

import { CuentasService } from '../../services/cuentas.service';
import { ClientesService } from '../../../clientes/services/clientes.service';

import { parseServerError, applyServerValidation, clearServerErrors } from '../../../../shared/utils/form-error.utils';

type ClienteOption = { clienteId: number; nombre: string; identificacion: string; };

@Component({
  selector: 'app-cuentas-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './cuentas-form.component.html',
  styleUrls: ['./cuentas-form.component.css']
})
export class CuentasFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private svc = inject(CuentasService);
  private clientesSvc = inject(ClientesService);

  id: number | null = null;
  saving = false;

  // estado UI
  clientes: ClienteOption[] = [];
  loadingClientes = false;
  errorMsg = ''; // ← banda de error de servidor

  form = this.fb.nonNullable.group({
    clienteId:    [0,   [Validators.required, Validators.min(1)]],
    numeroCuenta: ['',  [Validators.required]],
    tipoCuenta:   ['',  [Validators.required]],
    saldoInicial: 0,
    estado:       true
  });

  ngOnInit(): void {
    // 1) Cargar clientes para el select
    this.loadingClientes = true;
    this.clientesSvc.getAll().pipe(
      finalize(() => this.loadingClientes = false)
    ).subscribe({
      next: (res: any[]) => {
        this.clientes = (res ?? []).map(c => ({
          clienteId: c.clienteId ?? c.id,
          nombre: c.nombre ?? c.name ?? '-',
          identificacion: c.identificacion ?? '-'
        }));
      },
      error: (e) => {
        // No bloquea el formulario, pero mostramos aviso
        console.error(e);
        this.errorMsg = parseServerError(e);
      }
    });

    // 2) Si es edición, cargar cuenta y setear form
    const idParam = this.route.snapshot.paramMap.get('id');
    this.id = idParam ? +idParam : null;

    if (this.id) {
      this.svc.getById(this.id).subscribe({
        next: (c: any) => this.form.patchValue({
          clienteId:    c.clienteId,
          numeroCuenta: c.numeroCuenta,
          tipoCuenta:   c.tipoCuenta,
          saldoInicial: c.saldoInicial,
          estado:       c.estado ?? true
        }),
        error: (e) => {
          console.error(e);
          this.errorMsg = parseServerError(e) || 'No se pudo cargar la cuenta';
        }
      });
    }
  }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }

    // limpiar errores previos colocados por el backend
    clearServerErrors(this.form);
    this.saving = true;
    this.errorMsg = '';

    const raw = this.form.getRawValue();
    const dto = {
      clienteId:    raw.clienteId,
      numeroCuenta: raw.numeroCuenta.trim(),
      tipoCuenta:   raw.tipoCuenta,
      saldoInicial: raw.saldoInicial,
      estado:       raw.estado
    };

    const req = this.id ? this.svc.update(this.id, dto) : this.svc.create(dto);

    req.pipe(
      finalize(() => this.saving = false) // ✅ siempre se ejecuta (éxito o error)
    ).subscribe({
      next: () => this.router.navigate(['/cuentas']),
      error: (e) => {
        console.error(e);
        this.errorMsg = parseServerError(e);

        // Mapea ModelState/errores por campo → a controles locales
        applyServerValidation(this.form, e, {
          ClienteId: 'clienteId',
          NumeroCuenta: 'numeroCuenta',
          TipoCuenta: 'tipoCuenta',
          SaldoInicial: 'saldoInicial',
          Estado: 'estado'
        });
      }
    });
  }
}
