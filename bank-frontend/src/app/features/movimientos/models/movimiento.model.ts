export interface Movimiento {
  movimientoId: number;
  fecha: string;                // ISO del backend
  tipoMovimiento: 'Deposito' | 'Retiro' | string;
  valor: number;
  saldo: number;
  cuentaId: number;
  numeroCuenta?: string;        // backend lo envía en DTO actualizado
  clienteNombre?: string;       // idem
}

export interface MovimientoCreateByNumero {
  numeroCuenta: string;
  tipoMovimiento: 'Deposito' | 'Retiro';
  valor: number;
}
