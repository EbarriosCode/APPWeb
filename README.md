# Guía de Configuración y Ejecución del Proyecto Frontend SPA (Blazor WebAssembly) - .NET 10

## Descripción

MusicVault es una aplicación SPA (Single Page Application) desarrollada con Blazor WebAssembly que consume un backend REST API desarrollado en ASP.NET Core .NET 10.

La aplicación permite gestionar álbumes musicales mediante una arquitectura desacoplada cliente-servidor, utilizando autenticación basada en JWT y persistencia de sesión mediante LocalStorage.

---

# Tecnologías Utilizadas

## Frontend

- .NET 10
- Blazor WebAssembly (WASM)
- Razor Components
- C#
- HTML5
- CSS3

## Backend Consumido

La aplicación consume un backend desarrollado en:

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- ASP.NET Identity

---

# Arquitectura de la Aplicación

La aplicación fue desarrollada siguiendo principios modernos de arquitectura y buenas prácticas de ingeniería de software.

## Características Técnicas

- Arquitectura SPA (Single Page Application)
- Componentización mediante Razor Components
- Inyección de Dependencias (Dependency Injection)
- Integración desacoplada con backend REST API
- Manejo de autenticación JWT
- Persistencia de sesión mediante LocalStorage
- Separación de responsabilidades
- Manejo centralizado de servicios HTTP
- Navegación cliente-side
- Manejo de estado autenticado

---

# Requisitos Previos

Antes de ejecutar el proyecto, asegúrese de tener instalado:

## 1. Visual Studio 2026

Con los workloads:

- ASP.NET and web development
- .NET WebAssembly build tools

---

## 2. SDK de .NET 10

Verificar instalación:

```bash
dotnet --version
```

---

# Configuración Inicial

## 1. Clonar el repositorio

```bash
git clone https://github.com/EbarriosCode/APPWeb
```

---

## 2. Abrir la solución

Abrir el archivo `.sln` utilizando Visual Studio.

---

## 3. Restaurar dependencias NuGet

```bash
dotnet restore
```

---

# Configuración del Backend API

Esta aplicación frontend depende del backend Web API para funcionar correctamente.

Antes de ejecutar el frontend:

1. Levantar primero el proyecto Web API.
2. Verificar la URL donde se encuentra corriendo el backend.

Ejemplo:

```text
https://localhost:7025
```

---

# Configuración de la URL del Backend

La URL base del backend se configura en:

```text
Program.cs
```

Buscar la configuración de `HttpClient`.

Ejemplo:

```csharp
builder.Services.AddScoped(sp =>
    new HttpClient
    {
        BaseAddress = new Uri("https://localhost:7025")
    });
```

## Importante

La URL debe coincidir exactamente con la URL donde está ejecutándose el Web API.

Si el puerto cambia, actualizar la URL correspondiente.

---

# Ejecución del Proyecto

## Desde Visual Studio

1. Establecer el proyecto Blazor WASM como Startup Project.
2. Presionar:

```text
F5
```

o

```text
Ctrl + F5
```

---

# Autenticación

La aplicación utiliza autenticación basada en JWT.

## Flujo de autenticación

1. El usuario inicia sesión.
2. El backend genera un JWT.
3. El token es almacenado en LocalStorage.
4. El frontend reutiliza el token para llamadas autenticadas.

---

# Persistencia de Sesión

Para mantener la sesión del usuario entre recargas de página, se implementó almacenamiento local mediante:

- Browser LocalStorage

Esto permite:

- Persistencia de autenticación
- Mejor experiencia de usuario
- Reutilización segura del JWT

---

# Componentización

La interfaz fue desarrollada utilizando componentes reutilizables de Blazor.

Beneficios:

- Reutilización de código
- Mejor mantenibilidad
- Separación de responsabilidades UI
- Mayor organización del frontend

---

# Técnicas y Patrones Utilizados

## Dependency Injection (DI)

Se utilizó Inyección de Dependencias para desacoplar servicios y componentes.

---

## Repository Pattern

Se utilizó Repository Pattern para abstraer el acceso y consumo de datos desde el frontend hacia el backend.

---

## Service Layer Pattern

Se implementaron servicios especializados para centralizar llamadas HTTP y lógica de integración con el backend.

---

## Component-Based Architecture

La aplicación fue construida utilizando una arquitectura basada en componentes reutilizables de Blazor.

---

# Seguridad

## JWT Authentication

La autenticación se implementó utilizando JSON Web Tokens (JWT).

---

## Manejo de Tokens

Los tokens se almacenan localmente únicamente para fines de persistencia de sesión.

En escenarios productivos podrían utilizarse mecanismos adicionales como:

- Refresh Tokens
- Secure Cookies
- Token Rotation
- Identity Providers externos
- OAuth2 / OpenID Connect

---

# Buenas Prácticas Aplicadas

Durante el desarrollo se aplicaron buenas prácticas de ingeniería de software:

- Separación de responsabilidades
- Código desacoplado
- Configuración centralizada
- Componentes reutilizables
- Arquitectura mantenible
- Principios SOLID
- Inyección de dependencias
- Manejo centralizado de configuración
- Integración desacoplada con APIs

---

# Posibles Problemas Comunes

## Error de CORS

Si el frontend no puede conectarse al backend:

- Verificar que el Web API esté ejecutándose.
- Verificar que la URL en `Program.cs` sea correcta.
- Validar configuración de CORS en el backend.

---

## Error 401 Unauthorized

Verificar:

- Que el JWT haya sido generado correctamente.
- Que el token exista en LocalStorage.
- Que el backend esté validando correctamente el JWT.

---

## Error de conexión HTTP

Verificar:

- Que el backend esté corriendo.
- Que el puerto configurado sea correcto.
- Que HTTPS esté habilitado.

---

# Arquitectura General

```text
Blazor WebAssembly SPA
        ↓
HTTP / REST API
        ↓
ASP.NET Core Web API
        ↓
Entity Framework Core
        ↓
SQL Server
```

---

# Objetivo del Proyecto

El objetivo principal de este proyecto fue demostrar:

- Desarrollo moderno con Blazor WebAssembly
- Integración frontend/backend desacoplada
- Implementación de autenticación JWT
- Buenas prácticas de arquitectura
- Diseño mantenible y escalable
- Conocimientos de ingeniería de software moderna

---

# Nota

Este proyecto fue desarrollado con fines demostrativos y técnicos como parte de evaluación de habilidades de ingeniería de software y arquitectura de aplicaciones modernas en .NET.

---

# Contacto

En caso de dudas problemas durante la configuración o ejecución del proyecto, contactar con Eduardo Barrios (Ingeniero de Software).