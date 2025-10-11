import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { ReportesService, ReportPayload } from '../../services/reportes.service';
import { ClientesService } from '../../../clientes/services/clientes.service';

@Component({
  selector: 'app-reportes-home',
  templateUrl: './reportes-home.component.html'
})
export class ReportesHomeComponent implements OnInit {
  private fb = inject(FormBuilder);
  private reportesSvc = inject(ReportesService);
  private clientesSvc = inject(ClientesService);

  clientes: Array<{ clienteId: number; nombre: string; identificacion: string }> = [];
  clientesLoading = false;

  loading = false;
  errorMsg = '';
  resultado: ReportPayload | null = null;

  form = this.fb.group({
    clienteId: [0, [Validators.required, Validators.min(1)]],
    fechaInicio: ['', Validators.required],
    fechaFin: ['', Validators.required],
    pdf: [false, Validators.required]
  });

  ngOnInit(): void {
    this.cargarClientes();
  }

  trackByCliente = (_: number, c: any) => c.clienteId;

  private cargarClientes(): void {
    this.clientesLoading = true;
    this.clientesSvc.getAll().subscribe({
      next: (list) => {
        this.clientes = (list ?? []).map(c => ({
          clienteId: c.clienteId,
          nombre: c.nombre,
          identificacion: c.identificacion
        }));
      },
      error: (e) => console.error(e),
      complete: () => this.clientesLoading = false
    });
  }

  consultar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const { clienteId, fechaInicio, fechaFin, pdf } = this.form.value;

    this.loading = true;
    this.errorMsg = '';
    this.resultado = null;

    this.reportesSvc
      .get(Number(clienteId), String(fechaInicio), String(fechaFin), Boolean(pdf))
      .subscribe({
        next: (res: any) => {
          if (pdf) {
            // Descarga directa del PDF
            const base64 = res.reporteBase64 as string;
            if (!base64) { this.errorMsg = 'No se recibió el PDF'; return; }

            const byteChars = atob(base64);
            const byteNumbers = new Array(byteChars.length);
            for (let i = 0; i < byteChars.length; i++) byteNumbers[i] = byteChars.charCodeAt(i);
            const blob = new Blob([new Uint8Array(byteNumbers)], { type: 'application/pdf' });

            const url = URL.createObjectURL(blob);
            const a = document.createElement('a');
            a.href = url;
            a.download = `reporte-${clienteId}-${fechaInicio}-${fechaFin}.pdf`;
            a.click();
            URL.revokeObjectURL(url);
          } else {
            // Modo vista (json)
            this.resultado = res as ReportPayload;
          }
        },
        error: (e) => {
          console.error(e);
          this.errorMsg = 'No se pudo generar el reporte';
        },
        complete: () => this.loading = false
      });
  }
}
