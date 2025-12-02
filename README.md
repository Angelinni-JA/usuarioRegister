# Camilo Angel - Sistema de Perfiles

Aplicación web completa para gestionar perfiles de usuarios con imágenes y comentarios.

## Características

- ✅ Crear perfiles con nombre, teléfono, dirección e imagen
- ✅ Subir imágenes desde el PC (almacenadas en `wwwroot/image`)
- ✅ Ver lista de todos los perfiles
- ✅ Ver detalles de un perfil específico
- ✅ Agregar comentarios a los perfiles
- ✅ Eliminar perfiles y comentarios
- ✅ Interfaz moderna con Bootstrap 5 y Bootstrap Icons

## Tecnologías

### Backend (CamiloAngel.API)
- ASP.NET Core 8.0 Web API
- Firebase Firestore (Base de datos NoSQL)
- Firebase Storage (Almacenamiento de imágenes)
- Swagger/OpenAPI

### Frontend (CamiloAngel.front)
- Blazor WebAssembly
- Bootstrap 5
- Bootstrap Icons

## Estructura del Proyecto

```
UsuarioSENA/
├── Perfiles.API/              # Backend API (CamiloAngel.API)
│   ├── Controllers/           # Controladores API
│   │   ├── PerfilesController.cs
│   │   └── ComentariosController.cs
│   ├── Data/                  # Contexto de base de datos
│   │   └── ApplicationDbContext.cs
│   ├── Models/                # Modelos de datos
│   │   ├── Perfil.cs
│   │   └── Comentario.cs
│   └── wwwroot/
│       └── image/             # Carpeta para imágenes
│
└── Perfiles.front/            # Frontend Blazor (CamiloAngel.front)
    ├── Models/                # Modelos del cliente
    ├── Services/              # Servicios HTTP
    ├── Pages/                 # Páginas Blazor
    │   ├── Home.razor         # Lista de perfiles
    │   ├── CrearPerfil.razor  # Formulario crear perfil
    │   └── DetallePerfil.razor # Detalle y comentarios
    └── Layout/                # Layout y navegación
```

## Configuración e Instalación

### Prerrequisitos
- .NET 8.0 SDK
- SQL Server LocalDB (incluido con Visual Studio)
- Visual Studio 2022 o VS Code

### Pasos de Instalación

1. **Restaurar paquetes NuGet**
   ```bash
   cd Perfiles.API
   dotnet restore
   
   cd ../Perfiles.front
   dotnet restore
   ```

2. **Crear la base de datos**
   
   Desde la carpeta `Perfiles.API`, ejecutar:
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

3. **Ejecutar el Backend**
   
   Desde la carpeta `Perfiles.API`:
   ```bash
   dotnet run
   ```
   
   La API estará disponible en: `https://localhost:7298`
   Swagger UI: `https://localhost:7298/swagger`

4. **Ejecutar el Frontend**
   
   Desde la carpeta `Perfiles.front`:
   ```bash
   dotnet run
   ```
   
   La aplicación estará disponible en: `https://localhost:7299`

## Uso de la Aplicación

### Crear un Perfil
1. Haz clic en "Crear Perfil" en el menú o en el botón de la página principal
2. Completa el formulario con:
   - Nombre
   - Teléfono
   - Dirección
   - Imagen (opcional, desde tu PC)
3. Haz clic en "Guardar"

### Ver Perfiles
- La página principal muestra todos los perfiles en formato de tarjetas
- Cada tarjeta muestra la imagen, nombre, teléfono, dirección y número de comentarios

### Ver Detalle de un Perfil
1. Haz clic en el botón "Ver" de cualquier perfil
2. Verás toda la información del perfil y sus comentarios

### Agregar Comentarios
1. En la página de detalle del perfil
2. Escribe tu comentario en el campo de texto
3. Presiona Enter o haz clic en el botón de enviar

### Eliminar
- **Perfil**: Haz clic en el botón "Eliminar" en la tarjeta del perfil
- **Comentario**: Haz clic en el ícono de papelera junto al comentario

## API Endpoints

### Perfiles
- `GET /api/Perfiles` - Obtener todos los perfiles
- `GET /api/Perfiles/{id}` - Obtener un perfil específico
- `POST /api/Perfiles` - Crear un nuevo perfil (multipart/form-data)
- `PUT /api/Perfiles/{id}` - Actualizar un perfil (multipart/form-data)
- `DELETE /api/Perfiles/{id}` - Eliminar un perfil

### Comentarios
- `GET /api/Comentarios/perfil/{perfilId}` - Obtener comentarios de un perfil
- `POST /api/Comentarios` - Crear un comentario
- `DELETE /api/Comentarios/{id}` - Eliminar un comentario

## Configuración de la Base de Datos

La cadena de conexión se encuentra en `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=PerfilesDB;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

Para cambiar a otro servidor SQL Server, modifica esta cadena de conexión.

## Almacenamiento de Imágenes

- Las imágenes se guardan en `Perfiles.API/wwwroot/image/`
- Se genera un nombre único (GUID) para cada imagen
- Tamaño máximo: 5 MB
- Formatos soportados: jpg, jpeg, png, gif, bmp, webp, svg
- URL relativa: `/image/[guid]_[filename]`

## Notas Importantes

1. **CORS**: El backend está configurado para permitir todas las solicitudes. En producción, configura CORS apropiadamente.

2. **Seguridad**: Esta es una aplicación de demostración. Para producción, considera:
   - Autenticación y autorización
   - Validación de tipos de archivo
   - Límites de tamaño de archivo
   - Sanitización de nombres de archivo
   - HTTPS obligatorio

3. **Puertos**: Asegúrate de que los puertos 7298 (API) y 7299 (Frontend) estén disponibles.

## Solución de Problemas

### Error de conexión a la base de datos
- Verifica que SQL Server LocalDB esté instalado
- Ejecuta las migraciones: `dotnet ef database update`

### Error CORS
- Verifica que el backend esté ejecutándose en `https://localhost:7298`
- Revisa la configuración de CORS en `Program.cs`

### Imágenes no se muestran
- Verifica que la carpeta `wwwroot/image` exista
- Verifica que `UseStaticFiles()` esté configurado en `Program.cs`
- Verifica la URL de la imagen en el navegador

## Mejoras Futuras

- [ ] Editar perfiles existentes
- [ ] Búsqueda y filtrado de perfiles
- [ ] Paginación de perfiles
- [ ] Autenticación de usuarios
- [ ] Permisos por usuario
- [ ] Validación de formularios más robusta
- [ ] Optimización de imágenes (resize, compresión)
- [ ] Soporte para múltiples imágenes por perfil

## Licencia

Este proyecto es de código abierto y está disponible para uso educativo.
