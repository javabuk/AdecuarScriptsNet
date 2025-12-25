# Guía de Uso - SqlEncodingFixer

## Descripción

SqlEncodingFixer es una aplicación de consola .NET 7 que detecta y corrige automáticamente:
- **Encoding de archivos**: Convierte cualquier encoding a UTF-8
- **Retorno de carro**: Convierte CRLF (Windows) a LF (Unix/Linux) o vice versa

## Requisitos del Sistema

- Windows con x64 (procesador de 64 bits)
- NO requiere instalación de .NET (el ejecutable incluye todo)
- Permisos de lectura/escritura en los directorios con archivos

## Instalación

1. Descargar el archivo `SqlEncodingFixer.ConsoleApp.exe`
2. Copiar a cualquier carpeta del sistema (ej: `C:\Herramientas\`)
3. ¡Listo para usar!

## Uso Básico

### Sintaxis General

```bash
SqlEncodingFixer.exe <directorio> [opciones]
```

### Parámetros

| Parámetro | Tipo | Obligatorio | Por Defecto | Descripción |
|-----------|------|-------------|-------------|-------------|
| `<directorio>` | Ruta | ✓ Sí | - | Directorio que contiene los archivos a procesar |
| `--ext=<ext>` | Extensión | No | sql | Extensión de archivo a procesar (sin punto) |
| `--lineending=<tipo>` | LF\|CRLF | No | LF | Tipo de retorno de carro objetivo |
| `--backup=<ruta>` | Ruta | No | `<dir>/Backups` | Directorio para copias de seguridad |
| `--dryrun` | Flag | No | - | Simular ejecución sin hacer cambios |

### Ejemplos

#### Ejemplo 1: Procesar archivos SQL con valores por defecto

```bash
SqlEncodingFixer.exe "C:\MisSQL"
```

**Resultado esperado:**
- Busca todos los archivos `.sql`
- Convierte encoding a UTF-8
- Convierte retorno de carro a LF
- Crea respaldo en `C:\MisSQL\Backups\`

#### Ejemplo 2: Procesar archivos C# con CRLF

```bash
SqlEncodingFixer.exe "C:\MiProyecto\src" --ext=cs --lineending=CRLF
```

**Resultado esperado:**
- Busca archivos `.cs`
- Convierte a UTF-8 y CRLF
- Genera reporte en `C:\MiProyecto\src\`

#### Ejemplo 3: Especificar directorio de backup personalizado

```bash
SqlEncodingFixer.exe "C:\MisSQL" --backup="D:\Backups\SQL"
```

#### Ejemplo 4: Simulación (sin hacer cambios)

```bash
SqlEncodingFixer.exe "C:\MisSQL" --dryrun
```

#### Ejemplo 5: Procesar archivos con subdirectorios

```bash
SqlEncodingFixer.exe "C:\MisProyecto" --ext=sql
```

El programa escaneará recursivamente todos los subdirectorios.

## Flujo de Ejecución

```
1. Parsear argumentos
     ↓
2. Validar directorio
     ↓
3. Escanear archivos
     ↓
4. Detectar encoding y retorno de carro
     ↓
5. Listar resultados por consola
     ↓
6. Preguntar confirmación (¿Deseas proceder?)
     ↓
7. Si SÍ:
    - Crear backup
    - Actualizar archivos
    - Generar reporte MD
    - Mostrar resumen
     ↓
8. Generar log de trazabilidad
```

## Salida de la Consola

### Ejemplo de análisis:

```
═══════════════════════════════════════════════════════════════
ANÁLISIS DE ARCHIVOS - 5 archivos encontrados
═══════════════════════════════════════════════════════════════
✓ script1.sql                                    [UTF-8        ] [LF  ]
✗ script2.sql                                    [Windows-1252 ] [CRLF] (Requiere actualización)
✓ script3.sql                                    [UTF-8        ] [LF  ]
✗ script4.sql                                    [ANSI         ] [LF  ] (Requiere actualización)
✓ script5.sql                                    [UTF-8        ] [LF  ]

Resumen: 3/5 archivos correctos, 2 requieren actualización

¿Deseas proceder con la actualización de los archivos? (S/N):
```

### Ejemplo de actualización completada:

```
═══════════════════════════════════════════════════════════════
ACTUALIZACIÓN COMPLETADA
═══════════════════════════════════════════════════════════════
Archivos procesados: 2
Copia de seguridad: C:\MisSQL\Backups\Backup_20251225_183045
Reporte generado: C:\MisSQL\SqlEncodingFixer_Report.md
```

## Archivos Generados

### 1. Carpeta de Backup

**Ubicación:** `{directorio}/Backups/Backup_{timestamp}/`

Contiene copias exactas de los archivos originales antes de la modificación.

### 2. Reporte Markdown

**Ubicación:** `{directorio}/SqlEncodingFixer_Report.md`

Documento con:
- Fecha y hora de ejecución
- Configuración utilizada
- Resumen de cambios
- Tabla detallada de archivos procesados

**Ejemplo:**

```markdown
# Informe de Corrección de Encoding y Retorno de Carro

**Fecha de ejecución:** 2025-12-25 18:30:45

**Configuración:**
- Encoding objetivo: UTF-8
- Retorno de carro objetivo: LF

## Resumen
- Total de archivos procesados: 5
- Archivos corregidos: 2
- Archivos sin cambios necesarios: 3

## Detalles de Archivos Procesados

| Archivo | Encoding Anterior | Retorno Carro Anterior | Estado |
|---------|-------------------|------------------------|--------|
| script1.sql | UTF-8 | LF | ✓ Sin cambios |
| script2.sql | Windows-1252 | CRLF | ✓ Corregido |
| script3.sql | UTF-8 | LF | ✓ Sin cambios |
```

### 3. Archivo de Log

**Ubicación:** `{appdir}/Logs/SqlEncodingFixer.log`

Registro detallado de:
- Inicio/cierre de la aplicación
- Cada archivo procesado
- Errores ocurridos
- Cambios realizados

**Configurable en:** `appsettings.json`

```json
{
  "LogFilePath": "Logs/SqlEncodingFixer.log"
}
```

## Configuración

El archivo `appsettings.json` permite personalizar el comportamiento:

```json
{
  "LogFilePath": "Logs/SqlEncodingFixer.log",
  "BackupDirectory": "Backups",
  "DefaultFileExtension": "sql",
  "DefaultLineEnding": "LF"
}
```

## Casos de Uso Comunes

### Caso 1: Migración de SQL desde Windows a Linux

```bash
SqlEncodingFixer.exe "C:\SQLMigration" --ext=sql --lineending=LF
```

Convierte todos los .sql a UTF-8 y LF para compatibilidad con Linux.

### Caso 2: Estandarizar código C#

```bash
SqlEncodingFixer.exe "C:\MiProyecto\src" --ext=cs --lineending=LF
```

Normaliza todos los archivos C# al estándar Unix.

### Caso 3: Limpiar archivos de configuración

```bash
SqlEncodingFixer.exe "C:\Config" --ext=config --ext=json
```

Procesa archivos .config y .json.

### Caso 4: Revisar sin hacer cambios (Pre-flight check)

```bash
SqlEncodingFixer.exe "C:\ProyectoGrande" --dryrun
```

Ver qué se modificaría sin hacer cambios reales.

## Resolución de Problemas

### Problema: "El directorio no existe"

**Solución:** Verificar que la ruta sea correcta y accesible

```bash
# Incorrecto
SqlEncodingFixer.exe C:\MisSQL

# Correcto (con comillas si hay espacios)
SqlEncodingFixer.exe "C:\Mis SQL"
```

### Problema: "Acceso denegado"

**Causa:** Permisos insuficientes

**Solución:**
1. Ejecutar como Administrador
2. Verificar permisos del directorio
3. Usar directorio alternativo

### Problema: "No se encontraron archivos"

**Causa:** No hay archivos con la extensión especificada

**Solución:**
```bash
# Revisar archivos disponibles
dir C:\MisSQL *.sql

# O especificar otra extensión
SqlEncodingFixer.exe "C:\MisSQL" --ext=txt
```

### Problema: "Encoding no reconocido"

**Solución:** Usar solo `--lineending=LF` o `--lineending=CRLF`

## Preguntas Frecuentes

**P: ¿Qué pasa si hay un error durante el procesamiento?**
R: El programa registra el error en el log, continúa con los siguientes archivos y muestra un resumen al final.

**P: ¿Puedo restaurar los archivos originales?**
R: Sí, los respaldos se guardan en la carpeta `Backups` con timestamp.

**P: ¿Es seguro ejecutarlo en directorios grandes?**
R: Sí, primero usa `--dryrun` para validar, luego ejecuta sin esa opción.

**P: ¿Puedo ejecutar el programa sin la consola?**
R: El programa requiere consola para mostrar el progreso e interactuar.

**P: ¿Cuánto espacio necesita en disco?**
R: Necesita espacio igual al tamaño de los archivos a procesar (para los backups).

## Soporte y Licencia

Para reportar problemas o sugerencias, contactar al equipo de desarrollo.

---

**Versión:** 1.0.0  
**Fecha:** 2025-12-25  
**Compatibilidad:** Windows 7 SP1 o superior (x64)
