import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { ClientesService } from './clientes.service';
import { environment } from '../../../../environments/environment.development';

describe('ClientesService', () => {
  let svc: ClientesService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({ imports: [HttpClientTestingModule] });
    svc = TestBed.inject(ClientesService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('GET /Clientes devuelve la lista', () => {
    const mock = [{ clienteId: 1, nombre: 'Deyber' }];
    svc.getAll().subscribe(res => expect(res).toEqual(mock as any));
    const req = http.expectOne(`${environment.apiBaseUrl}/Clientes`);
    expect(req.request.method).toBe('GET');
    req.flush(mock);
  });

  it('DELETE /Clientes/{id}', () => {
    svc.delete(3).subscribe(res => expect(res).toBeUndefined());
    const req = http.expectOne(`${environment.apiBaseUrl}/Clientes/3`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });
});
