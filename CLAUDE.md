# T-SQL Formatter

Plugin de T-SQL Formatter para SSMS 22

## Comandos

```bash
# Compilar
dotnet build -c Release

# Pruebas
dotnet test

# Instalar en SSMS (requiere permisos de administrador)
powershell -ExecutionPolicy Bypass -File scripts/install-ssms.ps1
```

## Convenciones de código

- Seguir las convenciones de código de C#
- Responder en español

## Archivos importantes

| Archivo | Descripción |
|---------|-------------|
| `src/Core/Formateador.cs` | Formateador principal |
| `src/Core/ConfiguracionFormateador.cs` | Configuración de formato |
| `src/Core/Rules/VisitanteFormateado.cs` | Implementación de reglas de formato |
| `src/Plugin/PaqueteTSqlFormateador.cs` | Plugin de SSMS |
| `docs/TODO.md` | Lista de tareas de desarrollo |
| `docs/SPECIFICATION.md` | Especificación de diseño detallada (reglas de formato, arquitectura, etc.) |
