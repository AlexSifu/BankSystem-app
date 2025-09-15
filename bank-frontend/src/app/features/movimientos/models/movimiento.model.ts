export interface Movimiento {
  movimientoId?: number;
  fecha?: string;
  tipoMovimiento: string;
  valor: number;
  saldo?: number;
  cuentaId: number;
  clienteNombre?: string;
  numeroCuenta?: string;
}
