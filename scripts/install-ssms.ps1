# Script de instalación de T-SQL Formatter para SSMS 22
# Ejecutar como Administrador

$ErrorActionPreference = "Stop"

# Definir rutas
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$ProjectRoot = Split-Path -Parent $ScriptDir
$SourceDir = Join-Path $ProjectRoot "src\Plugin\bin\Release\net48"
$PluginSrcDir = Join-Path $ProjectRoot "src\Plugin"
$SSMSExtensionsDir = "C:\Program Files\Microsoft SQL Server Management Studio 22\Common7\IDE\Extensions"
$TargetDir = Join-Path $SSMSExtensionsDir "TSqlFormatter"

# Verificar si se ejecuta como Administrador
$currentPrincipal = New-Object Security.Principal.WindowsPrincipal([Security.Principal.WindowsIdentity]::GetCurrent())
if (-not $currentPrincipal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    Write-Host "Error: Ejecute este script como Administrador" -ForegroundColor Red
    exit 1
}

# Verificar si existe el directorio de extensiones de SSMS
if (-not (Test-Path $SSMSExtensionsDir)) {
    # Try alternate path
    $SSMSExtensionsDir = "C:\Program Files\Microsoft SQL Server Management Studio 22\Release\Common7\IDE\Extensions"
    if (-not (Test-Path $SSMSExtensionsDir)) {
        Write-Host "Error: No se encontró la instalación de SSMS 22" -ForegroundColor Red
        Write-Host "Verifique que SSMS 22 esté instalado y que la ruta sea correcta" -ForegroundColor Yellow
        exit 1
    }
    $TargetDir = Join-Path $SSMSExtensionsDir "TSqlFormatter"
}

# Verificar si existe el directorio de origen
if (-not (Test-Path $SourceDir)) {
    Write-Host "Error: No se encontró la salida de compilación en $SourceDir" -ForegroundColor Red
    Write-Host "Compile el proyecto primero: dotnet build src/Plugin/TSqlFormatter.Extension.csproj -c Release" -ForegroundColor Yellow
    exit 1
}

Write-Host "Instalando T-SQL Formatter en SSMS 22..." -ForegroundColor Green
Write-Host "Origen: $SourceDir" -ForegroundColor Cyan
Write-Host "Destino: $TargetDir" -ForegroundColor Cyan

# Eliminar instalación existente si la hay
if (Test-Path $TargetDir) {
    Write-Host "Eliminando instalación existente..." -ForegroundColor Yellow
    Remove-Item -Path $TargetDir -Recurse -Force
}

# Crear directorio de destino
New-Item -ItemType Directory -Path $TargetDir -Force | Out-Null

# Copiar archivos requeridos desde la salida de compilación
$RequiredFiles = @(
    "TSqlFormatter.Extension.dll",
    "TSqlFormatter.Core.dll",
    "Microsoft.SqlServer.TransactSql.ScriptDom.dll",
    "Newtonsoft.Json.dll"
)

foreach ($file in $RequiredFiles) {
    $sourcePath = Join-Path $SourceDir $file
    if (Test-Path $sourcePath) {
        Write-Host "  Copiando $file..." -ForegroundColor Gray
        Copy-Item -Path $sourcePath -Destination $TargetDir -Force
    } else {
        Write-Host "  Advertencia: $file no encontrado" -ForegroundColor Yellow
    }
}

# Copiar pkgdef desde el directorio de origen
$pkgdefSource = Join-Path $PluginSrcDir "TSqlFormatter.Extension.pkgdef"
if (Test-Path $pkgdefSource) {
    Write-Host "  Copiando TSqlFormatter.Extension.pkgdef..." -ForegroundColor Gray
    Copy-Item -Path $pkgdefSource -Destination $TargetDir -Force
} else {
    Write-Host "  Advertencia: TSqlFormatter.Extension.pkgdef no encontrado" -ForegroundColor Yellow
}

# Crear extension.vsixmanifest en el directorio de destino
$manifestContent = @"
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
"@

$manifestPath = Join-Path $TargetDir "extension.vsixmanifest"
$manifestContent | Out-File -FilePath $manifestPath -Encoding UTF8

# Limpiar caché de extensiones de SSMS 22
Write-Host "Limpiando caché de extensiones de SSMS 22..." -ForegroundColor Yellow
$SSMSCacheDirs = Get-ChildItem "$env:LocalAppData\Microsoft\SSMS" -Directory -ErrorAction SilentlyContinue | Where-Object { $_.Name -like "22.0*" }
foreach ($cacheDir in $SSMSCacheDirs) {
    $componentModelCache = Join-Path $cacheDir.FullName "ComponentModelCache"
    $extensionsCache = Join-Path $cacheDir.FullName "Extensions"

    if (Test-Path $componentModelCache) {
        Write-Host "  Limpiando ComponentModelCache..." -ForegroundColor Gray
        Remove-Item -Path "$componentModelCache\*" -Recurse -Force -ErrorAction SilentlyContinue
    }
    if (Test-Path $extensionsCache) {
        Write-Host "  Limpiando caché de extensiones..." -ForegroundColor Gray
        Remove-Item -Path "$extensionsCache\*" -Recurse -Force -ErrorAction SilentlyContinue
    }
}

Write-Host ""
Write-Host "¡Instalación completada!" -ForegroundColor Green
Write-Host ""
Write-Host "IMPORTANTE: Siga estos pasos:" -ForegroundColor Yellow
Write-Host "1. Cierre completamente todas las ventanas de SSMS" -ForegroundColor White
Write-Host "2. Espere unos segundos" -ForegroundColor White
Write-Host "3. Inicie SSMS 22" -ForegroundColor White
Write-Host "4. Busque 'Formatear T-SQL' en el menú Herramientas" -ForegroundColor White
Write-Host ""
Write-Host "Atajo: Ctrl+K" -ForegroundColor Cyan
