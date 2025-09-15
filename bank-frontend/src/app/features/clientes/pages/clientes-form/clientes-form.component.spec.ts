import { TestBed } from '@angular/core/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { ActivatedRoute } from '@angular/router';
import { ClientesFormComponent } from './clientes-form.component';
import { createActivatedRouteStub } from '../../../../../testing/activated-route.stub';

describe('ClientesFormComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        ClientesFormComponent,
        HttpClientTestingModule,
        RouterTestingModule
      ],
      providers: [
        { provide: ActivatedRoute, useValue: createActivatedRouteStub({ params: { id: null }}) }
      ]
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(ClientesFormComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
