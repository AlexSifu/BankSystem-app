import { TestBed } from '@angular/core/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { MovimientosListComponent } from './movimientos-list.component';

describe('MovimientosListComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        MovimientosListComponent,
        HttpClientTestingModule,
        RouterTestingModule
      ]
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(MovimientosListComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
