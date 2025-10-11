import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ClientesService } from '../../services/clientes.service';
import { Cliente } from '../../models/cliente.model';
import { finalize, map } from 'rxjs/operators';

@Component({
  selector: 'app-clientes-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './clientes-form.component.html',
  styleUrls: ['./clientes-form.component.css']
})
export class ClientesFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private clientesSvc = inject(ClientesService);

  id: number | null = null;
  saving = false;
  errorMsg = '';

  form = this.fb.group({
    nombre: ['', [Validators.required, Validators.maxLength(120)]],
    genero: [''],
    edad: [null as number | null, [Validators.min(0)]],
    identificacion: [''],
    direccion: [''],
    telefono: [''],
    contrasena: [''],
    estado: [true, [Validators.required]]
  });

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    this.id = idParam ? +idParam : null;

    if (this.id) {
      this.clientesSvc.getById(this.id).subscribe({
        next: (c) => this.form.patchValue(c),
        error: (err) => {
          console.error(err);
          alert('No se pudo cargar el cliente');
        }
      });
    }
  }

 submit(): void {
  if (this.form.invalid) {
    this.form.markAllAsTouched();
    return;
  }

  this.saving = true;
  this.errorMsg = '';

  const body = this.form.value as Omit<Cliente, 'clienteId'>;

  // Normalizamos a Observable<void> para evitar la unión de tipos
  let req$: import('rxjs').Observable<void>;
  if (this.id) {
    req$ = this.clientesSvc.update(this.id, body);          // ya es Observable<void>
  } else {
    req$ = this.clientesSvc.create(body).pipe(map(() => {})); // lo convertimos a void
  }

  req$
    .pipe(finalize(() => { this.saving = false; }))
    .subscribe({
      next: () => this.router.navigate(['/clientes']),
      error: (err) => {
        console.error(err);
        this.errorMsg = 'No se pudo guardar el cliente';
      }
    });
}

}
