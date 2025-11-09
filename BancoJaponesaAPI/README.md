# Banco Japonesa API

API REST desarrollada con ASP.NET Core Web API (.NET 8.0) para la gestión de clientes y archivos del Banco Japonesa.

## 📋 Descripción General

Sistema de gestión que permite:
- Registro de clientes con fotografías de sus propiedades
- Carga masiva de archivos mediante archivos ZIP
- Registro automático de logs de todas las operaciones
- Consulta de información de clientes y archivos

## 🛠 Tecnologías Utilizadas

- **Framework**: ASP.NET Core Web API (.NET 8.0)
- **Base de Datos**: SQL Server
- **ORM**: Entity Framework Core (Code First)
- **Documentación**: Swagger/OpenAPI
- **Control de Versiones**: Git/GitHub

## 📦 Dependencias NuGet
```
Microsoft.EntityFrameworkCore.SqlServer (8.0.0)
Microsoft.EntityFrameworkCore.Tools (8.0.0)
Microsoft.EntityFrameworkCore.Design (8.0.0)
```

## 🗄 Estructura de Base de Datos

### Tabla: Clientes
- **CI** (PK, varchar(20)): Cédula de identidad
- **Nombres** (varchar(200)): Nombre completo
- **Direccion** (varchar(500)): Dirección
- **Telefono** (varchar(20)): Teléfono de contacto
- **FotoCasa1, FotoCasa2, FotoCasa3** (varbinary(max)): Fotografías
- **RutaFotoCasa1, RutaFotoCasa2, RutaFotoCasa3** (varchar(500)): Rutas de archivos
- **FechaRegistro** (datetime): Fecha de registro

### Tabla: ArchivosCliente
- **IdArchivo** (PK, int, Identity): ID del archivo
- **CICliente** (FK, varchar(20)): Referencia al cliente
- **NombreArchivo** (varchar(255)): Nombre del archivo
- **UrlArchivo** (varchar(500)): Ruta del archivo
- **TipoArchivo** (varchar(50)): Extensión del archivo
- **TamanoBytes** (bigint): Tamaño del archivo
- **FechaCarga** (datetime): Fecha de carga

### Tabla: LogApi
- **IdLog** (PK, int, Identity): ID del log
- **DateTime** (datetime): Fecha y hora
- **TipoLog** (varchar(50)): Tipo (Info, Warning, Error)
- **RequestBody** (text): Cuerpo de la petición
- **ResponseBody** (text): Cuerpo de la respuesta
- **UrlEndpoint** (varchar(500)): URL del endpoint
- **MetodoHttp** (varchar(10)): Método HTTP
- **DireccionIp** (varchar(50)): IP del cliente
- **Detalle** (text): Detalles adicionales
- **StatusCode** (int): Código de estado HTTP

## 🚀 Instrucciones de Ejecución Local

### Requisitos Previos
- Visual Studio 2022
- .NET 8.0 SDK
- SQL Server (LocalDB o SQL Server Express)

### Pasos de Instalación

1. **Clonar el repositorio**
```bash
git clone https://github.com/[tu-usuario]/lenguajesvisuales2-segundoparcial.git
cd lenguajesvisuales2-segundoparcial
```

2. **Configurar la cadena de conexión**

Editar `appsettings.json` y ajustar la cadena de conexión según tu entorno:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=BancoJaponesaDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

3. **Restaurar paquetes NuGet**
```bash
dotnet restore
```

4. **Ejecutar la aplicación**
```bash
dotnet run
```

La aplicación se abrirá en: `https://localhost:7xxx`

## 📚 Endpoints Disponibles

### Clientes

#### POST /api/Clientes
Registrar un nuevo cliente con sus fotografías.

**Body (form-data)**:
- CI: string (requerido)
- Nombres: string (requerido)
- Direccion: string (requerido)
- Telefono: string (requerido)
- FotoCasa1: file (opcional)
- FotoCasa2: file (opcional)
- FotoCasa3: file (opcional)

#### GET /api/Clientes
Obtener todos los clientes.

#### GET /api/Clientes/{ci}
Obtener un cliente específico por CI.

### Archivos

#### POST /api/Archivos/cargar
Cargar múltiples archivos desde un ZIP.

**Body (form-data)**:
- ciCliente: string (requerido)
- archivoZip: file (requerido, debe ser .zip)

#### GET /api/Archivos/cliente/{ci}
Obtener todos los archivos de un cliente.

#### GET /api/Archivos/{id}
Obtener información de un archivo específico.

#### DELETE /api/Archivos/{id}
Eliminar un archivo.

### Logs

#### GET /api/Logs
Obtener logs con filtros y paginación.

#### GET /api/Logs/{id}
Obtener detalle completo de un log.

#### GET /api/Logs/estadisticas
Obtener estadísticas de uso de la API.

#### DELETE /api/Logs/limpiar
Limpiar logs antiguos.

## 🧪 Pruebas con Postman

### Ejemplo 1: Registrar Cliente

**POST** `https://localhost:7xxx/api/Clientes`

Body (form-data):
- CI: 12345678
- Nombres: Juan Pérez
- Direccion: Av. España 1234, Asunción
- Telefono: 0981234567
- FotoCasa1: [archivo imagen]

### Ejemplo 2: Cargar Archivos ZIP

**POST** `https://localhost:7xxx/api/Archivos/cargar`

Body (form-data):
- ciCliente: 12345678
- archivoZip: [archivo .zip]

## 📁 Estructura del Proyecto
```
BancoJaponesaAPI/
├── Controllers/
│   ├── ClientesController.cs
│   ├── ArchivosController.cs
│   └── LogsController.cs
├── Data/
│   └── BancoJaponesaContext.cs
├── Middleware/
│   └── RequestLoggingMiddleware.cs
├── Models/
│   ├── Cliente.cs
│   ├── ArchivoCliente.cs
│   └── LogApi.cs
├── wwwroot/
│   └── uploads/
├── appsettings.json
├── Program.cs
└── README.md
```

## 👨‍💻 Autor

[Tu Nombre]
- Universidad del Norte (UNINORTE)
- Lenguajes Visuales II
- Segundo Parcial - 2025

## 📄 Licencia

Este proyecto es para fines académicos.

---

**Banco Japonesa** - Sistema de Gestión de Clientes
```

---

## 📝 PASOS FINALES PARA IMPLEMENTAR

### 1. Crear el proyecto en Visual Studio 2022
- File → New → Project
- Seleccionar "ASP.NET Core Web API"
- Nombre: `BancoJaponesaAPI`
- .NET 8.0

### 2. Crear las carpetas
```
Models/
Data/
Middleware/