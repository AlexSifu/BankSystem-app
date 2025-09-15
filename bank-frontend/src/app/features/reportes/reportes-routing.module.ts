import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ReportesHomeComponent } from './pages/reportes-home/reportes-home.component';

const routes: Routes = [
  { path: '', component: ReportesHomeComponent, title: 'Reportes' }
];

@NgModule({ imports: [RouterModule.forChild(routes)], exports: [RouterModule] })
export class ReportesRoutingModule {}
