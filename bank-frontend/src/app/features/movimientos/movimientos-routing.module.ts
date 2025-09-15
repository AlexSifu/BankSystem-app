import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { MovimientosListComponent } from './pages/movimientos-list/movimientos-list.component';
import { MovimientosFormComponent } from './pages/movimientos-form/movimientos-form.component';

const routes: Routes = [
  { path: '', component: MovimientosListComponent, title: 'Movimientos' },
  { path: 'nuevo', component: MovimientosFormComponent, title: 'Nuevo Movimiento' },
  { path: ':id/editar', component: MovimientosFormComponent, title: 'Editar Movimiento' },
];

@NgModule({ imports: [RouterModule.forChild(routes)], exports: [RouterModule] })
export class MovimientosRoutingModule {}
