import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ReportesHomeComponent } from './pages/reportes-home/reportes-home.component';

const routes: Routes = [
  // ⚠️ IMPORTANTE: ruta vacía para que coincida con /reportes del app.routes.ts
  { path: '', component: ReportesHomeComponent }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ReportesRoutingModule {}
