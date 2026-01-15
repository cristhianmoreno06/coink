# Coink -- 📘 Paso a paso de implementación y ejecución

## 🧭 Descripción general

Este documento describe **paso a paso** todo lo que se realizó en el
proyecto **Coink**, así como las instrucciones detalladas para su
correcta ejecución.\
Está pensado para que un evaluador pueda **entender las decisiones
técnicas** y **ejecutar el proyecto sin contexto previo**.

------------------------------------------------------------------------

## 📁 Estructura del proyecto

``` text
Coink/
 ├── Controllers/
 │   └── UsersController.cs
 ├── Contracts/
 │   ├── CreateUserRequest.cs
 │   └── CreateUserResponse.cs
 ├── Validation/
 │   └── CreateUserRequestValidator.cs
 ├── Models/
 │   ├── Country.cs
 │   ├── Department.cs
 │   ├── Municipality.cs
 │   └── User.cs
 ├── Data/
 │   ├── CoinkDbContext.cs
 │   ├── DbSeeder.cs
 │   ├── DbConnectionFactory.cs
 │   └── UserRepository.cs
 ├── Services/
 │   └── UserService.cs
 ├── Common/
 │   └── GlobalExceptionHandler.cs
 ├── db/
 │   └── stored_procedures.sql
 ├── Program.cs
 └── Coink.csproj
```
------------------------------------------------------------------------

## 🛠️ Qué se hizo (implementación técnica)

### 🏗️ Creación del proyecto

-   Se creó una **Web API en .NET 8** usando ASP.NET Core.
-   IDE utilizado: **Rider**.
-   Se habilitó **Swagger** para documentación y pruebas.

------------------------------------------------------------------------

### 🗄️ Diseño del modelo de datos (PostgreSQL)

Se definieron las siguientes tablas:

-   **countries** (tabla paramétrica)
-   **departments** (pertenece a un país)
-   **municipalities** (pertenece a un departamento)
-   **users** (referencia a país, departamento y municipio)

Relaciones:
- `departments.country_id → countries.id`
- `municipalities.department_id → departments.id`
- `users.country_id → countries.id`
- `users.department_id → departments.id`
- `users.municipality_id → municipalities.id`

------------------------------------------------------------------------

### 🧱 Uso de Entity Framework Core

Entity Framework Core se utilizó **exclusivamente** para:

-   Crear el esquema de la base de datos
-   Manejar migraciones
-   Crear llaves foráneas e índices
-   Ejecutar seed de datos paramétricos

No se utiliza EF Core para insertar usuarios.

------------------------------------------------------------------------

### 🌱 Seed de datos iniciales

Se implementó un `DbSeeder` que inserta datos si la tabla `countries`
está vacía:

-   **País**
-   Colombia (Id = 1)
-   **Departamentos**
-   Antioquia (Id = 10)
-   Cundinamarca (Id = 11)
-   **Municipios**
-   Medellín (Id = 100)
-   Bogotá D.C. (Id = 200)

Esto permite probar el endpoint sin insertar datos manuales.

------------------------------------------------------------------------

### 🧠 Rutina en PostgreSQL

La creación del usuario se realiza mediante una **FUNCTION** en
PostgreSQL:

-   **Nombre:** `fn_create_user`
-   **Retorna:** `userId`

La función:
- Valida campos requeridos
- Verifica existencia de país, departamento y municipio
- Valida coherencia jerárquica
- Inserta el usuario - Retorna el ID creado

Se eligió **FUNCTION** en lugar de `PROCEDURE` para facilitar la
integración con Dapper.

------------------------------------------------------------------------

### 🔌 Acceso a datos con Dapper

-   Se utiliza **Dapper** para ejecutar la función PostgreSQL.
-   No se realizan inserts directos desde la API.
-   Cumple el requisito de acceso a datos mediante rutina en BD.

------------------------------------------------------------------------

### ✅ Validación de requests

Se implementó validación usando **FluentValidation**:

-   `FullName`: requerido, mínimo 3 caracteres
-   `Phone`: solo dígitos, entre 7 y 10
-   `Address`: requerido, mínimo 5
-   IDs mayores a 0

------------------------------------------------------------------------

### 🚨 Manejo de errores

Se implementó un handler global:

-   Errores de validación → `ValidationProblemDetails`
-   Errores lanzados por PostgreSQL → `ProblemDetails`
-   Errores inesperados → HTTP 500

Swagger muestra respuestas claras y consistentes.

------------------------------------------------------------------------

## ⚙️ Ejecución del proyecto (paso a paso)

### 📦 Requisitos previos

-   **.NET 8 SDK** instalado:

``` bash
dotnet --info
```

-   **PostgreSQL** en ejecución
-   **Base de datos creada**:

``` sql
CREATE DATABASE coink;
```

------------------------------------------------------------------------

### 🔌 Configuración de conexión a la base de datos

En `appsettings.json`:

``` json
{
  "ConnectionStrings": {
    "CoinkDb": "Host=localhost;Port=5432;Database=coink;Username=postgres;Password=postgres"
  }
}
```

------------------------------------------------------------------------

### 📥 Restaurar dependencias

``` bash
cd C:\var\www\Coink\Coink
dotnet restore
```

------------------------------------------------------------------------

### 🧬 Migraciones

Instalar herramienta EF (local):

``` bash
dotnet new tool-manifest
dotnet tool install dotnet-ef
```

Crear migración:

``` bash
dotnet tool run dotnet-ef migrations add InitialCreate
```

Aplicar migración:

``` bash
dotnet tool run dotnet-ef database update
```

------------------------------------------------------------------------

### 🧠 Crear rutina en PostgreSQL

Ejecutar el archivo:

    db/stored_procedures.sql

Ejemplo:

``` bash
psql -h localhost -U postgres -d coink -f db/stored_procedures.sql
```

------------------------------------------------------------------------

### 🚀 Ejecutar la API

``` bash
dotnet run
```

------------------------------------------------------------------------

### 📘 Swagger

Abrir en navegador:

    https://localhost:<PUERTO>/swagger

------------------------------------------------------------------------

## 🔗 Prueba del endpoint

### POST /api/users

Body válido:

``` json
{
  "fullName": "Carlos Moreno",
  "phone": "3001234567",
  "address": "Calle 123 #45-67",
  "countryId": 1,
  "departmentId": 10,
  "municipalityId": 100
}
```

Respuesta:

``` json
{
  "userId": 1
}
```

------------------------------------------------------------------------

## 🧯 Problemas comunes

### ❌ No existe la relación `countries`

No se aplicaron migraciones:

``` bash
dotnet tool run dotnet-ef database update
```

### ❌ No existe la función `fn_create_user`

No se ejecutó el script `stored_procedures.sql` en la base correcta.

------------------------------------------------------------------------

## 🎯 Conclusión

El proyecto demuestra:

-   Uso correcto de migraciones
-   Separación de responsabilidades
-   Validaciones en API y base de datos
-   Acceso a datos mediante rutina PostgreSQL
-   Documentación clara y pruebas con Swagger

------------------------------------------------------------------------

## 👤 Autor

Cristhian Alexander Moreno Mancilla\
Prueba técnica -- Backend\
Proyecto: **Coink**
