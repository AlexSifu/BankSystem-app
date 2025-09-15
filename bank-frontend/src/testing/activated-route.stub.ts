import { BehaviorSubject } from 'rxjs';
import { Params } from '@angular/router';

export function createActivatedRouteStub({
  params = {},
  queryParams = {}
}: { params?: Params; queryParams?: Params } = {}) {
  const params$ = new BehaviorSubject<Params>(params);
  const queryParams$ = new BehaviorSubject<Params>(queryParams);

  return {
    snapshot: {
      paramMap: {
        get: (k: string) => (params as any)[k] ?? null
      },
      queryParamMap: {
        get: (k: string) => (queryParams as any)[k] ?? null
      }
    },
    params: params$.asObservable(),
    queryParams: queryParams$.asObservable(),
    // utilidad para cambiar valores en runtime del test
    _setParams: (p: Params) => params$.next(p),
    _setQueryParams: (p: Params) => queryParams$.next(p),
  } as any;
}
