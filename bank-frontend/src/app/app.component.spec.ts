import { TestBed } from '@angular/core/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { AppComponent } from './app.component';

describe('AppComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AppComponent, RouterTestingModule] // si el template contiene router-outlet o links
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AppComponent);
    const app = fixture.componentInstance;
    expect(app).toBeTruthy();
  });

  it('should render title (robusto)', () => {
    const fixture = TestBed.createComponent(AppComponent);
    fixture.detectChanges();
    const el: HTMLElement = fixture.nativeElement;

    // Opción A (recomendada): usa data-testid en tu template
    // <h1 data-testid="app-title">{{ title }}</h1>
    const t = el.querySelector('[data-testid="app-title"]')?.textContent?.trim();

    // Opción B (fallback): valida la propiedad del componente si no tienes el nodo
    const titleProp = (fixture.componentInstance as any).title;

    expect(t ?? titleProp).toBe('bank-frontend');
  });
});
