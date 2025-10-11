import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CuentasRoutingModule } from './cuentas-routing.module';

// standalone components: se importan (no van en declarations)
import { CuentasListComponent } from './pages/cuentas-list/cuentas-list.component';
import { CuentasFormComponent } from './pages/cuentas-form/cuentas-form.component';

@NgModule({
  declarations: [],
  imports: [
    CommonModule,
    CuentasRoutingModule,
    CuentasListComponent,
    CuentasFormComponent
  ]
})
export class CuentasModule {}
