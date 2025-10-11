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

  loading = false;
  errorMsg = '';
  filtro = '';
  data: Cuenta[] = [];

  ngOnInit(): void {
    this.fetch();
  }

  fetch(): void {
    this.loading = true;
    this.errorMsg = '';
    this.svc.getAll().subscribe({
      next: res => { this.data = res ?? []; },
      error: err => { console.error(err); this.errorMsg = 'No se pudieron cargar las cuentas'; },
      complete: () => this.loading = false
    });
  }

  get filtered(): Cuenta[] {
    const q = this.filtro.trim().toLowerCase();
    if (!q) return this.data;
    return this.data.filter(c =>
      (c.numeroCuenta ?? '').toLowerCase().includes(q) ||
      (c.clienteNombre ?? '').toLowerCase().includes(q) ||
      (c.tipoCuenta ?? '').toLowerCase().includes(q)
    );
  }

  remove(item: Cuenta): void {
    if (!confirm(`¿Eliminar la cuenta ${item.numeroCuenta}?`)) return;
    this.svc.delete(item.cuentaId).subscribe({
      next: () => this.fetch(),
      error: e => { console.error(e); alert('No se pudo eliminar la cuenta'); }
    });
  }

  // botón "Activar/Inactivar" del listado
  toggleEstado(item: Cuenta): void {
    const nuevo = !item.estado;
    this.svc.updateEstado(item.cuentaId, { estado: nuevo }).subscribe({
      next: () => {
        item.estado = nuevo;
      },
      error: e => { console.error(e); alert('No se pudo cambiar el estado'); }
    });
  }
}
