import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MovimientosRoutingModule } from './movimientos-routing.module';
import { MovimientosListComponent } from './pages/movimientos-list/movimientos-list.component';
import { MovimientosFormComponent } from './pages/movimientos-form/movimientos-form.component';

@NgModule({
  imports: [
    CommonModule,
    MovimientosRoutingModule,
    MovimientosListComponent,
    MovimientosFormComponent
  ]
})
export class MovimientosModule {}
