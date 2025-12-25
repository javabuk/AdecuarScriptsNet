# Instrucciones de Distribución - SqlEncodingFixer

## Archivos a Distribuir

### 1. Ejecutable Principal

**Ubicación en proyecto:**
```
SqlEncodingFixer.ConsoleApp\bin\Release\net7.0\win-x64\publish\SqlEncodingFixer.ConsoleApp.exe
```

**Características:**
- Tamaño: ~76 MB
- Self-contained (no requiere .NET instalado)
- Compatible: Windows 7 SP1 o superior (x64)

### 2. Archivo de Configuración

**Archivo:**
```
appsettings.json
```

**Contenido recomendado:**
```json
{
  "LogFilePath": "Logs/SqlEncodingFixer.log",
  "BackupDirectory": "Backups",
  "DefaultFileExtension": "sql",
  "DefaultLineEnding": "LF"
}
```

**Copiar a:** Mismo directorio que el EXE

### 3. Documentación

- `README.md`: Descripción general del proyecto
- `GUIA_USUARIO.md`: Manual de usuario
- `DOCUMENTACION_TECNICA.md`: Documentación técnica
- `CAMBIOS.md`: Registro de versiones

## Estructura de Distribución

```
SqlEncodingFixer/
├── SqlEncodingFixer.ConsoleApp.exe    (Ejecutable principal)
├── appsettings.json                   (Configuración)
├── README.md                          (Descripción general)
├── GUIA_USUARIO.md                    (Manual de usuario)
├── DOCUMENTACION_TECNICA.md           (Documentación técnica)
└── CAMBIOS.md                         (Release notes)
```

## Proceso de Instalación para Usuarios

### Opción 1: Instalación Manual Simple

1. **Descargar el paquete SqlEncodingFixer.zip**

2. **Extraer en carpeta deseada**
   ```
   C:\Herramientas\SqlEncodingFixer\
   ```

3. **Verificar archivos:**
   - SqlEncodingFixer.ConsoleApp.exe (74 MB)
   - appsettings.json
   - README.md

4. **Ejecutar:**
   ```cmd
   cd C:\Herramientas\SqlEncodingFixer
   SqlEncodingFixer.ConsoleApp.exe "C:\MisSQL"
   ```

### Opción 2: Agregar a PATH de Windows

1. **Extraer a carpeta permanente:**
   ```
   C:\Programas\SqlEncodingFixer\
   ```

2. **Agregar a PATH:**
   - Abrir "Variables de entorno"
   - Sistema → Variables de entorno avanzadas
   - Path → Editar
   - Agregar: `C:\Programas\SqlEncodingFixer`
   - Aceptar

3. **Ejecutar desde cualquier lugar:**
   ```cmd
   SqlEncodingFixer.ConsoleApp.exe "C:\MisSQL"
   ```

### Opción 3: Crear Acceso Directo

1. **Click derecho en SqlEncodingFixer.ConsoleApp.exe**
2. **"Enviar a" → Escritorio (crear acceso directo)**
3. **Click en acceso directo para ejecutar**

## Verificación de Instalación

Para verificar que la instalación es correcta:

```cmd
# Debería mostrar información de uso
SqlEncodingFixer.ConsoleApp.exe

# Debería analizar un directorio
SqlEncodingFixer.ConsoleApp.exe "C:\MisSQL" --dryrun
```

## Actualización a Nuevas Versiones

### De v1.0 a versiones posteriores

1. **Hacer backup de appsettings.json personalizado** (si lo modificaste)

2. **Reemplazar SqlEncodingFixer.ConsoleApp.exe**

3. **Restaurar appsettings.json** si fue modificado

4. **Verificar funcionamiento:**
   ```cmd
   SqlEncodingFixer.ConsoleApp.exe "C:\Test" --dryrun
   ```

## Requisitos del Sistema

| Requisito | Mínimo | Recomendado |
|-----------|--------|------------|
| **SO** | Windows 7 SP1 x64 | Windows 10/11 x64 |
| **Procesador** | x64 | Dual-core |
| **RAM** | 512 MB | 2 GB |
| **Disco** | 100 MB | 1 GB |
| **.NET Runtime** | Incluido | Incluido |

## Integración con CI/CD

### GitHub Actions

```yaml
name: Run SqlEncodingFixer

on: [push]

jobs:
  fix-encoding:
    runs-on: windows-latest
    steps:
      - uses: actions/checkout@v2
      
      - name: Download SqlEncodingFixer
        run: |
          wget https://releases.example.com/SqlEncodingFixer.zip
          Expand-Archive SqlEncodingFixer.zip -DestinationPath .
      
      - name: Run SqlEncodingFixer
        run: |
          .\SqlEncodingFixer.ConsoleApp.exe ".\scripts" --ext=sql --lineending=LF
      
      - name: Commit changes
        run: |
          git config --local user.email "action@github.com"
          git config --local user.name "GitHub Action"
          git add .
          git commit -m "Fix encoding and line endings"
          git push
```

### Azure Pipelines

```yaml
trigger:
  - main

pool:
  vmImage: 'windows-latest'

steps:
  - task: PowerShell@2
    inputs:
      targetType: 'inline'
      script: |
        Invoke-WebRequest -Uri "https://releases.example.com/SqlEncodingFixer.zip" -OutFile "SqlEncodingFixer.zip"
        Expand-Archive -Path "SqlEncodingFixer.zip" -DestinationPath "."
        .\SqlEncodingFixer.ConsoleApp.exe "$(Build.SourcesDirectory)\scripts" --ext=sql
```

### Jenkins

```groovy
pipeline {
    agent any
    
    stages {
        stage('Download') {
            steps {
                sh 'wget https://releases.example.com/SqlEncodingFixer.exe'
            }
        }
        
        stage('Fix Encoding') {
            steps {
                bat '"./SqlEncodingFixer.ConsoleApp.exe" "%WORKSPACE%\\scripts" --ext=sql'
            }
        }
        
        stage('Commit') {
            steps {
                bat '''
                    git config --global user.email "jenkins@company.com"
                    git config --global user.name "Jenkins"
                    git add .
                    git commit -m "Fix encoding [skip ci]"
                    git push
                '''
            }
        }
    }
}
```

## Desinstalación

Para desinstalar SqlEncodingFixer:

1. **Eliminar carpeta de instalación**
   ```cmd
   rmdir /s /q C:\Herramientas\SqlEncodingFixer
   ```

2. **Eliminar acceso directo del escritorio** (si existe)

3. **Eliminar de PATH** (si fue agregado)

4. **Limpiar logs** (opcional):
   ```cmd
   rmdir /s /q "C:\Ruta\Original\Logs"
   ```

## Troubleshooting

### Problema: "No es una aplicación Win32 válida"

**Causa:** Versión incompleta o corrupta

**Solución:** 
- Descargar nuevamente
- Verificar integridad del archivo
- Verificar que sea la versión x64

### Problema: "El sistema no puede encontrar la ruta especificada"

**Causa:** Ruta inválida o espacios sin comillas

**Solución:**
```cmd
# Incorrecto
SqlEncodingFixer.ConsoleApp.exe C:\Mis SQL

# Correcto
SqlEncodingFixer.ConsoleApp.exe "C:\Mis SQL"
```

### Problema: "Acceso denegado"

**Causa:** Permisos insuficientes o archivos bloqueados

**Solución:**
1. Ejecutar como Administrador
2. Desbloquear ejecutable (click derecho → Propiedades → Desbloquear)
3. Verificar permisos del directorio de trabajo

### Problema: "Se necesita .NET para ejecutar"

**Causa:** Falta version de .NET Runtime

**Solución:**
- Descargar SqlEncodingFixer.ConsoleApp.exe versión self-contained
- Verificar que sea v1.0+

## Versiones Disponibles

### v1.0.0 (Actual)
- ✅ Producción
- ✅ Self-contained
- ✅ Windows x64

### Versiones Futuras
- v1.1.0: Más encodings, hashes de integridad
- v2.0.0: Multiplataforma (Linux, macOS)

## Feedback y Soporte

Para reportar bugs o sugerencias:

1. **Crear issue** en el repositorio
2. **Incluir:**
   - Versión de SqlEncodingFixer
   - Sistema operativo
   - Pasos para reproducir
   - Archivo de log

## Release Notes

Ver `CAMBIOS.md` para detalles de cada versión.

---

**Última actualización:** 2025-12-25
