import { TestBed } from '@angular/core/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { CuentasListComponent } from './cuentas-list.component';

describe('CuentasListComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        CuentasListComponent,
        HttpClientTestingModule,
        RouterTestingModule
      ]
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(CuentasListComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
