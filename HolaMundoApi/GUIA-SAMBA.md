# Guía Rápida: Configuración de Servidor Samba

## 📋 Opción 1: Servidor Samba Local (Para Pruebas)

### Método Automático (Recomendado) ⚡

**Ejecutar el script incluido como Administrador:**

```powershell
cd "c:\Users\oscar\Desktop\LABORATORIO 2\HolaMundoApi"

# Ejecutar como administrador
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
.\setup-samba-local.ps1
```

Este script:
- ✅ Crea la carpeta `C:\SharedFolder`
- ✅ La comparte como `\\TU-PC\shared`
- ✅ Configura permisos
- ✅ Actualiza `appsettings.json` automáticamente
- ✅ Prueba la conexión

---

### Método Manual 🔧

**1. Crear carpeta compartida:**

```powershell
# Crear carpeta
New-Item -Path "C:\SharedFolder" -ItemType Directory -Force

# Compartir con permisos completos
New-SmbShare -Name "shared" -Path "C:\SharedFolder" -FullAccess "Everyone"
```

**2. Verificar que se compartió:**

```powershell
Get-SmbShare -Name "shared"
```

**3. Probar acceso:**

```powershell
# Ver si puedes acceder
Test-Path "\\$env:COMPUTERNAME\shared"

# Crear archivo de prueba
"Test" | Out-File "\\$env:COMPUTERNAME\shared\test.txt"

# Leer archivo
Get-Content "\\$env:COMPUTERNAME\shared\test.txt"
```

**4. Actualizar appsettings.json:**

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "FileServerPath": "\\\\NOMBRE-DE-TU-PC\\shared"
}
```

Para obtener el nombre de tu PC:
```powershell
$env:COMPUTERNAME
```

---

## 📋 Opción 2: Conectar a Servidor Samba Externo

Si tienes un servidor Linux con Samba o un NAS:

### 1. Verificar conectividad

```powershell
# Ping al servidor
ping 192.168.1.100

# Ver recursos compartidos disponibles
net view \\192.168.1.100
```

### 2. Probar conexión con credenciales

```powershell
# Conectar temporalmente
net use \\192.168.1.100\shared /user:usuario contraseña
```

### 3. Mapear unidad permanentemente (Recomendado)

```powershell
# Mapear como unidad Z:
net use Z: \\192.168.1.100\shared /user:usuario contraseña /persistent:yes

# Verificar
dir Z:
```

### 4. Configurar en appsettings.json

**Opción A - Ruta UNC:**
```json
{
  "FileServerPath": "\\\\192.168.1.100\\shared"
}
```

**Opción B - Unidad mapeada:**
```json
{
  "FileServerPath": "Z:\\"
}
```

---

## 🧪 Probar la Configuración

**1. Ejecutar la aplicación:**

```powershell
cd "c:\Users\oscar\Desktop\LABORATORIO 2\HolaMundoApi"
dotnet run
```

**2. Enviar texto (POST):**

```powershell
Invoke-RestMethod -Uri "http://localhost:5000/texto" -Method POST -Body "Prueba Samba" -ContentType "text/plain"
```

**3. Verificar archivo en el servidor:**

```powershell
# Si usas servidor local
Get-Content "\\$env:COMPUTERNAME\shared\mensaje.txt"

# Si usas unidad mapeada
Get-Content "Z:\mensaje.txt"

# Si usas servidor externo
Get-Content "\\192.168.1.100\shared\mensaje.txt"
```

**4. Recuperar texto (GET):**

```powershell
Invoke-RestMethod -Uri "http://localhost:5000/texto" -Method GET
```

---

## ⚠️ Solución de Problemas

### Error: "Access is denied"

```powershell
# Dar permisos completos a Everyone
icacls "C:\SharedFolder" /grant Everyone:F /T
```

### Error: "Network path not found"

```powershell
# Verificar que el servicio de recursos compartidos está activo
Get-Service LanmanServer | Start-Service

# Verificar firewall
Get-NetFirewallRule -DisplayName "File and Printer Sharing*" | Enable-NetFirewallRule
```

### Error: "The specified network name is no longer available"

```powershell
# Reiniciar servicios de red
Restart-Service LanmanServer
Restart-Service LanmanWorkstation
```

### Ver recursos compartidos activos

```powershell
# Ver todos los recursos compartidos en tu PC
Get-SmbShare

# Ver conexiones activas
Get-SmbSession
```

---

## 🔒 Configuración de Seguridad para IIS

Cuando despliegues en IIS, necesitas dar permisos al Application Pool:

```powershell
# Para servidor local
icacls "\\$env:COMPUTERNAME\shared" /grant "IIS AppPool\HolaMundoApiPool:(OI)(CI)F"

# Para unidad mapeada
icacls "Z:\" /grant "IIS AppPool\HolaMundoApiPool:(OI)(CI)F"

# Para servidor externo
icacls "\\192.168.1.100\shared" /grant "IIS AppPool\HolaMundoApiPool:(OI)(CI)F"
```

---

## 📝 Resumen de Comandos Rápidos

```powershell
# Crear y compartir carpeta local
New-Item -Path "C:\SharedFolder" -ItemType Directory -Force
New-SmbShare -Name "shared" -Path "C:\SharedFolder" -FullAccess "Everyone"

# Ver nombre de tu PC
$env:COMPUTERNAME

# Probar acceso
Test-Path "\\$env:COMPUTERNAME\shared"

# Ejecutar aplicación
cd "c:\Users\oscar\Desktop\LABORATORIO 2\HolaMundoApi"
dotnet run

# Probar POST
Invoke-RestMethod -Uri "http://localhost:5000/texto" -Method POST -Body "Hola Samba" -ContentType "text/plain"

# Probar GET
Invoke-RestMethod -Uri "http://localhost:5000/texto" -Method GET

# Ver archivo creado
Get-Content "\\$env:COMPUTERNAME\shared\mensaje.txt"
```
