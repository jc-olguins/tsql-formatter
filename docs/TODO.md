# Lista de tareas de T-SQL Formatter

Estado de implementación del plugin T-SQL Formatter para SSMS 22.

## Fase 1: MVP (Versión inicial)

### Plugin de SSMS

- [x] Registro del plugin (VSPackage)
- [x] Elementos del menú de Herramientas
- [x] Obtención del editor de texto activo
- [x] Ventana de configuración (WPF)
- [x] Integración con las opciones de SSMS
- [x] Registro de errores

### Motor de formato

- [x] Análisis con ScriptDom
- [x] Conversión de palabras clave a mayúsculas
- [x] Saltos de línea por cláusula (SELECT/FROM/WHERE/JOIN/ORDER BY)
- [x] Sangría básica (tabulación)
- [x] Espacios alrededor de operadores
- [x] Posición de comas al inicio de línea
- [x] Formato de cláusula JOIN (ON sangrado)
- [x] Formato de sentencia CASE
- [x] Conservación de comentarios

### Configuración

- [x] Lectura/escritura de archivo de configuración JSON
- [x] Configuración del equipo basada en proyecto (`.sqlformatter.json`)
- [x] Configuración personal (`%APPDATA%\T-SQL Formatter\settings.json`)
- [x] Función de presets

## Fase 2: Mejoras

### Funciones de Linter

- [ ] Detección de columnas no calificadas
- [ ] Adición automática de calificadores de tabla
- [ ] Integración de esquema a través de conexión a SSMS

### Mejoras de usabilidad

- [ ] Personalización de teclas de acceso rápido
- [ ] Distinción entre formato de selección/documento completo
- [ ] Vista previa antes de aplicar

### Compatibilidad

- [ ] Verificación con SSMS 19/20
- [ ] Compatibilidad con modos de alto contraste

## Estado de pruebas

| Módulo | Cobertura | Estado |
|--------|-----------|--------|
| Formateador | ~80% | ✅ |
| Analizador | ~90% | ✅ |
| Generador de scripts | ~70% | ✅ |
| Plugin | No probado | ⚠️ |

## Problemas conocidos

- Posibilidad de pérdida de formato en SQL con comentarios anidados
- Posibles inconsistencias de espaciado en subconsultas complejas

## Historial de versiones

| Versión | Fecha | Contenido |
|---------|-------|-----------|
| 1.0.0 | TBD | Versión inicial |
