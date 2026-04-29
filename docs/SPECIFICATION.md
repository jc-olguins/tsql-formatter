# Especificación de diseño de T-SQL Formatter

Plugin de T-SQL Formatter para SSMS 22

## Descripción general del proyecto

| Elemento | Detalle |
|----------|---------|
| Nombre del plugin | T-SQL Formatter |
| SSMS objetivo | 22 |
| Lenguaje de desarrollo | C# |
| UI | WPF |
| Licencia | MIT |
| Distribución | Distribución interna → GitHub Releases |

## Tecnologías

- **Analizador SQL**: Microsoft.SqlServer.TransactSql.ScriptDom (NuGet: Microsoft.SqlServer.DacFx)
- **Framework UI**: WPF
- **Formato de archivo de configuración**: JSON

## Reglas de formato

### Reglas básicas

| Elemento | Configuración |
|----------|---------------|
| Sangría | Tabulación |
| Palabras clave | Mayúsculas (SELECT, FROM, WHERE, etc.) |
| Posición de comas | Al inicio de línea |
| Saltos de línea | Por cláusula (SELECT, FROM, WHERE, JOIN, ORDER BY, etc.) |
| Espacios alrededor de operadores | Sí (`=`, `<>`, `AND`, `OR`, etc.) |
| Espacios dentro de paréntesis | No `ISNULL(column, 0)` |
| Palabra clave AS | Forzada (los alias siempre llevan AS) |
| Líneas en blanco | No se insertan entre cláusulas |

### Cláusula JOIN

- Se coloca en una línea independiente
- La cláusula ON se indenta

### Subconsultas

- Las subconsultas tienen mayor nivel de sangría

### Cláusula ORDER BY

- Se coloca en una línea independiente
- ASC/DESC es opcional (ASC es el valor predeterminado)

### Sentencia CASE

```sql
CASE
    WHEN condition1 THEN result1
    WHEN condition2 THEN result2
    ELSE default_result
END
```

### Comentarios

- Se conserva la posición de los comentarios existentes
- El formato dentro de los comentarios se mantiene tal cual

### Manejo de errores

- El SQL con errores de sintaxis no se formatea

## Ejemplo de formato

### Antes

```sql
select id,name,created_at from users u inner join orders o on u.id=o.user_id where u.status='active' and o.amount>100
```

### Después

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

## Especificaciones funcionales

### Tecla de acceso rápido

- Sin configurar actualmente (para evitar conflictos con SSMS)
- En el futuro, los usuarios podrán personalizarla desde la ventana de configuración

### Ámbito de aplicación

- Predeterminado: documento completo
- Se puede cambiar a solo la selección mediante configuración

### Ventana de configuración

- Implementada en WPF
- Permite personalizar todas las reglas de formato

### Función de presets

- Permite guardar y cambiar entre múltiples estilos de formato

### Ubicación del archivo de configuración (método híbrido)

| Prioridad | Ubicación | Uso |
|-----------|-----------|-----|
| 1 (alta) | `.sqlformatter.json` en la carpeta del proyecto | Configuración compartida del equipo |
| 2 (baja) | `%APPDATA%\T-SQL Formatter\settings.json` | Configuración personal predeterminada |

Si existe una configuración de proyecto, tiene prioridad; de lo contrario, se usa la configuración personal.

## Fases de desarrollo

### Fase 1 (versión inicial)

- Función de formato
- Ventana de configuración
- Función de presets
- Soporte de tecla de acceso rápido

### Fase 2 (expansiones futuras)

- Función de Linter
  - Adición automática de calificadores de tabla (`id` → `u.id`)
  - Obtención de esquema mediante la información de conexión de SSMS
- Otras funciones de análisis estático (por definir)

## Sentencias SQL compatibles

- SELECT
- INSERT
- UPDATE
- DELETE
- CREATE / ALTER TABLE
- Procedimientos almacenados
- Todas las demás sintaxis T-SQL

## Arquitectura

```text
T-SQL Formatter/
├── src/
│   ├── Core/              # Lógica de formato
│   │   ├── Formateador.cs
│   │   ├── Rules/         # Reglas de formato individuales
│   │   └── Parser/        # Envoltorio de ScriptDom
│   ├── UI/                # Ventana de configuración WPF
│   │   ├── VentanaConfiguracion.xaml
│   │   └── ViewModels/
│   ├── Settings/          # Gestión de configuración
│   │   ├── GestorConfiguracion.cs
│   │   └── Presets/
│   └── Plugin/            # Integración con SSMS
│       └── PaqueteTSqlFormateador.cs
├── tests/                 # Pruebas unitarias
├── scripts/               # Scripts de instalación
└── docs/                  # Documentación
```

## Pruebas

- Crear pruebas unitarias para cada regla de formato
- Cubrir casos de prueba para patrones SQL complejos
