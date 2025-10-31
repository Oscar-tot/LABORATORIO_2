# HolaMundoApi - Laboratorio 2
## API de Almacenamiento de Texto con File Server

### 📋 Descripción
Aplicación .NET Core 8 (Web API) que permite almacenar y recuperar texto mediante endpoints REST. Los datos se almacenan en un File Server accesible por Samba o NFS.

### 🎯 Endpoints

#### 1. POST /texto
Envía y almacena texto en el servidor de archivos.

**Request:**
```http
POST http://localhost:5000/texto
Content-Type: text/plain

Este es el texto que quiero almacenar
```

**Response (200 OK):**
```json
{
  "mensaje": "Texto almacenado exitosamente",
  "contenido": "Este es el texto que quiero almacenar",
  "ubicacion": "\\\\servidor\\shared\\mensaje.txt",
  "fecha": "2025-10-30T10:30:00"
}
```

#### 2. GET /texto
Obtiene el texto almacenado en el servidor de archivos.

**Request:**
```http
GET http://localhost:5000/texto
```

**Response (200 OK):**
```json
{
  "mensaje": "Texto recuperado exitosamente",
  "contenido": "Este es el texto que quiero almacenar",
  "fecha": "2025-10-30T10:30:00"
}
```

**Response (404 Not Found):**
```json
{
  "mensaje": "No hay texto almacenado aún"
}
```

---

## 🔧 Configuración del File Server

### Opción 1: Servidor Samba (Recomendado para Windows)

**Editar `appsettings.json`:**
```json
{
  "FileServerPath": "\\\\192.168.1.100\\shared"
}
```

**O usar ruta local mapeada:**
```json
{
  "FileServerPath": "Z:\\MiCarpetaCompartida"
}
```

### Opción 2: Servidor NFS (Linux/Unix)

**Montar el NFS en Windows:**
```powershell
# Habilitar cliente NFS en Windows (ejecutar como administrador)
Enable-WindowsOptionalFeature -Online -FeatureName ServicesForNFS-ClientOnly

# Montar el recurso NFS
mount -o anon \\192.168.1.100\nfs\shared Z:
```

**Configurar en `appsettings.json`:**
```json
{
  "FileServerPath": "Z:\\"
}
```

### Configuración para Desarrollo Local

Para pruebas locales, `appsettings.Development.json` está configurado con:
```json
{
  "FileServerPath": "C:\\FileServer"
}
```

Esta carpeta se creará automáticamente al iniciar la aplicación.

---

## 🚀 Publicación en IIS

### 1. Publicar la aplicación
```powershell
cd HolaMundoApi
dotnet publish -c Release -o ./publish
```

### 2. Configurar IIS

1. **Instalar ASP.NET Core Hosting Bundle:**
   - Descargar de: https://dotnet.microsoft.com/download/dotnet/8.0
   - Instalar "ASP.NET Core Runtime - Windows Hosting Bundle"
   - Reiniciar IIS: `iisreset`

2. **Crear Application Pool:**
   - Abrir IIS Manager
   - Application Pools → Add Application Pool
   - Name: `HolaMundoApiPool`
   - .NET CLR Version: `No Managed Code`
   - Managed Pipeline Mode: `Integrated`

3. **Crear Sitio Web:**
   - Sites → Add Website
   - Site name: `HolaMundoApi`
   - Application pool: `HolaMundoApiPool`
   - Physical path: `C:\inetpub\HolaMundoApi` (copiar archivos de `./publish` aquí)
   - Binding: HTTP, Port: 8080

4. **Configurar Permisos:**
   ```powershell
   # Dar permisos al Application Pool sobre la carpeta del sitio
   icacls "C:\inetpub\HolaMundoApi" /grant "IIS AppPool\HolaMundoApiPool:(OI)(CI)RX"
   
   # Dar permisos sobre el File Server
   icacls "\\servidor\shared" /grant "IIS AppPool\HolaMundoApiPool:(OI)(CI)F"
   ```

5. **Configurar web.config:**
   El archivo `web.config` se genera automáticamente con `dotnet publish`. Verificar que contenga:
   ```xml
   <?xml version="1.0" encoding="utf-8"?>
   <configuration>
     <system.webServer>
       <handlers>
         <add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" resourceType="Unspecified" />
       </handlers>
       <aspNetCore processPath="dotnet" 
                   arguments=".\HolaMundoApi.dll" 
                   stdoutLogEnabled="true" 
                   stdoutLogFile=".\logs\stdout" 
                   hostingModel="inprocess" />
     </system.webServer>
   </configuration>
   ```

6. **Iniciar el sitio:**
   - En IIS Manager, seleccionar el sitio `HolaMundoApi`
   - Click en "Start" en el panel Actions

### 3. Probar la aplicación

**Acceder desde el navegador:**
```
http://localhost:8080
```

**Enviar texto (POST):**
```powershell
Invoke-RestMethod -Uri "http://localhost:8080/texto" -Method POST -Body "Mi primer mensaje" -ContentType "text/plain"
```

**Obtener texto (GET):**
```powershell
Invoke-RestMethod -Uri "http://localhost:8080/texto" -Method GET
```

---

## 📦 Estructura del Proyecto

```
HolaMundoApi/
├── Program.cs                      # Endpoints y lógica principal
├── appsettings.json                # Configuración para producción (Samba/NFS)
├── appsettings.Development.json    # Configuración para desarrollo local
├── HolaMundoApi.csproj             # Archivo del proyecto
└── bin/Debug/net9.0/               # Binarios compilados
```

---

## 🎥 Video Explicativo

**URL del Video:** [AGREGAR AQUÍ LA URL DEL VIDEO]

**Duración:** Menos de 1 minuto

**Contenido del video:**
- Demostración de los endpoints POST y GET
- Conexión al File Server (Samba/NFS)
- Ejecución en IIS
- Verificación del almacenamiento de archivos

---

## 📸 Capturas de Pantalla

### 1. Configuración de IIS
![IIS Configuration](screenshots/iis-config.png)
*Configuración del Application Pool y sitio web en IIS*

### 2. Endpoint POST - Enviar Texto
![POST Request](screenshots/post-request.png)
*Envío de texto mediante el endpoint POST*

### 3. Endpoint GET - Recuperar Texto
![GET Request](screenshots/get-request.png)
*Recuperación del texto almacenado mediante GET*

### 4. File Server - Archivo Almacenado
![File Server](screenshots/file-server.png)
*Archivo mensaje.txt almacenado en el servidor Samba/NFS*

### 5. Aplicación Ejecutándose en IIS
![IIS Running](screenshots/iis-running.png)
*Estado de la aplicación en IIS Manager*

---

## 🛠️ Compilación Local

```powershell
# Compilar el proyecto
dotnet build -p:Version=1.1

# Ejecutar localmente (puerto 5000)
dotnet run

# Publicar para producción
dotnet publish -c Release -o ./publish
```

**Carpeta de salida de compilación:**
```
HolaMundoApi/bin/Debug/net9.0/
```

---

## ⚠️ Solución de Problemas

### Error: "Cannot access file server"
- Verificar que la ruta del File Server está correctamente configurada
- Comprobar permisos de red y acceso al recurso compartido
- Verificar credenciales de Samba/NFS

### Error: "HTTP Error 502.5 - Process Failure"
- Verificar que ASP.NET Core Hosting Bundle está instalado
- Comprobar que el Application Pool está configurado con "No Managed Code"
- Revisar logs en `C:\inetpub\HolaMundoApi\logs\stdout`

### Error: "Access Denied" al escribir archivos
- Dar permisos al Application Pool sobre el File Server:
  ```powershell
  icacls "\\servidor\shared" /grant "IIS AppPool\HolaMundoApiPool:(OI)(CI)F"
  ```

---

## 📝 Notas Adicionales

- La aplicación crea automáticamente el directorio si no existe
- El archivo se llama `mensaje.txt` y se sobrescribe en cada POST
- Para usar múltiples archivos, modificar el código para recibir un nombre de archivo en la petición
- La aplicación usa .NET 9.0 (compatible con .NET Core 8)

---

## 👨‍💻 Autor
**Laboratorio 2 - Sistemas Operativos**  
Fecha: 30 de octubre de 2025
