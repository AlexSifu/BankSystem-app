// clientes.module.ts
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ClientesRoutingModule } from './clientes-routing.module';

// importa las clases de tus componentes
import { ClientesListComponent } from './pages/clientes-list/clientes-list.component';
import { ClientesFormComponent } from './pages/clientes-form/clientes-form.component';

@NgModule({
  declarations: [
  ],
  imports: [
    CommonModule,
    ClientesRoutingModule,
    ClientesListComponent,
    ClientesFormComponent
  ]
})
export class ClientesModule {}
