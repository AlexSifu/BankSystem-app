import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { ReportesRoutingModule } from './reportes-routing.module';

import { ReportesHomeComponent } from './pages/reportes-home/reportes-home.component';

@NgModule({
  declarations: [ReportesHomeComponent],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    ReportesRoutingModule
  ]
})
export class ReportesModule {}
