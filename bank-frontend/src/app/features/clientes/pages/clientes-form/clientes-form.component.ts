import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ClientesService } from '../../services/clientes.service';
import { Cliente } from '../../models/cliente.model';
import { HttpErrorResponse } from '@angular/common/http';
import { finalize } from 'rxjs/operators';
import { parseServerError, applyServerValidation, clearServerErrors } from '../../../../../../src/app/shared/utils/form-error.utils';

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
        error: (e) => { console.error(e); alert('No se pudo cargar el cliente'); }
      });
    }
  }

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }

    clearServerErrors(this.form);
    this.saving = true;
    this.errorMsg = '';

    const body = this.form.value as Omit<Cliente, 'id'>;
    const req = this.id ? this.clientesSvc.update(this.id, body)
      : this.clientesSvc.create(body);

    req.pipe(finalize(() => this.saving = false))
      .subscribe({
        next: () => this.router.navigate(['/clientes']),
        error: (e) => {
          this.errorMsg = parseServerError(e);
          applyServerValidation(this.form, e, {
            // si el backend usa nombres distintos:
            // 'Nombre': 'nombre',
            // 'Edad': 'edad'
          });
        }
      });
  }
}
