// src/app/shared/utils/form-error.utils.ts
import { HttpErrorResponse } from '@angular/common/http';
import { AbstractControl, FormGroup } from '@angular/forms';

// ...
export function parseServerError(e: unknown): string {
  if (e instanceof HttpErrorResponse) {
    if (e.status === 0) return 'No se pudo conectar con el servidor.';
    const err: any = e.error;

    // ← NUEVO: claves comunes en español/variantes
    if (typeof err === 'string') return err;
    if (err?.mensaje) return String(err.mensaje);      // ESP
    if (err?.mensagem) return String(err.mensagem);    // PT-BR
    if (err?.message) return String(err.message);      // EN
    if (err?.Message) return String(err.Message);      // EN (pascal)
    if (err?.detail)  return String(err.detail);
    if (err?.title)   return String(err.title);
    if (err?.error)   return String(err.error);
    if (err?.error_description) return String(err.error_description);
    if (err?.msg)     return String(err.msg);
    if (err?.reason)  return String(err.reason);

    if (e.status >= 500) return 'Ocurrió un error en el servidor.';
    return `Error ${e.status}: ${e.statusText || 'Solicitud inválida'}`;
  }
  return 'Error desconocido.';
}

/**
 * Aplica validaciones del servidor (ModelState) al formulario.
 * - Usa form.get() en vez de form.controls[clave] para evitar problemas de typing.
 * - map opcional: { 'NombreBack': 'nombreLocal', ... }
 */
export function applyServerValidation(
  form: FormGroup,
  e: unknown,
  map?: Record<string, string>
): void {
  if (!(e instanceof HttpErrorResponse)) return;
  const modelState: Record<string, string[] | string> | undefined = e.error?.errors;
  if (!modelState) return;

  const localKeys = Object.keys((form as any).controls ?? {}) as string[];

  for (const [serverKey, messages] of Object.entries(modelState)) {
    const msg = Array.isArray(messages) ? messages.join(' ') : String(messages);

    // 1) map explícito
    let localKey = map?.[serverKey];
    // 2) fallback: búsqueda case-insensitive
    if (!localKey) {
      localKey = localKeys.find(k => k.toLowerCase() === serverKey.toLowerCase());
    }
    if (!localKey) continue;

    const ctrl = form.get(localKey); // ✅ seguro en typed/untyped forms
    if (!ctrl) continue;

    const current = ctrl.errors || {};
    ctrl.setErrors({ ...current, server: msg });
    ctrl.markAsTouched();
  }
}

/** Limpia sólo los errores 'server' colocados previamente */
export function clearServerErrors(form: FormGroup): void {
  const localKeys = Object.keys((form as any).controls ?? {}) as string[];
  for (const k of localKeys) {
    const ctrl = form.get(k);
    if (!ctrl || !ctrl.errors) continue;
    const { server, ...rest } = ctrl.errors;
    ctrl.setErrors(Object.keys(rest).length ? rest : null);
  }
}


export function setServerError(form: FormGroup, controlName: string, message: string) {
  const ctrl = form.get(controlName);
  if (!ctrl) return;
  const current = ctrl.errors ?? {};
  ctrl.setErrors({ ...current, server: message });
  ctrl.markAsTouched();
}