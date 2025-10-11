export interface Cliente {
  clienteId: number;
  nombre: string;
  genero: string;
  edad: number;
  identificacion: string;
  direccion?: string | null;
  telefono?: string | null;
  contrasena: string;
  estado: boolean;
}
