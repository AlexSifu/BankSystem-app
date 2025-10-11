import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { finalize } from 'rxjs';
import { MovimientosService } from '../../services/movimientos.service';
import { MovimientoCreateByNumero } from '../../models/movimiento.model';
import { CuentasService } from '../../../cuentas/services/cuentas.service';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-movimientos-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './movimientos-form.component.html',
})
export class MovimientosFormComponent implements OnInit {
    private route = inject(ActivatedRoute);
  
  private fb = inject(FormBuilder);
  private router = inject(Router);
  private movsSvc = inject(MovimientosService);
  private cuentasSvc = inject(CuentasService);
 id: number | null = null;
  saving = false;
  errorMsg = '';

  loadingCuenta = false;
  cuentaError = '';
  cuentaInfo: { numeroCuenta: string; tipoCuenta: string; saldoInicial: number; estado: boolean; clienteNombre?: string; } | null = null;

  form = this.fb.group({
    numeroCuenta: ['', [Validators.required, Validators.maxLength(20)]],
    tipoMovimiento: ['', [Validators.required]],
    valor: [0, [Validators.required, Validators.min(0.01)]],
  });

   ngOnInit(): void {
    // ⬇️ inicializa el id desde la ruta (igual que en clientes/cuentas)
    const idParam = this.route.snapshot.paramMap.get('id');
    this.id = idParam ? +idParam : null;

    // si estás en modo edición, carga el movimiento
    if (this.id) {
      // ejemplo:
      // this.svc.getById(this.id).subscribe(m => this.form.patchValue(m));
    }
  }

  /** Botón "Buscar cuenta" */
  buscarCuenta(): void {
    this.cuentaError = '';
    this.cuentaInfo = null;
    const n = this.form.get('numeroCuenta')!.value?.toString().trim();
    if (!n) { this.cuentaError = 'Ingrese un número de cuenta válido'; return; }

    this.loadingCuenta = true;
    this.cuentasSvc.getByNumeroCuenta(n).pipe(
      finalize(() => this.loadingCuenta = false)
    ).subscribe({
      next: (c) => {
        // El backend de cuentas retorna { clienteNombre?, ... }
        this.cuentaInfo = c ? {
          numeroCuenta: c.numeroCuenta,
          tipoCuenta: c.tipoCuenta,
          saldoInicial: c.saldoInicial,
          estado: c.estado,
          clienteNombre: (c as any).clienteNombre ?? undefined
        } : null;
        if (!this.cuentaInfo) this.cuentaError = 'Cuenta no encontrada';
      },
      error: e => { console.error(e); this.cuentaError = 'No se pudo buscar la cuenta'; }
    });
  }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    if (!this.cuentaInfo) { this.errorMsg = 'Busque y valide una cuenta primero'; return; }

    this.saving = true;
    this.errorMsg = '';

    const dto: MovimientoCreateByNumero = {
      numeroCuenta: this.form.value.numeroCuenta!,
      tipoMovimiento: this.form.value.tipoMovimiento as 'Deposito' | 'Retiro',
      valor: this.form.value.valor ?? 0
    };

    this.movsSvc.createByNumero(dto).pipe(
      finalize(() => { this.saving = false; })
    ).subscribe({
      next: () => this.router.navigate(['/movimientos']),
      error: err => {
        console.error(err);
        this.errorMsg = 'No se pudo guardar el movimiento';
      }
    });
  }
}
