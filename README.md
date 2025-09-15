# BankSystem (Backend .NET + Frontend Angular 17)

**Autor:** Alex Sifuentes Agurto  
**Stack:** .NET + SQL Server (Docker) · Angular 17 · Postman (colección API)

---

## 🧭 Visión general
Monorepo con dos proyectos: **API (BankSystem/)** y **SPA (bank-frontend/)**.  
Flujo recomendado:
1) Levantar el **backend** (Docker + SQL Server).  
2) Probar API con **Postman** (colección incluida).  
3) Levantar el **frontend** y verificar la integración.

```
BankSystem-app/
├─ BankSystem/        # Backend .NET + Docker + SQL Server + Swagger + Postman
└─ bank-frontend/     # Frontend Angular 17
```

---

## ✅ Requisitos
- **Docker Desktop** (con Docker Compose)
- **Node.js** LTS (v18 o v20) y **Angular CLI 17** (`npm i -g @angular/cli@17`)
- **Postman** (opcional, para pruebas manuales de API)

> Mantén versiones LTS y CLI alineadas para evitar inconsistencias de toolchain.

---

## 🚀 Arranque rápido
### 1) Backend
Sigue el paso a paso de **`BankSystem/README.md`** (incluye levantar la BD en Docker, ejecutar `BaseDatos.sql` y exponer la API).  
Swagger (ejemplo): `http://localhost:8080/swagger/index.html`

### 2) Postman (opcional)
Importa la colección: `BankSystem/BankSystem.postman_collection.json`  
Configura la **base URL** (ej. `http://localhost:8080`).

### 3) Frontend
```bash
cd bank-frontend
npm install
npm start
```
- **Dev URL:** `http://localhost:4200`
- Configura el endpoint del API en `src/environments/environment.development.ts`:
```ts
export const environment = {
  production: false,
  apiBaseUrl: 'http://localhost:8080' // Debe coincidir con el puerto del backend
};
```

---

## 🧪 Testing (Frontend)
El proyecto soporta pruebas unitarias. Dependiendo de tu setup puedes usar **Karma/Jasmine** o **Jest**.

### Ejecutar suite completa
- **Karma/Jasmine (vía Angular CLI):**
  ```bash
  npm run test              # normalmente ejecuta: ng test
  npm run test -- --watch=false --code-coverage
  ```
- **Jest (ejecución directa):**
  ```bash
  npx jest -c jest.config.cjs --runInBand
  npx jest -c jest.config.cjs --coverage --runInBand
  ```

### Ejecutar un spec específico (ejemplo real del proyecto)
```bash
npx jest -c jest.config.cjs src/app/features/movimientos/pages/movimientos-form/movimientos-form.component.spec.ts -i
```
> `-i/--runInBand` evita procesos paralelos que a veces saturan memoria en Windows.

### Limpieza de cachés (ahorra espacio y evita inconsistencias)
```bash
npx ng cache clean
npx jest --clearCache
npx rimraf .angular coverage dist node_modules/.cache/jest node_modules/.cache/ts-jest
```
Incluye en **.gitignore**:
```
/dist
/.angular
/coverage
/node_modules
/node_modules/.cache
```

> Si usas Jest en Angular 17, asegúrate de que la versión de `jest-preset-angular` sea compatible con tu versión de Angular para evitar conflictos de peer deps.

---

## 🏗️ Build & despliegue (Frontend)
```bash
ng build -c production
# artefactos en /dist
```
- El build de producción **minifica** y **elimina sourcemaps** por defecto (ajustable en `angular.json`).  
- Revisa `apiBaseUrl` para entornos **DEV/UAT/PROD** antes de desplegar.

---

## 🧯 Troubleshooting rápido
- **Puertos inconsistentes (8080 vs 5000):** unifica el puerto en `docker-compose.yml`/`launchSettings.json` y en `environment.*.ts`/Postman.
- **CORS en navegador:** verifica orígenes permitidos en el backend y reinicia el contenedor.
- **Swagger no responde:** `docker logs -f banksystem-api` y `docker logs -f banksystem-db`.
- **Tests inestables:** limpia cachés (comandos arriba), evita paralelismo y actualiza dependencias.

---

## 🔐 Buenas prácticas (resumen)
- Usa **variables de entorno** y evita credenciales en texto plano.
- Mantén **consistencia de versiones** (Node, CLI, Jest/Karma).
- Automatiza en CI: `install → build → test → coverage → artifact`.
- Documenta **puertos** y **endpoints** visibles para cada entorno.

---

## 👤 Autor
**Alex Sifuentes Agurto**  
Proyecto con fines educativos/demostrativos.
