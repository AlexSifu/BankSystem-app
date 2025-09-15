import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { MovimientosService } from '../../services/movimientos.service';
import { Movimiento } from '../../models/movimiento.model';

@Component({
  selector: 'app-movimientos-list',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './movimientos-list.component.html',
  styleUrls: ['./movimientos-list.component.css']
})
export class MovimientosListComponent implements OnInit {
  private svc = inject(MovimientosService);

  filtro = '';
  loading = false;
  errorMsg = '';
  data: Movimiento[] = [];

  ngOnInit(): void { this.fetch(); }

  fetch(): void {
    this.loading = true; this.errorMsg = '';
    this.svc.getAll().subscribe({
      next: r => this.data = r ?? [],
      error: e => { this.errorMsg = 'No se pudieron cargar los movimientos'; console.error(e); },
      complete: () => this.loading = false
    });
  }

  remove(row: Movimiento): void {
    if (!row.movimientoId) return;
    if (!confirm(`¿Eliminar el movimiento ${row.movimientoId}?`)) return;
    this.svc.delete(row.movimientoId).subscribe({
      next: () => this.fetch(),
      error: e => console.error(e)
    });
  }

  get filtered(): Movimiento[] {
    const q = this.filtro.trim().toLowerCase();
    if (!q) return this.data;
    return this.data.filter(x =>
      (x.tipoMovimiento ?? '').toLowerCase().includes(q) ||
      String(x.cuentaId ?? '').includes(q)
    );
  }
}
