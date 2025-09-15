export interface Cuenta {
  cuentaId?: number;
  clienteId: number;
  numeroCuenta: string;
  tipoCuenta: string;
  saldoInicial: number;
  estado?: boolean;
  clienteNombre?: string; 
}
