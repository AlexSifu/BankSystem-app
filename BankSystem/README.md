# 🚀 BankSystem API - Guía de despliegue con Docker (Windows)

Este documento explica paso a paso cómo levantar la aplicación **BankSystem API** con **Docker** en Windows, incluyendo la base de datos SQL Server y la carga del script `BaseDatos.sql`.

---

## 📦 Requisitos previos

1. **Docker Desktop** instalado y corriendo en Windows.
2. **PowerShell o CMD** en modo administrador.
3. Proyecto clonado en:  
   `C:\Users\USUARIO\source\repos\BankSystem`
4. Archivo `BaseDatos.sql` en la raíz del proyecto (contiene el esquema de la BD).

---

## 🔄 Limpieza total de Docker (opcional, si deseas empezar limpio)

```powershell
docker compose down --volumes --remove-orphans

for /f "tokens=*" %i in ('docker ps -q') do docker stop %i
for /f "tokens=*" %i in ('docker ps -aq') do docker rm -f %i
for /f "tokens=*" %i in ('docker images -q') do docker rmi -f %i
for /f "tokens=*" %i in ('docker volume ls -q') do docker volume rm %i
docker system prune -a --volumes -f
```

---

## 🏗️ Construir imágenes

Ejecuta en la raíz del proyecto:

```powershell
docker compose build --no-cache
```

---

## 🚀 Levantar servicios

Primero levanta **solo la base de datos**:

```powershell
docker compose up -d db
```

Espera unos **20-30 segundos** a que SQL Server termine de inicializarse:

```powershell
Start-Sleep -Seconds 20
```

---

## 🗄️ Crear y poblar la base de datos

Copia el script `BaseDatos.sql` dentro del contenedor y ejecútalo.

```powershell
docker cp .\BaseDatos.sql banksystem-db:/tmp/BaseDatos.sql

docker exec -it banksystem-db /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P Strong!Passw0rd2025 -Q "IF DB_ID('BankSystem') IS NULL CREATE DATABASE BankSystem;"

docker exec -it banksystem-db /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P Strong!Passw0rd2025 -d BankSystem -i /tmp/BaseDatos.sql
```

---

## 🌐 Levantar la API

Una vez cargada la base de datos, levanta la API:

```powershell
docker compose up -d api
```

---

## ✅ Verificar que todo funciona

Verifica que los contenedores estén arriba:

```powershell
docker ps
```

Deberías ver algo como:

```
CONTAINER ID   IMAGE              PORTS                    NAMES
xxxxxx         banksystem-api     0.0.0.0:8080->80/tcp     banksystem-api
yyyyyy         mcr.microsoft...   0.0.0.0:1433->1433/tcp   banksystem-db
```

---

## 📖 Probar en Swagger

Abre en tu navegador:

👉 [http://localhost:8080/swagger/index.html](http://localhost:8080/swagger/index.html)

Ahí podrás probar todos los endpoints (`Clientes`, `Cuentas`, `Movimientos`, `Reportes`).

---

## 🔄 Comandos útiles

### Ver logs de la API
```powershell
docker logs -f banksystem-api
```

### Ver logs de la base de datos
```powershell
docker logs -f banksystem-db
```

### Acceder a SQL Server dentro del contenedor
```powershell
docker exec -it banksystem-db /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "Strong!Passw0rd2025"
```

### Detener todo
```powershell
docker compose down
```

---

## 🎯 Notas finales

- Si cambias el script `BaseDatos.sql`, repite el paso de copiarlo y ejecutarlo en el contenedor.
- Si tienes problemas con la conexión, asegúrate de que el puerto **1433** no esté ocupado en tu máquina.
- La API está configurada para correr en **http://localhost:8080** y conectarse a `banksystem-db` (contenedor SQL Server).
