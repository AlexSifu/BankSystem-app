// src/app/features/reportes/pages/reportes-home/reportes-home.component.ts
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, AbstractControl, ValidationErrors } from '@angular/forms';
import { finalize } from 'rxjs/operators';

import { ReportesService, ReporteDato, ReportePdfResp } from '../../services/reportes.service';
import { ClientesService } from '../../../clientes/services/clientes.service';

import { parseServerError, applyServerValidation, clearServerErrors } from '../../../../shared/utils/form-error.utils';

type ClienteOption = { clienteId: number; nombre: string; identificacion: string; };

@Component({
  selector: 'app-reportes-home',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './reportes-home.component.html',
  styleUrls: ['./reportes-home.component.css']
})
export class ReportesHomeComponent implements OnInit {
  private fb = inject(FormBuilder);
  private svc = inject(ReportesService);
  private clientesSvc = inject(ClientesService);

  loading = false;
  errorMsg = '';
  resultado: ReporteDato | null = null;

  // Estado select clientes
  clientes: ClienteOption[] = [];
  clientesLoading = false;
  clientesError = '';

  private todayStr(): string {
    const d = new Date();
    return `${d.getFullYear()}-${String(d.getMonth()+1).padStart(2,'0')}-${String(d.getDate()).padStart(2,'0')}`;
  }

  // Validador de rango fechas (inicio <= fin)
  private static dateRangeValidator = (group: AbstractControl): ValidationErrors | null => {
    const inicio = group.get('fechaInicio')?.value as string | null;
    const fin    = group.get('fechaFin')?.value as string | null;
    if (!inicio || !fin) return null;
    const a = new Date(inicio);
    const b = new Date(fin);
    return a <= b ? null : { rangoFechas: 'La fecha de inicio no puede ser mayor a la fecha fin.' };
  };

  form = this.fb.nonNullable.group({
    clienteId:   [{ value: 0, disabled: true }, [Validators.required, Validators.min(1)]],
    fechaInicio: [this.todayStr(), Validators.required],
    fechaFin:    [this.todayStr(), Validators.required],
    pdf:         [false, Validators.required]
  }, { validators: ReportesHomeComponent.dateRangeValidator });

  ngOnInit(): void {
    this.cargarClientes();
  }

  private cargarClientes(): void {
    this.clientesLoading = true;
    this.form.controls.clienteId.disable({ emitEvent: false });

    this.clientesSvc.getAll().pipe(
      finalize(() => {
        this.clientesLoading = false;
        this.form.controls.clienteId.enable({ emitEvent: false });
      })
    ).subscribe({
      next: (res: any[]) => {
        this.clientes = (res ?? []).map(c => ({
          clienteId: c.clienteId ?? c.id,
          nombre: c.nombre ?? c.name ?? '-',
          identificacion: c.identificacion ?? '-'
        }));
      },
      error: (e) => {
        console.error(e);
        this.clientesError = parseServerError(e) || 'No se pudo cargar la lista de clientes.';
      }
    });
  }

  consultar(): void {
    // valida form y rango de fecha
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      // pinta error de rango a nivel form si aplica
      if (this.form.errors?.['rangoFechas']) {
        this.errorMsg = this.form.errors['rangoFechas'];
      }
      return;
    }

    clearServerErrors(this.form); // limpia errores previos del servidor
    this.loading = true; this.errorMsg = ''; this.resultado = null;

    const raw = this.form.getRawValue();
    const toApiDate = (s: string) => s.length <= 10 ? `${s}T00:00:00` : s;

    this.svc.getReporte({
      clienteId: raw.clienteId,
      fechaInicio: toApiDate(raw.fechaInicio),
      fechaFin: toApiDate(raw.fechaFin),
      pdf: raw.pdf
    })
    .pipe(finalize(() => this.loading = false))
    .subscribe({
      next: (res) => {
        if (this.isPdf(res)) {
          const blob = this.base64ToBlob(res.reporteBase64, 'application/pdf');
          this.downloadBlob(blob, `reporte_${raw.clienteId}_${raw.fechaInicio}_${raw.fechaFin}.pdf`);
        } else {
          this.resultado = res;
        }
      },
      error: (e: any) => {
        console.error(e);
        // Banda general
        const msg = parseServerError(e);
        this.errorMsg = msg || 'No se pudo obtener el reporte.';

        // ModelState → controles
        applyServerValidation(this.form, e, {
          ClienteId: 'clienteId',
          FechaInicio: 'fechaInicio',
          FechaFin: 'fechaFin',
          Pdf: 'pdf'
        });

        // Caso adicional: 400 con { mensaje: '...' } (sin errors{})
        if (e?.status === 400 && (e?.error?.mensaje || e?.error?.message)) {
          const backendMsg: string = e.error.mensaje || e.error.message;
          // Si menciona fechas, se los pegamos a ambos campos; si menciona cliente, al clienteId; si no, al form.
          const lower = backendMsg.toLowerCase();
          const setCtrlError = (key: 'fechaInicio'|'fechaFin'|'clienteId') => {
            const ctrl = this.form.get(key);
            if (!ctrl) return;
            ctrl.setErrors({ ...(ctrl.errors || {}), server: backendMsg });
            ctrl.markAsTouched();
          };
          if (lower.includes('fecha')) {
            setCtrlError('fechaInicio'); setCtrlError('fechaFin');
          } else if (lower.includes('cliente')) {
            setCtrlError('clienteId');
          } else {
            // error general a nivel formulario
            this.form.setErrors({ ...(this.form.errors || {}), server: backendMsg });
          }
        }
      }
    });
  }

  // trackBy para *ngFor del select
  trackByCliente = (_: number, c: ClienteOption) => c.clienteId;

  // --- helpers existentes ---
  private isPdf(x: ReportePdfResp | ReporteDato): x is ReportePdfResp {
    return (x as ReportePdfResp)?.reporteBase64 !== undefined;
  }
  private base64ToBlob(b64: string, type: string): Blob {
    const base64 = b64.includes(',') ? b64.split(',')[1] : b64;
    const bin = atob(base64);
    const bytes = new Uint8Array(bin.length);
    for (let i = 0; i < bin.length; i++) bytes[i] = bin.charCodeAt(i);
    return new Blob([bytes], { type });
  }
  private downloadBlob(blob: Blob, filename: string) {
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url; a.download = filename; a.target = '_blank';
    a.click();
    setTimeout(() => URL.revokeObjectURL(url), 1000);
  }
}
