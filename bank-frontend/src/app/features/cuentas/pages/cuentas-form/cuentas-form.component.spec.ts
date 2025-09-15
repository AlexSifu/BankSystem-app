import { TestBed } from '@angular/core/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { ActivatedRoute } from '@angular/router';
import { CuentasFormComponent } from './cuentas-form.component';
import { createActivatedRouteStub } from '../../../../../testing/activated-route.stub';

describe('CuentasFormComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        CuentasFormComponent,
        HttpClientTestingModule,
        RouterTestingModule
      ],
      providers: [
        // Si el form lee :id para editar, puedes simularlo así:
        { provide: ActivatedRoute, useValue: createActivatedRouteStub({ params: { id: null }}) }
      ]
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(CuentasFormComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
