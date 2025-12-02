# 🚀 Inicio Rápido - Camilo Angel

## Configuración Inicial (Solo la primera vez)

### Opción 1: Usando el script automático (Recomendado)
```powershell
.\setup-database.ps1
```

### Opción 2: Manual
```powershell
# 1. Ir a la carpeta del API
cd Perfiles.API

# 2. Instalar herramientas de EF Core (si no las tienes)
dotnet tool install --global dotnet-ef

# 3. Crear y aplicar migraciones
dotnet ef migrations add InitialCreate
dotnet ef database update

# 4. Volver a la raíz
cd ..
```

## Ejecutar la Aplicación

### Opción 1: Script automático (Recomendado)
```powershell
.\run-app.ps1
```
Este script abrirá dos ventanas de PowerShell:
- Una para el Backend (API)
- Una para el Frontend (Blazor)

### Opción 2: Manual (Dos terminales separadas)

**Terminal 1 - Backend:**
```powershell
cd Perfiles.API
dotnet run
```

**Terminal 2 - Frontend:**
```powershell
cd Perfiles.front
dotnet run
```

## Acceder a la Aplicación

Una vez que ambos servicios estén ejecutándose:

- **Frontend (Aplicación Web):** https://localhost:7299
- **Backend API:** https://localhost:7298
- **Swagger (Documentación API):** https://localhost:7298/swagger

## Uso de la Aplicación

### 1. Crear un Perfil
- Haz clic en "Crear Perfil" en el menú
- Completa el formulario:
  - Nombre
  - Teléfono
  - Dirección
  - Imagen (opcional)
- Haz clic en "Guardar"

### 2. Ver Perfiles
- La página principal muestra todos los perfiles en tarjetas
- Haz clic en "Ver" para ver los detalles

### 3. Agregar Comentarios
- En la página de detalle del perfil
- Escribe tu comentario y presiona Enter o haz clic en enviar

### 4. Eliminar
- **Perfil:** Botón "Eliminar" en la tarjeta
- **Comentario:** Ícono de papelera junto al comentario

## Estructura de Carpetas

```
UsuarioSENA/
├── Perfiles.API/           # Backend (CamiloAngel.API - Puerto 7298)
│   ├── Controllers/        # Endpoints API
│   ├── Data/              # Base de datos
│   ├── Models/            # Modelos
│   └── wwwroot/image/     # Imágenes guardadas
│
├── Perfiles.front/        # Frontend (CamiloAngel.front - Puerto 7299)
│   ├── Pages/             # Páginas Blazor
│   ├── Services/          # Servicios HTTP
│   └── Models/            # Modelos cliente
│
├── setup-database.ps1     # Script configuración DB
├── run-app.ps1           # Script ejecutar app
└── README.md             # Documentación completa
```

## Solución de Problemas Comunes

### ❌ Error: "No se puede conectar a la base de datos"
**Solución:** Ejecuta las migraciones:
```powershell
cd Perfiles.API
dotnet ef database update
```

### ❌ Error: "Puerto ya en uso"
**Solución:** Cierra otras aplicaciones que usen los puertos 7298 o 7299

### ❌ Las imágenes no se muestran
**Solución:** 
1. Verifica que la carpeta `Perfiles.API/wwwroot/image` exista
2. Verifica que el backend esté ejecutándose

### ❌ Error CORS
**Solución:** Asegúrate de que el backend esté ejecutándose en https://localhost:7298

## Características Principales

✅ Crear perfiles con información completa  
✅ Subir imágenes desde el PC  
✅ Ver lista de perfiles con imágenes  
✅ Ver detalles de cada perfil  
✅ Agregar comentarios a perfiles  
✅ Eliminar perfiles y comentarios  
✅ Interfaz moderna y responsive  
✅ API RESTful documentada con Swagger  

## Tecnologías Utilizadas

- **Backend:** ASP.NET Core 8.0 Web API
- **Frontend:** Blazor WebAssembly
- **Base de Datos:** SQL Server LocalDB
- **ORM:** Entity Framework Core 8.0
- **UI:** Bootstrap 5 + Bootstrap Icons

## Próximos Pasos

Para más información detallada, consulta el archivo `README.md`

---

**¿Necesitas ayuda?** Revisa el README.md completo o la documentación de Swagger en https://localhost:7298/swagger
