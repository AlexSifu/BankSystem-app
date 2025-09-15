CREATE DATABASE BankSystem;
GO

USE BankSystem;
GO

-- =====================
-- 1. Tabla Personas
-- =====================
CREATE TABLE Personas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Genero NVARCHAR(10) NOT NULL,
    Edad INT CHECK (Edad >= 0),
    Identificacion NVARCHAR(50) UNIQUE NOT NULL,
    Direccion NVARCHAR(200),
    Telefono NVARCHAR(20)
);

-- =====================
-- 2. Tabla Clientes
-- =====================
CREATE TABLE Clientes (
    ClienteId INT IDENTITY(1,1) PRIMARY KEY,
    PersonaId INT NOT NULL,
    Contrasena NVARCHAR(200) NOT NULL,
    Estado BIT NOT NULL DEFAULT 1,

    CONSTRAINT FK_Cliente_Persona FOREIGN KEY (PersonaId)
        REFERENCES Personas(Id) ON DELETE CASCADE
);

-- =====================
-- 3. Tabla Cuentas
-- =====================
CREATE TABLE Cuentas (
    CuentaId INT IDENTITY(1,1) PRIMARY KEY,
    NumeroCuenta NVARCHAR(20) NOT NULL UNIQUE,
    TipoCuenta NVARCHAR(20) NOT NULL CHECK (TipoCuenta IN ('Ahorros','Corriente')),
    SaldoInicial DECIMAL(18,2) NOT NULL CHECK (SaldoInicial >= 0),
    Estado BIT NOT NULL DEFAULT 1,
    ClienteId INT NOT NULL,

    CONSTRAINT FK_Cuenta_Cliente FOREIGN KEY (ClienteId)
        REFERENCES Clientes(ClienteId) ON DELETE CASCADE
);

-- =====================
-- 4. Tabla Movimientos
-- =====================
CREATE TABLE Movimientos (
    MovimientoId INT IDENTITY(1,1) PRIMARY KEY,
    Fecha DATETIME NOT NULL DEFAULT GETDATE(),
    TipoMovimiento NVARCHAR(20) NOT NULL CHECK (TipoMovimiento IN ('Deposito','Retiro')),
    Valor DECIMAL(18,2) NOT NULL,
    Saldo DECIMAL(18,2) NOT NULL,
    CuentaId INT NOT NULL,

    CONSTRAINT FK_Movimiento_Cuenta FOREIGN KEY (CuentaId)
        REFERENCES Cuentas(CuentaId) ON DELETE CASCADE
);

-- =====================
-- Índices adicionales
-- =====================
CREATE INDEX IX_Cuentas_ClienteId ON Cuentas(ClienteId);
CREATE INDEX IX_Movimientos_CuentaId ON Movimientos(CuentaId);
