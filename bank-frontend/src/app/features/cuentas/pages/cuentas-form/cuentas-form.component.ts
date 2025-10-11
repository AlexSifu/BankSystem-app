import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { finalize } from 'rxjs/operators';
import { CuentasService } from '../../services/cuentas.service';
import { ClientesService } from '../../../clientes/services/clientes.service';
import { Cuenta, CreateCuentaDto, UpdateCuentaDto, TipoCuenta } from '../../models/cuenta.model';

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
  errorMsg = '';

  // para el <select> de clientes
  clientes: Array<{ clienteId: number; nombre: string; identificacion?: string }> = [];

  form = this.fb.group({
    clienteId: [null as number | null, [Validators.required]],
    numeroCuenta: ['', [Validators.required, Validators.maxLength(20)]],
    tipoCuenta: ['Ahorros' as TipoCuenta, [Validators.required]],
    saldoInicial: [0, [Validators.required, Validators.min(0)]],
    estado: [true, [Validators.required]]
  });

  ngOnInit(): void {
    // llenar combo de clientes (nombre + identificación)
    this.clientesSvc.getAll().subscribe({
      next: list => {
        this.clientes = (list ?? []).map(x => ({
          clienteId: x.clienteId,
          nombre: x.nombre,
          identificacion: x.identificacion
        }));
      },
      error: e => console.error(e)
    });

    const idParam = this.route.snapshot.paramMap.get('id');
    this.id = idParam ? +idParam : null;

    if (this.id) {
      this.svc.getById(this.id).subscribe({
        next: (c) => {
          // setea el form con lo que regresa el backend
          this.form.patchValue({
            clienteId: c.clienteId,
            numeroCuenta: c.numeroCuenta,
            tipoCuenta: c.tipoCuenta,
            saldoInicial: c.saldoInicial,
            estado: c.estado
          });
        },
        error: (e) => {
          console.error(e);
          this.errorMsg = 'No se pudo cargar la cuenta';
        }
      });
    }
  }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }

    this.saving = true;
    this.errorMsg = '';

    // prepara el DTO correcto según si creas o editas
    if (this.id) {
      const dto: UpdateCuentaDto = {
        numeroCuenta: this.form.value.numeroCuenta!,
        tipoCuenta: this.form.value.tipoCuenta!,
        saldoInicial: this.form.value.saldoInicial!,
        estado: this.form.value.estado!
      };
      this.svc.update(this.id, dto)
        .pipe(finalize(() => { this.saving = false; }))
        .subscribe({
          next: () => this.router.navigate(['/cuentas']),
          error: (e) => { console.error(e); this.errorMsg = 'No se pudo guardar la cuenta'; }
        });
    } else {
      const dto: CreateCuentaDto = {
        clienteId: this.form.value.clienteId!,
        numeroCuenta: this.form.value.numeroCuenta!,
        tipoCuenta: this.form.value.tipoCuenta!,
        saldoInicial: this.form.value.saldoInicial!,
        estado: this.form.value.estado!
      };
      this.svc.create(dto)
        .pipe(finalize(() => { this.saving = false; }))
        .subscribe({
          next: () => this.router.navigate(['/cuentas']),
          error: (e) => { console.error(e); this.errorMsg = 'No se pudo crear la cuenta'; }
        });
    }
  }
}
