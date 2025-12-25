# SqlEncodingFixer

Una aplicación de consola .NET 7 que corrige el encoding y tipo de retorno de carro en archivos SQL (y otros tipos de archivos).

## Características

- ✅ Detecta y cambia encoding a UTF-8
- ✅ Detecta y cambia retorno de carro a LF (o CRLF si se especifica)
- ✅ Crea copias de seguridad automáticas
- ✅ Genera reportes en Markdown
- ✅ Sistema de logging configurable
- ✅ Validación interactiva antes de aplicar cambios
- ✅ Ejecutable único (self-contained) sin dependencias externas
- ✅ Tests unitarios e integración

## Requisitos

- .NET SDK 7.0.101 o superior (solo para compilar)
- Windows (el ejecutable incluido es para Windows x64)

## Instalación

### Opción 1: Usar el ejecutable precompilado

```bash
SqlEncodingFixer.exe C:\ruta\a\archivos [--ext=sql] [--lineending=LF] [--backup=C:\ruta\backup]
```

### Opción 2: Compilar desde el código fuente

```bash
# Clonar o descargar el repositorio
cd SqlEncodingFixer

# Restaurar dependencias
dotnet restore

# Compilar
dotnet build -c Release

# Generar ejecutable único (self-contained)
dotnet publish -c Release --self-contained --runtime win-x64
```

El ejecutable estará en: `SqlEncodingFixer.ConsoleApp\bin\Release\net7.0\win-x64\publish\SqlEncodingFixer.exe`

## Uso

### Sintaxis básica

```bash
SqlEncodingFixer.exe <directorio> [opciones]
```

### Parámetros

- `<directorio>` (obligatorio): Ruta del directorio que contiene los archivos a procesar
- `--ext=<extensión>` (opcional): Extensión de archivo a procesar (defecto: sql)
- `--lineending=<tipo>` (opcional): Tipo de retorno de carro objetivo: LF o CRLF (defecto: LF)
- `--backup=<ruta>` (opcional): Ruta donde guardar copias de seguridad
- `--dryrun` (opcional): Simular ejecución sin hacer cambios

### Ejemplos

```bash
# Procesar archivos .sql en un directorio
SqlEncodingFixer.exe "C:\MisSQL"

# Procesar archivos .cs con retorno de carro CRLF
SqlEncodingFixer.exe "C:\MiProyecto" --ext=cs --lineending=CRLF

# Especificar directorio de backup personalizado
SqlEncodingFixer.exe "C:\MisSQL" --backup="C:\MisBackups"

# Procesar archivos .sql en subdirectorios
SqlEncodingFixer.exe "C:\MisSQL" --ext=sql
```

## Configuración

El archivo `appsettings.json` permite personalizar:

```json
{
  "LogFilePath": "Logs/SqlEncodingFixer.log",
  "BackupDirectory": "Backups",
  "DefaultFileExtension": "sql",
  "DefaultLineEnding": "LF"
}
```

### Propiedades de configuración

- **LogFilePath**: Ruta del archivo de log (se crea automáticamente si no existe)
- **BackupDirectory**: Directorio por defecto para copias de seguridad
- **DefaultFileExtension**: Extensión de archivo por defecto
- **DefaultLineEnding**: Tipo de retorno de carro por defecto (LF o CRLF)

## Flujo de ejecución

1. **Análisis**: Escanea el directorio y detecta encoding y retorno de carro de cada archivo
2. **Validación**: Lista los archivos que necesitan actualización
3. **Confirmación**: Pregunta al usuario si desea proceder
4. **Backup**: Crea copias de seguridad de los archivos originales
5. **Procesamiento**: Actualiza encoding a UTF-8 y retorno de carro al especificado
6. **Reporte**: Genera un informe en Markdown con los cambios realizados

## Logs

Todos los eventos se registran en el archivo de log especificado en `appsettings.json` con:
- Timestamp
- Nivel (INFO, WARNING, ERROR, DEBUG)
- Mensaje

Ejemplo:
```
[2025-12-25 10:30:45.123] [INFO] === Iniciando SqlEncodingFixer ===
[2025-12-25 10:30:45.150] [INFO] Directorio: C:\MisSQL
[2025-12-25 10:30:45.200] [INFO] Analizando archivos...
```

## Testing

### Ejecutar tests unitarios

```bash
dotnet test SqlEncodingFixer.Tests --verbosity normal
```

### Ejecutar tests de integración

```bash
dotnet test SqlEncodingFixer.IntegrationTests --verbosity normal
```

### Ejecutar todos los tests

```bash
dotnet test
```

## Detectando Encoding

La aplicación detecta automáticamente:
- **UTF-8 con BOM** (EF BB BF)
- **UTF-16 LE** (FF FE)
- **UTF-16 BE** (FE FF)
- **UTF-32** (00 00 FE FF / FF FE 00 00)
- **ASCII/Windows-1252**: Por análisis de contenido

## Detectando Retorno de Carro

- **CRLF** (Carriage Return + Line Feed): Windows
- **LF** (Line Feed): Unix/Linux/macOS
- **CR** (Carriage Return): Mac clásico (raro)

## Seguridad y Cumplimiento

- ✅ Ejecutable único sin dependencias externas
- ✅ No requiere instalación de librerías adicionales
- ✅ Compatible con escáneres de seguridad (CrowdStrike compatible)
- ✅ Código fuente abierto y auditable
- ✅ Logging completo de todas las operaciones

## Estructura del Proyecto

```
SqlEncodingFixer/
├── SqlEncodingFixer.ConsoleApp/      # Aplicación principal
│   ├── Models/                        # Modelos de datos
│   ├── Services/                      # Servicios de negocio
│   ├── Program.cs                     # Punto de entrada
│   ├── appsettings.json              # Configuración
│   └── SqlEncodingFixer.ConsoleApp.csproj
├── SqlEncodingFixer.Tests/            # Tests unitarios
├── SqlEncodingFixer.IntegrationTests/ # Tests de integración
├── SqlEncodingFixer.sln              # Solución de Visual Studio
└── .gitignore                        # Configuración de Git
```

## Limitaciones Conocidas

- Solo procesa archivos de texto (detecta por extensión)
- No modifica archivos binarios
- En Windows, la ruta puede incluir espacios (usar comillas)

## Licencia

Desarrollado como herramienta de utilidad interna.

## Soporte

Para reportar issues o sugerencias, contactar al equipo de desarrollo.

## Changelog

### v1.0.0 (2025-12-25)
- Versión inicial
- Detección de encoding y retorno de carro
- Conversión a UTF-8 y LF
- Sistema de backup y logging
- Generación de reportes
- Tests unitarios e integración
