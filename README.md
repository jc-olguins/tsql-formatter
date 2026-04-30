# T-SQL Formatter

Plugin de formateo de consultas T-SQL para SQL Server Management Studio (SSMS) 22.

## Funcionalidades

- Formateo automático de consultas T-SQL
- Reglas de formato personalizables
- Función de presets (guardar y cambiar entre múltiples estilos)
- Compatibilidad con formateo de solo la selección

## Requisitos

- SQL Server Management Studio 22
- .NET Framework 4.8

## Instalación

### Instalación automática (recomendada)

1. Compilar el proyecto
   ```powershell
   dotnet build src/Plugin/TSqlFormatter.Extension.csproj -c Release
   ```

2. Ejecutar el script de instalación en PowerShell con **permisos de administrador**
   ```powershell
   .\scripts\install-ssms.ps1
   ```

3. Reiniciar SSMS

### Instalación manual

1. Compilar el proyecto
   ```powershell
   dotnet build src/Plugin/TSqlFormatter.Extension.csproj -c Release
   ```

2. Copiar los siguientes archivos a la carpeta de extensiones de SSMS

   **Origen**: `src\Plugin\bin\Release\net48\`

   **Destino**: `C:\Program Files\Microsoft SQL Server Management Studio 22\Release\Common7\IDE\Extensions\TSqlFormatter\`

   | Archivo | Descripción |
   |---------|-------------|
   | `TSqlFormatter.Extension.dll` | Ensamblado principal |
   | `TSqlFormatter.Core.dll` | Biblioteca principal |
   | `Microsoft.SqlServer.TransactSql.ScriptDom.dll` | Analizador SQL |
   | `Newtonsoft.Json.dll` | Biblioteca JSON |

3. Copiar `src\Plugin\TSqlFormatter.Extension.pkgdef` a la misma carpeta

4. Crear y copiar `extension.vsixmanifest` con el siguiente contenido:
   ```xml
   <?xml version="1.0" encoding="utf-8"?>
   <PackageManifest Version="2.0.0" xmlns="http://schemas.microsoft.com/developer/vsx-schema/2011">
     <Metadata>
       <Identity Id="TSqlFormatter.Extension.a1b2c3d4-e5f6-7890-abcd-ef1234567890" Version="1.0.0" Language="en-US" Publisher="T-SQL Formatter" />
       <DisplayName>T-SQL Formatter</DisplayName>
       <Description>Extensión para SQL Server Management Studio para formatear consultas T-SQL.</Description>
     </Metadata>
     <Installation AllUsers="true">
       <InstallationTarget Id="Microsoft.VisualStudio.Ssms" Version="[17.0,)" />
     </Installation>
     <Dependencies>
       <Dependency Id="Microsoft.Framework.NDP" DisplayName="Microsoft .NET Framework" Version="[4.8,)" />
     </Dependencies>
     <Assets>
       <Asset Type="Microsoft.VisualStudio.VsPackage" Path="TSqlFormatter.Extension.pkgdef" />
     </Assets>
   </PackageManifest>
   ```

5. Limpiar la caché de SSMS (recomendado)
   ```powershell
   Remove-Item "$env:LocalAppData\Microsoft\SSMS\22.0*\ComponentModelCache\*" -Recurse -Force
   ```

6. Reiniciar SSMS

## Desinstalación

Ejecutar en PowerShell con **permisos de administrador**:
```powershell
.\scripts\uninstall-ssms.ps1
```

O eliminar manualmente la siguiente carpeta:
```
C:\Program Files\Microsoft SQL Server Management Studio 22\Release\Common7\IDE\Extensions\TSqlFormatter
```

## Uso

### Ejecución desde el menú

1. Abrir una consulta en SSMS
2. **Herramientas** → **T-SQL Formatter** → **Formatear T-SQL**

### Formateo de selección

1. Seleccionar la parte que se desea formatear
2. **Herramientas** → **T-SQL Formatter** → **Formatear T-SQL**

Si no hay selección, se formatea el documento completo.

### Configuración

Abrir la ventana de configuración desde **Herramientas** → **T-SQL Formatter** → **Configuración...**

## Reglas de formato

### Reglas básicas

| Elemento | Configuración |
|----------|---------------|
| Sangría | Tabulación |
| Palabras clave | Mayúsculas (SELECT, FROM, WHERE, etc.) |
| Posición de comas | Al inicio de línea |
| Saltos de línea | Por cláusula (SELECT, FROM, WHERE, JOIN, ORDER BY, etc.) |
| Espacios alrededor de operadores | Sí |
| Palabra clave AS | Forzada (los alias siempre llevan AS) |

### Ejemplo de formato

**Antes:**
```sql
select id,name,created_at from users u inner join orders o on u.id=o.user_id where u.status='active' and o.amount>100
```

**Después:**
```sql
SELECT
    u.id
    , u.name
    , u.created_at
FROM users AS u
INNER JOIN orders AS o
    ON u.id = o.user_id
WHERE u.status = 'active'
    AND o.amount > 100
```

## Archivos de configuración

Los archivos de configuración se cargan con la siguiente prioridad:

| Prioridad | Ubicación | Uso |
|-----------|-----------|-----|
| 1 (alta) | `.sqlformatter.json` en la carpeta del proyecto | Configuración compartida del equipo |
| 2 (baja) | `%APPDATA%\T-SQL Formatter\settings.json` | Configuración personal predeterminada |

## Solución de problemas

### El menú no aparece

1. Cerrar completamente SSMS
2. Limpiar la caché de SSMS
   ```powershell
   Remove-Item "$env:LocalAppData\Microsoft\SSMS\22.0*\ComponentModelCache\*" -Recurse -Force
   ```
3. Reiniciar SSMS

### Consultar el registro

Los archivos de registro se generan en la siguiente ubicación:
```
%APPDATA%\T-SQL Formatter\logs\
```

## Desarrollo

### Compilación

```powershell
# Compilación completa
dotnet build -c Release

# Ejecutar pruebas
dotnet test
```

### Estructura del proyecto

```
tsql-formatter/
├── src/
│   ├── Core/              # Lógica de formato
│   │   ├── Formateador.cs
│   │   ├── Parser/        # Envoltorio de ScriptDom
│   │   └── Rules/         # Reglas de formato
│   └── Plugin/            # Plugin de SSMS
│       ├── Commands/      # Manejadores de comandos
│       ├── Views/         # Ventana de configuración WPF
│       └── ViewModels/    # ViewModel MVVM
├── scripts/               # Scripts
│   ├── install-ssms.ps1   # Instalación
│   └── uninstall-ssms.ps1 # Desinstalación
└── tests/                 # Pruebas unitarias
```

### Tecnologías

- **Analizador SQL**: Microsoft.SqlServer.TransactSql.ScriptDom
- **Framework UI**: WPF
- **Archivo de configuración**: JSON (Newtonsoft.Json)

## Licencia

MIT License

## Contribuciones

Reporte errores o solicite funcionalidades mediante Issues.
