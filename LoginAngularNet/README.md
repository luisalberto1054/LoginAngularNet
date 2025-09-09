# Login simple Angular + .NET con Cookie y validación de sesión en backend

Este proyecto incluye:
- **Backend (ASP.NET Core 8 Minimal API)** con **Cookie Authentication**.
- **Frontend (Angular 17, standalone)** con formulario de login.
- Se guarda el **nombre de usuario en una cookie** (`username`) y se emite una **cookie de autenticación** (`auth_cookie`) que es validada en el backend.
- Endpoint `/api/me` valida la sesión y devuelve el `username` si el usuario está autenticado.

## Requisitos
- Visual Studio 2022 o VS Code con SDK **.NET 8**
- Node.js 18+ y Angular CLI (`npm i -g @angular/cli`)

## Cómo ejecutar

### 1) Backend (AuthApi)
1. Abrir la solución `LoginAngularNet.sln` en Visual Studio y ejecutar el proyecto **https**.
   - URL por defecto: `https://localhost:7262` (configurable en `Properties/launchSettings.json`).
2. (Opcional) Cambiar el origen permitido para CORS en `appsettings.json` (`AllowedOrigin`). Por defecto: `http://localhost:4200`.

### 2) Frontend (Angular)
1. Abrir una terminal dentro de `Frontend`.
2. Instalar dependencias: `npm install`.
3. Ejecutar: `npm start` (sirve en `http://localhost:4200`).
4. Asegúrate de que en `src/app/auth.service.ts` la variable `base` coincida con la URL de tu backend (por defecto `https://localhost:7262`).

> Importante (cookies en desarrollo): para que el navegador acepte cookies cross-site en entornos con puertos diferentes, las cookies se configuran con `SameSite=None; Secure`. Usa el backend con **https**.

## Flujo
1. En `Login` envías `username` y `password` a `/api/login`.
2. El backend valida (demo: cualquier usuario/contraseña no vacíos), crea un `ClaimsPrincipal` y **emite la cookie de autenticación** (`auth_cookie`).
3. También escribe una cookie **no HttpOnly** llamada `username` solo para mostrar el nombre en el cliente (no se usa para autorizar).
4. `GET /api/me` requiere autenticación y devuelve `{ authenticated: true, username }`.
5. `POST /api/logout` cierra la sesión y borra la cookie `username`.

## Seguridad (Notas)
- En producción, valida usuario/contraseña contra una base de datos y **no** crees cookies legibles por JS si no es necesario.
- Cambia `CookieSecurePolicy` según tu entorno (en desarrollo puro http cambia a `CookieSecurePolicy.None`).
- Ajusta `ExpireTimeSpan` y `IsPersistent` según tus políticas de sesión.

## Estructura
```
LoginAngularNet/
├── LoginAngularNet.sln
├── Backend/ (AuthApi .NET 8)
│   ├── AuthApi.csproj
│   ├── Program.cs
│   ├── appsettings.json
│   └── Properties/launchSettings.json
└── Frontend/ (Angular 17)
    ├── package.json
    ├── angular.json
    ├── tsconfig.json
    ├── tsconfig.app.json
    └── src/
        ├── index.html
        ├── styles.css
        ├── main.ts
        └── app/
            ├── app.component.ts
            ├── auth.service.ts
            ├── auth.interceptor.ts
            ├── home.component.ts
            └── login.component.ts
```

¡Listo! Con esto puedes abrir en Visual Studio, ejecutar el backend y luego levantar el frontend con Angular.
