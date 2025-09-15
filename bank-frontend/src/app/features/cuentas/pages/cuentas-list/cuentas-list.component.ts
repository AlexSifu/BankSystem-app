import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CuentasService } from '../../services/cuentas.service';
import { Cuenta } from '../../models/cuenta.model';

@Component({
  selector: 'app-cuentas-list',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './cuentas-list.component.html',
  styleUrls: ['./cuentas-list.component.css']
})
export class CuentasListComponent implements OnInit {
  private svc = inject(CuentasService);
  filtro = ''; loading = false; errorMsg = ''; data: Cuenta[] = [];

  ngOnInit() { this.fetch(); }

  fetch() {
    this.loading = true; this.errorMsg = '';
    this.svc.getAll().subscribe({
      next: r => this.data = r ?? [],
      error: e => (this.errorMsg = 'No se pudieron cargar las cuentas', console.error(e)),
      complete: () => this.loading = false
    });
  }

  getId(c: Cuenta) { return (c.cuentaId)!; }

  remove(c: Cuenta) {
    if (!confirm(`¿Eliminar la cuenta ${c.numeroCuenta}?`)) return;
    this.svc.delete(this.getId(c)).subscribe({ next: () => this.fetch() });
  }

  get filtered(): any[] {
    const q = this.filtro.trim().toLowerCase();
    if (!q) return this.data;
    return this.data.filter(x =>
      (x.numeroCuenta ?? '').toLowerCase().includes(q) ||
      (x.tipoCuenta ?? '').toLowerCase().includes(q) ||
      String(x.clienteId ?? '').includes(q)
    );
  }
}
