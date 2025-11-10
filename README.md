# 🏠 RealEstate API -- .NET 9 + MongoDB + Clean Architecture

Proyecto de ejemplo que implementa una API REST profesional con **.NET
9**, **MongoDB** y **Arquitectura Limpia**, aplicando principios SOLID,
DTOs, Repositorios, e Inyección de Dependencias.

------------------------------------------------------------------------

## 🚀 Características principales

-   .NET 9 Web API
-   MongoDB como base de datos
-   Arquitectura limpia (Domain / Application / Infrastructure / Api)
-   DTOs y Services
-   Inyección de dependencias (DI)
-   Swagger UI para pruebas
-   CRUD completo para entidades:
    -   Owner
    -   Property
    -   PropertyImage
    -   PropertyTrace

------------------------------------------------------------------------

## 🧱 Estructura del proyecto

    src/
    ├── Api/
    │   ├── Controllers/
    │   │   ├── OwnerController.cs
    │   │   ├── PropertyController.cs
    │   │   ├── PropertyImageController.cs
    │   │   └── PropertyTraceController.cs
    │   ├── Program.cs
    │   └── appsettings.json
    │
    ├── Application/
    │   ├── DTOs/
    │   └── Services/
    │
    ├── Domain/
    │   ├── Entities/
    │   └── Interfaces/
    │
    └── Infrastructure/
        ├── MongoModels/
        └── Repositories/

------------------------------------------------------------------------

## ⚙️ Configuración

### 1️⃣ Requisitos

-   [.NET SDK 9](https://dotnet.microsoft.com/en-us/download)
-   [MongoDB](https://www.mongodb.com/try/download/community)
-   Visual Studio Code o cualquier editor compatible

### 2️⃣ Clonar el proyecto

``` bash
git clone https://github.com/tuusuario/realestate-api-clean.git
cd realestate-api-clean
```

### 3️⃣ Configurar `appsettings.json`

``` json
{
  "MongoSettings": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "RealEstateDB"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

------------------------------------------------------------------------

## ▶️ Ejecución del proyecto

``` bash
dotnet run --project src/Api
```

Luego abre tu navegador en:

👉 **Swagger:** <http://localhost:5000/swagger>

------------------------------------------------------------------------

## 🧪 Endpoints principales

### Owner

  Método     Ruta                Descripción
  ---------- ------------------- ------------------
  `GET`      `/api/owner`        Listar owners
  `POST`     `/api/owner`        Crear owner
  `GET`      `/api/owner/{id}`   Obtener owner
  `PUT`      `/api/owner/{id}`   Actualizar owner
  `DELETE`   `/api/owner/{id}`   Eliminar owner

### Property

  -------------------------------------------------------------------------------------------------------------------
  Método                 Ruta                                                        Descripción
  ---------------------- ----------------------------------------------------------- --------------------------------
  `GET`                  `/api/property`                                             Listar propiedades

  `GET`                  `/api/property?name=Casa&minPrice=100000&maxPrice=500000`   Filtrar propiedades

  `POST`                 `/api/property`                                             Crear propiedad

  `PUT`                  `/api/property/{id}`                                        Actualizar propiedad

  `DELETE`               `/api/property/{id}`                                        Eliminar propiedad
  -------------------------------------------------------------------------------------------------------------------

### PropertyImage

  Método     Ruta                                Descripción
  ---------- ----------------------------------- -------------------
  `GET`      `/api/propertyimage/{propertyId}`   Listar imágenes
  `POST`     `/api/propertyimage`                Crear imagen
  `PUT`      `/api/propertyimage/{id}`           Actualizar imagen
  `DELETE`   `/api/propertyimage/{id}`           Eliminar imagen

### PropertyTrace

  Método   Ruta                                Descripción
  -------- ----------------------------------- -------------------------
  `GET`    `/api/propertytrace/{propertyId}`   Listar historial
  `POST`   `/api/propertytrace`                Crear registro de venta

------------------------------------------------------------------------

## 🧠 Ejemplo rápido (curl)

``` bash
curl -X POST "http://localhost:5000/api/owner"   -H "Content-Type: application/json"   -d '{
        "name": "Juan Pérez",
        "address": "Calle 123",
        "photo": "https://imgur.com/juanperez.png",
        "birthday": "1985-04-15T00:00:00Z"
      }'
```

------------------------------------------------------------------------

## 🧩 Patrones aplicados

-   Repository Pattern
-   Dependency Injection (DI)
-   DTO & Service Layer
-   Clean Architecture
-   Domain-Driven Design (DDD) básico

------------------------------------------------------------------------

## 📦 Base de datos esperada (MongoDB)

    RealEstateDB
     ├── Owners
     ├── Properties
     ├── PropertyImages
     └── PropertyTraces

------------------------------------------------------------------------

## 🧑‍💻 Autor

**Desarrollado por:** Angel Eduardo Rodríguez Arguello\
**Stack:** .NET 9 · MongoDB · Clean Architecture · Swagger\
**Licencia:** MIT
