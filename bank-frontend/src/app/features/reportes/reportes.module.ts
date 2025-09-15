import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReportesRoutingModule } from './reportes-routing.module';
import { ReportesHomeComponent } from './pages/reportes-home/reportes-home.component';

@NgModule({
  imports: [CommonModule, ReportesRoutingModule, ReportesHomeComponent]
})
export class ReportesModule {}
