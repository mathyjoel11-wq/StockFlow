# StockFlow 📦

StockFlow es un sistema de gestión de inventario desarrollado en C# y .NET,
orientado a pequeños y medianos negocios.

El proyecto busca facilitar la administración de productos, stock y usuarios,
manteniendo una arquitectura preparada para soportar múltiples negocios.

## 🚀 Estado del proyecto

Versión actual: **v1.0**

El núcleo inicial del sistema ya permite autenticación de usuarios y gestión
básica de productos mediante PostgreSQL.

## ⚙️ Funcionalidades actuales

- Inicio de sesión de usuarios
- Contraseñas protegidas mediante BCrypt
- Consulta de productos
- Registro de nuevos productos
- Asociación de productos a un negocio
- Persistencia de datos con PostgreSQL
- Validaciones a nivel de base de datos

## 🛠️ Tecnologías

- C#
- .NET
- PostgreSQL
- Npgsql
- BCrypt.Net

## 📁 Estructura

StockFlow/
├── Data/
├── Models/
├── Repositories/
├── Program.cs
└── StockFlow.csproj

## 🔐 Configuración

El proyecto utiliza un archivo `appsettings.json` local para almacenar
la cadena de conexión.

Por seguridad, este archivo no está incluido en el repositorio.

Para configurar el proyecto:

1. Copiar `appsettings.example.json`.
2. Renombrar la copia a `appsettings.json`.
3. Configurar las credenciales locales de PostgreSQL.

## 🗺️ Próximas funcionalidades

- Edición de productos
- Desactivación de productos
- Gestión de categorías
- Alertas de stock mínimo
- Movimientos de inventario
- Registro de negocios y usuarios
- Interfaz gráfica

## 👨‍💻 Autor

Desarrollado por **MJ Software**.