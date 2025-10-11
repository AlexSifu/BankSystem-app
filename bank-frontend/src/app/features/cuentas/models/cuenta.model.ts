export type TipoCuenta = 'Ahorros' | 'Corriente';

export interface Cuenta {
  cuentaId: number;
  numeroCuenta: string;
  tipoCuenta: TipoCuenta;
  saldoInicial: number;
  estado: boolean;
  clienteId: number;
  // agregado por el backend para mostrar en listados
  clienteNombre?: string;
}

export interface CreateCuentaDto {
  clienteId: number;
  numeroCuenta: string;
  tipoCuenta: TipoCuenta;
  saldoInicial: number;
  estado: boolean; // en tu API se crea true por defecto, pero el form lo envía
}

export interface UpdateCuentaDto {
  numeroCuenta: string;
  tipoCuenta: TipoCuenta;
  saldoInicial: number;
  estado: boolean;
}

export interface UpdateEstadoCuentaRequest {
  estado: boolean;
}
