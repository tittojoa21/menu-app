# MenuApp

Sistema de cartas digitales para restaurantes: cada dueño se registra, arma su carta con categorías y productos, y los clientes la ven desde el celular.
Proyecto full stack de la Tecnicatura Universitaria en Programación (Universidad Austral).

| Parte | Tecnología |
|---|---|
| **Backend** (`backend/`) | C# · .NET 9 · ASP.NET Core Web API · Entity Framework Core · SQLite · JWT · Swagger |
| **Frontend** (`frontend/`) | Angular 20 · TypeScript · componentes standalone · diseño responsive |

## Funcionalidades
- Registro e inicio de sesión de dueños de restaurantes con **JWT**
- Listado público de restaurantes y de la carta de cada uno
- ABM de categorías (con descripción e imagen) y de productos, solo para el dueño logueado
- Descuentos por producto y **happy hour**
- Aumento de todos los precios de la carta en un porcentaje con un solo pedido
- Edición y baja de la cuenta del usuario
- Frontend 100% responsive, con rutas protegidas por guards

## Arquitectura del backend
Arquitectura en capas **Controller → Service → Repository**, con DTOs de entrada y salida separados de las entidades:

```
backend/MenuApi/
  Controllers/    endpoints: authentication, users, categories, products
  Services/       lógica de negocio (interfaces + implementaciones), generación de tokens
  Repositories/   acceso a datos con Entity Framework (interfaces + implementaciones)
  Entities/       User, Category, Product
  Models/         Requests y Responses (DTOs)
  Data/           DbContext y datos de ejemplo
  Migrations/     migraciones de Entity Framework
```

### Endpoints principales
| Método | Ruta | Acceso |
|---|---|---|
| POST | `/api/authentication/login` | público |
| POST | `/api/users` | público (registro) |
| GET / PUT / DELETE | `/api/users/me` | logueado |
| GET | `/api/users/{id}/categories` · `/api/users/{id}/products` | público |
| GET / POST / PUT / DELETE | `/api/categories/...` · `/api/products/...` | dueño |
| PUT | `/api/products/{id}/discount` · `/api/products/{id}/happy-hour` | dueño |
| PUT | `/api/products/me/prices` | dueño (aumento por porcentaje) |

## Cómo correrlo

**Backend** (necesita el SDK de .NET 9):
```bash
cd backend/MenuApi
dotnet run
```
Queda en `http://localhost:5080` con Swagger en `/swagger`. La base SQLite se crea sola con un restaurante de ejemplo.

**Frontend** (necesita Node.js):
```bash
cd frontend
npm install
npm start
```
Queda en `http://localhost:4200`.

**Usuario de prueba:** `dueno@laesquina.com` / `1234`

> La clave JWT de `appsettings.json` es solo para desarrollo local. En producción se reemplaza con la variable de entorno `Jwt__Key`.

## Autor
Joaquín Rodríguez Gala · [LinkedIn](https://www.linkedin.com/in/joaqu%C3%ADn-rodr%C3%ADguez-gala-2022a0279/) · [GitHub](https://github.com/tittojoa21)
