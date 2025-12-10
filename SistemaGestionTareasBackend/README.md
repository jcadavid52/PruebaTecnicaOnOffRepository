# Sistema Backend Gestión Tareas

Backend para un sistema de gestión de tareas --- API y lógica del
servidor.

## 📄 Descripción

Este proyecto implementa la lógica backend de un sistema para la gestión
de tareas usando .Net 9 con C# y base de datos SQL Server.\
Incluye una arquitectura limpia organizada con proyectos separados(capas) para la API,
la lógica de negocio y las pruebas unitarias.

------------------------------------------------------------------------

## 📂 Estructura del Proyecto

-   **src/** --- Código fuente principal\
-   **SistemaGestionTareas.sln** --- Solución principal de .NET\
-   **SistemaGestionTareas.ApiTests/** --- Pruebas para la API\
-   **SistemaGestionTareas.ApplicationCoreTests/** --- Pruebas unitarias
    de la lógica de negocio\
-   **.gitignore**, **.dockerignore** --- Configuración para control de
    versiones y Docker

------------------------------------------------------------------------

## ✅ Requisitos Previos

-   .NET SDK compatible con la solución (recomendado .NET 9)\
-   Visual Studio, Visual Studio Code o Rider\
-   Docker (opcional)

------------------------------------------------------------------------

## 🚀 Cómo Ejecutar el Proyecto Localmente

### 1. Clonar el repositorio

``` bash
git clone https://github.com/jcadavid52/PruebaTecnicaOnOffRepository.git
```

### 2. Abrir la solución

Entrar en la carpeta del proyecto
cd SistemaGestionTareasBackend

Abre **SistemaGestionTareas.sln** en tu IDE preferido.

### 3. Restaurar dependencias

``` bash
dotnet restore
```

### 4. Ejecutar la API

``` bash
dotnet run --project src/SistemaGestionTareas.Api
```
# Nota

 el proyecto por https se ejecutará en el puerto 7122 y por http en el puerto 5224

------------------------------------------------------------------------

## 🧪 Ejecutar Pruebas

Este proyecto incluye pruebas unitarias para Core y API.

Ejecutarlas con:

``` bash
dotnet test
```

------------------------------------------------------------------------

## 🛠️ Tecnologías Utilizadas

-   .NET / C#\
-   Testing con xUnit (o MSTest/NSubstitute según configuración
    interna)\
-   Arquitectura por capas\
-   Docker (opcional según despliegue)

------------------------------------------------------------------------
## 🗄️ Configuración de Base de Datos
Este proyecto permite dos formas de configurar y crear la base de datos:
### ✅ **1. Usar Script SQL (Método Directo)**


1.  Base de datos\
2.  Tablas\
3.  Relaciones\
4.  Datos iniciales (si vienen incluidos)
   
**Pasos:** 1. Abrir SQL Server Management Studio (SSMS) o tu herramienta
SQL preferida\
2. Conectarte a tu servidor SQL\
3. Ejecutar el script completo\
4. Confirmar que la BD fue creada correctamente

Esto es útil para entornos donde no se desea ejecutar migraciones desde
.NET.

#### 🔧 Configurar la cadena de conexión

Edita la cadena de conexión en:

    appsettings.Development.json

Ejemplo:

``` json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=SistemaTareasDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

#### ▶️ Ejecutar la migración para crear la base de datos

Desde la raíz del proyecto API:

``` bash
dotnet ef database update
```

Esto creará automáticamente:

-   Base de datos\
-   Tablas\
-   Relaciones definidas en los modelos y configuraciones

#### 🆕 Agregar nuevas migraciones

Si modificas el modelo o agregas nuevas entidades:

``` bash
dotnet ef migrations add NombreDeLaMigracion
dotnet ef database update
```
------------------------------------------------------------------------

## 📈 Buenas Prácticas Implementadas

-   Separación clara de responsabilidades (API, Core, Tests)\
-   Uso de pruebas automáticas\
-   Soporte para contenedores mediante `.dockerignore`\
-   Manejo limpio de solución y estructura de carpetas

