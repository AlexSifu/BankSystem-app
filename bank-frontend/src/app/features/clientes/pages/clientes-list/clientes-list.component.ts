import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ClientesService } from '../../services/clientes.service';
import { Cliente } from '../../models/cliente.model';

@Component({
  selector: 'app-clientes-list',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './clientes-list.component.html',
  styleUrls: ['./clientes-list.component.css']
})
export class ClientesListComponent implements OnInit {
  private clientesSvc = inject(ClientesService);

  loading = false;
  errorMsg = '';
  filtro = '';
  data: Cliente[] = [];

  ngOnInit(): void {
    this.fetch();
  }

  fetch(): void {
    this.loading = true;
    this.errorMsg = '';
    this.clientesSvc.getAll().subscribe({
      next: (res) => { this.data = res ?? []; },
      error: (err) => { this.errorMsg = 'No se pudieron cargar los clientes'; console.error(err); },
      complete: () => this.loading = false
    });
  }

  remove(item: Cliente): void {
    if (!confirm(`¿Eliminar a ${item.nombre}?`)) return;
    this.clientesSvc.delete(item.clienteId).subscribe({
      next: () => this.fetch(),
      error: (e) => { alert('Error al eliminar'); console.error(e); }
    });
  }

  get filtered(): Cliente[] {
    const q = this.filtro.trim().toLowerCase();
    if (!q) return this.data;
    return this.data.filter(c =>
      (c.nombre ?? '').toLowerCase().includes(q) ||
      (c.identificacion ?? '').toLowerCase().includes(q) ||
      (c.telefono ?? '').toLowerCase().includes(q)
    );
  }
}
