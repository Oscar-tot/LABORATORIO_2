# Checklist de Capturas de Pantalla

Antes de entregar el laboratorio, asegúrate de tener estas capturas:

## ✅ Capturas Requeridas

### 1. IIS Manager - Configuración
- [ ] Application Pool configurado con "No Managed Code"
- [ ] Sitio web "HolaMundoApi" creado
- [ ] Binding configurado (puerto 8080 o el que uses)
- [ ] Estado del sitio "Started"

**Guardar como:** `screenshots/iis-config.png`

### 2. Endpoint POST - Enviando Texto
- [ ] Herramienta usada (Postman, PowerShell, o cURL)
- [ ] URL: http://localhost:8080/texto
- [ ] Method: POST
- [ ] Body con texto de ejemplo
- [ ] Respuesta exitosa con JSON

**Guardar como:** `screenshots/post-request.png`

### 3. Endpoint GET - Recuperando Texto
- [ ] URL: http://localhost:8080/texto
- [ ] Method: GET
- [ ] Respuesta con el texto almacenado
- [ ] Fecha de almacenamiento visible

**Guardar como:** `screenshots/get-request.png`

### 4. File Server - Archivo Almacenado
- [ ] Explorador de Windows mostrando la ruta del servidor
- [ ] Archivo `mensaje.txt` visible
- [ ] Abrir el archivo con Notepad mostrando el contenido
- [ ] Ruta completa visible (\\servidor\shared o C:\FileServer)

**Guardar como:** `screenshots/file-server.png`

### 5. IIS - Aplicación Ejecutándose
- [ ] IIS Manager mostrando el sitio en ejecución
- [ ] Worker Process activo
- [ ] O navegador accediendo a http://localhost:8080

**Guardar como:** `screenshots/iis-running.png`

### 6. Código Fuente (Opcional pero recomendado)
- [ ] Program.cs con los endpoints implementados
- [ ] appsettings.json con la configuración del FileServerPath

**Guardar como:** `screenshots/codigo-fuente.png`

## 🎥 Video

- [ ] Video grabado (máximo 1 minuto)
- [ ] Video subido a YouTube, Google Drive, o plataforma similar
- [ ] URL del video agregada al README.md
- [ ] Video muestra:
  - Aplicación ejecutándose en IIS
  - Envío de texto con POST
  - Recuperación de texto con GET
  - Archivo en el File Server
  
**Agregar URL en:** README.md (sección "Video Explicativo")

## 📄 Documentos a Entregar

- [ ] README.md completado
- [ ] Carpeta `screenshots/` con todas las imágenes
- [ ] Código fuente del proyecto
- [ ] URL del video en el README
