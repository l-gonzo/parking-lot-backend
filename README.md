# 🚗 ParkingLot

Sistema de gestión de entradas y salidas de vehículos desarrollado en **.NET 8 / ASP.NET Core**.  
Incluye manejo de usuarios, registros, generación de códigos de barras y reportes en PDF.

---

## 📦 Requisitos previos

Asegúrate de tener instalado en la máquina:

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download)  
- [SQL Server 2022](https://www.microsoft.com/es-es/sql-server/sql-server-downloads) o compatible  
- [Git](https://git-scm.com/)  

Opcional (para desarrollo):

- [Visual Studio Code](https://code.visualstudio.com/) o [Visual Studio](https://visualstudio.microsoft.com/)  
- Extensión **C#** para VSCode  

---

## 🚀 Instalación

Clonar el repositorio:

```bash
git clone https://github.com/usuario/ParkingLot.git
cd ParkingLot

Restaurar dependencias del proyecto:
``dotnet restore```

⚙️ Configuración

Copiar el archivo de configuración de ejemplo:



cp appsettings.json appsettings.Development.json


Editar appsettings.Development.json con tus credenciales de SQL Server:


"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=ParkingLotDB;User Id=tu_usuario;Password=tu_password;"
}


Crear la base de datos y aplicar migraciones:

dotnet ef database update


▶️ Ejecución

Para correr en modo desarrollo:

dotnet run


📂 Estructura del proyecto
```
ParkingLot/
│── Data/                # Contexto de base de datos (Entity Framework)
│── Models/              # Modelos de datos
│── Utils/               # Utilidades del proyecto
│── wwwroot/             # Archivos estáticos (js, css, etc.)
│── Program.cs           # Punto de entrada
│── appsettings.json     # Configuración base
```

🛠️ Comandos útiles

Compilar el proyecto:
dotnet build


