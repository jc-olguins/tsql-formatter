# Script de desinstalación de T-SQL Formatter para SSMS 22
# Ejecutar como Administrador

$ErrorActionPreference = "Stop"

# Verificar si se ejecuta como Administrador
$currentPrincipal = New-Object Security.Principal.WindowsPrincipal([Security.Principal.WindowsIdentity]::GetCurrent())
if (-not $currentPrincipal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    Write-Host "Error: Ejecute este script como Administrador" -ForegroundColor Red
    exit 1
}

# Definir posibles rutas
$SSMSPaths = @(
    "C:\Program Files\Microsoft SQL Server Management Studio 22\Common7\IDE\Extensions\TSqlFormatter",
    "C:\Program Files\Microsoft SQL Server Management Studio 22\Release\Common7\IDE\Extensions\TSqlFormatter"
)

$Removed = $false

foreach ($TargetDir in $SSMSPaths) {
    if (Test-Path $TargetDir) {
        Write-Host "Eliminando T-SQL Formatter de: $TargetDir" -ForegroundColor Yellow
        Remove-Item -Path $TargetDir -Recurse -Force
        Write-Host "¡Eliminado correctamente!" -ForegroundColor Green
        $Removed = $true
    }
}

if (-not $Removed) {
    Write-Host "T-SQL Formatter no está instalado" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "Reinicie SSMS para completar la desinstalación" -ForegroundColor Cyan
