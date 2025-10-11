import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { MovimientosService } from '../../services/movimientos.service';
import { Movimiento } from '../../models/movimiento.model';

@Component({
  selector: 'app-movimientos-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './movimientos-list.component.html',
})
export class MovimientosListComponent implements OnInit {
  private svc = inject(MovimientosService);

  loading = false;
  errorMsg = '';
  filtro = '';
  data: Movimiento[] = [];

  ngOnInit(): void {
    this.fetch();
  }

  fetch(): void {
    this.loading = true;
    this.errorMsg = '';
    this.svc.getAll().subscribe({
      next: res => { this.data = res ?? []; },
      error: err => { console.error(err); this.errorMsg = 'No se pudieron cargar los movimientos'; },
      complete: () => { this.loading = false; }
    });
  }

  remove(item: Movimiento): void {
    if (!confirm(`¿Eliminar el movimiento #${item.movimientoId}?`)) return;
    this.svc.delete(item.movimientoId).subscribe({
      next: () => this.fetch(),
      error: e => { console.error(e); alert('No se pudo eliminar'); }
    });
  }

  get filtered(): Movimiento[] {
    const q = this.filtro.trim().toLowerCase();
    if (!q) return this.data;
    return this.data.filter(m =>
      (m.tipoMovimiento ?? '').toLowerCase().includes(q) ||
      (m.numeroCuenta ?? '').toLowerCase().includes(q) ||
      (m.clienteNombre ?? '').toLowerCase().includes(q)
    );
  }
}
