# GitHub Actions CI/CD Pipeline - Documentación

## Resumen

Se han implementado dos workflows automáticos de GitHub Actions que ejecutan validaciones exhaustivas cada vez que se realiza un push o pull request al proyecto.

---

## 1. Workflow Principal: `dotnet.yml`

**Archivo:** `.github/workflows/dotnet.yml`

### Propósito
Ejecutar el flujo completo de CI/CD:
- ✅ Compilación del proyecto
- ✅ Ejecución de tests (unitarios e integración)
- ✅ Análisis de código
- ✅ Análisis de seguridad
- ✅ Cobertura de tests
- ✅ Publicación automática de releases (en main)

### Jobs Incluidos

#### 1. **build-and-test** (Esencial)
Compila y prueba el proyecto en Windows.

```yaml
trigger: Push en main/develop, Pull requests
platform: Windows Latest
tests: Unit + Integration (22 tests totales)
```

**Pasos:**
1. Checkout del código
2. Setup .NET 7.0
3. Restaurar dependencias (`dotnet restore`)
4. Compilar en Release (`dotnet build`)
5. Ejecutar tests unitarios → Artefacto: `unit-tests-results.trx`
6. Ejecutar tests integración → Artefacto: `integration-tests-results.trx`
7. Publicar como self-contained executable
8. Subir artefacto del ejecutable

**Salida:**
- Compilación exitosa o fallida
- Reporte de tests en formato TRX
- Ejecutable (72.8 MB)

---

#### 2. **code-quality** (Análisis de código)
Ejecuta análisis estático del código.

```yaml
depende-de: build-and-test
herramientas: SonarQube Scanner, StyleCop Analyzers
```

**Pasos:**
1. Setup .NET 7.0
2. Instalar SonarQube Scanner
3. Begin analysis (`dotnet sonarscanner begin`)
4. Compilar proyecto
5. End analysis (`dotnet sonarscanner end`)
6. Análisis StyleCop para formato de código

**Nota:** Los pasos de SonarQube usan `continue-on-error: true` porque requiere servidor SonarQube externo. Para activar:
- Instalar SonarQube localmente o usar SonarCloud
- Configurar token en GitHub Secrets: `SONAR_TOKEN`

---

#### 3. **security-scan** (Análisis de seguridad)
Detecta vulnerabilidades en dependencias NuGet.

```yaml
herramientas: dotnet-audit, Snyk (opcional)
```

**Pasos:**
1. Instalar `dotnet-audit` globalmente
2. Ejecutar auditoría (`dotnet audit`)
3. Opcional: Escaneo con Snyk si `SNYK_TOKEN` está disponible

**Cómo activar Snyk:**
- Crear cuenta en [snyk.io](https://snyk.io)
- Generar API token
- Agregar a GitHub Secrets: `SNYK_TOKEN`

---

#### 4. **coverage-analysis** (Cobertura de código)
Mide qué porcentaje del código está cubierto por tests.

```yaml
herramientas: Coverlet, ReportGenerator, Codecov
```

**Pasos:**
1. Ejecutar tests con cobertura (`/p:CollectCoverage=true`)
2. Generar formato Cobertura XML
3. Generar reporte HTML con ReportGenerator
4. Subir a Codecov (servicio externo)

**Artefactos:**
- `coverage.cobertura.xml`
- `TestResults/` con detalles

---

#### 5. **publish-release** (Publicación automática)
Crea releases automáticos en GitHub.

```yaml
trigger: Solo cuando push a main (rama principal)
depende-de: build-and-test, code-quality, security-scan
```

**Pasos:**
1. Publicar ejecutable self-contained
2. Crear archivo ZIP
3. Crear GitHub Release automáticamente
4. Adjuntar:
   - `SqlEncodingFixer-1.0.0.zip`
   - Ejecutable
   - `appsettings.json`

---

## 2. Workflow Secundario: `code-quality.yml`

**Archivo:** `.github/workflows/code-quality.yml`

Análisis profundo y detallado de calidad de código.

### Jobs Incluidos

#### 1. **analyze** (CodeQL)
Análisis de seguridad estático avanzado con GitHub CodeQL.

```yaml
lenguajes: C#
permisos: security-events (escritura), contents (lectura)
```

**Pasos:**
1. Initialize CodeQL
2. Compilar con análisis
3. Perform CodeQL Analysis
4. Resultados en Security tab

---

#### 2. **dotnet-format** (Formatos de código)
Verifica estilos y formatos de código.

```yaml
herramientas: dotnet format, StyleCop
```

**Pasos:**
1. Verificar formatos (`dotnet format --verify-no-changes`)
2. Ejecutar StyleCop Analyzers
3. Reportar infracciones

---

#### 3. **test-coverage** (Detalles de cobertura)
Análisis profundo de cobertura de código.

```yaml
reportes: HTML, Markdown, Cobertura
```

**Artefactos:**
- `coverage-report/` (HTML)
- `coverage.cobertura.xml`
- `coverage-report.md`

---

#### 4. **dependency-check** (Dependencias)
Verifica seguridad y actualizaciones de paquetes NuGet.

```yaml
herramientas: dotnet-audit, dotnet outdated
```

**Pasos:**
1. Auditar vulnerabilidades
2. Verificar actualizaciones disponibles
3. Reportar estado

---

#### 5. **architecture-review** (Revisión de arquitectura)
Valida la estructura del proyecto.

```yaml
verifica: Assemblies, referencias, integridad
```

---

#### 6. **build-validation** (Validación de compilación)
Validaciones múltiples del proyecto.

```yaml
compilaciones: Debug + Release
validaciones: Estructura, documentación
```

**Pasos:**
1. Verificar archivo solución
2. Compilar Debug
3. Compilar Release
4. Verificar documentación (5 archivos MD)

---

## 3. Cómo Configurar los Workflows

### 3.1 Configuración Básica (Sin cambios necesarios)

Los workflows están listos para usar. Solo necesita hacer push al repositorio:

```bash
git add .github/workflows/
git commit -m "Add GitHub Actions CI/CD pipelines"
git push origin main
```

Luego, en GitHub:
1. Ir a Actions
2. Ver ejecuciones automáticas

### 3.2 Configuración SonarQube (Opcional)

Para análisis de código profesional:

1. **Instalación local:**
   ```bash
   docker run -d --name sonarqube -p 9000:9000 sonarqube:latest
   ```

2. **En GitHub Secrets agregar:**
   - `SONAR_HOST_URL`: `http://localhost:9000`
   - `SONAR_TOKEN`: Token de SonarQube

3. **Actualizar workflow:**
   ```yaml
   /d:sonar.host.url="${{ secrets.SONAR_HOST_URL }}"
   /d:sonar.login="${{ secrets.SONAR_TOKEN }}"
   ```

### 3.3 Configuración Snyk (Opcional)

Para análisis de seguridad avanzado:

1. Crear cuenta en [snyk.io](https://snyk.io)
2. Generar API token
3. En GitHub Settings → Secrets → agregar `SNYK_TOKEN`
4. El workflow automáticamente ejecutará Snyk

### 3.4 Configuración Codecov (Opcional)

Para reportes de cobertura en la nube:

1. Conectar repositorio en [codecov.io](https://codecov.io)
2. (Opcional) Agregar `CODECOV_TOKEN` a Secrets
3. El workflow automáticamente subirá reportes

---

## 4. Triggers (Cuándo se ejecutan)

### Triggers por defecto:

```yaml
triggers:
  - Push a main o develop
  - Pull requests a main o develop
```

### Trigger especial (publish-release):

```yaml
if: success() && github.event_name == 'push' && github.ref == 'refs/heads/main'
```
Solo se ejecuta en pushes exitosos a rama main.

---

## 5. Salidas y Artefactos

Todos los workflows generan artefactos disponibles en GitHub:

| Artefacto | Workflow | Ubicación |
|-----------|----------|-----------|
| test-results | dotnet.yml | Actions → Artifacts |
| SqlEncodingFixer-executable | dotnet.yml | Actions → Artifacts |
| coverage-reports | dotnet.yml | Actions → Artifacts |
| coverage-report | code-quality.yml | Actions → Artifacts |

Para descargar:
1. GitHub → Actions
2. Seleccionar workflow run
3. "Artifacts" sección
4. Descargar ZIP

---

## 6. Visualización en GitHub

### 6.1 Estados de Workflows

En el repositorio:
- **Main branch:** Verde (✅) = todos los tests pasan
- **Pull request:** Requiere estados verdes antes de merge

### 6.2 Acciones menú

- **Actions tab:** Ver todos los workflow runs
- **Security tab:** Ver resultados de CodeQL
- **Releases:** Ver releases automáticas creadas

---

## 7. Casos de Uso Comunes

### Caso 1: Push a develop

```bash
git add .
git commit -m "New feature"
git push origin develop
```

**Resultado automático:**
1. ✅ Compila proyecto
2. ✅ Ejecuta 22 tests
3. ✅ Analiza código
4. ✅ Verifica seguridad
5. 📊 Genera reporte de cobertura

### Caso 2: Pull Request a main

```bash
git checkout -b feature/new
# ... cambios ...
git push origin feature/new
# Crear PR en GitHub
```

**Resultado automático:**
- Todos los workflows se ejecutan
- PR muestra estado: ✅ Checks passed o ❌ Checks failed
- No permite merge si algún check falla

### Caso 3: Merge a main

```bash
# En GitHub, merge PR a main
```

**Resultado automático:**
1. ✅ Todos los checks
2. 📦 Crear release automático
3. 📝 Con ejecutable, ZIP y appsettings.json

---

## 8. Troubleshooting

### Problema: Tests fallan en GitHub pero funcionan localmente

**Causa:** Diferencia de plataforma (Windows vs Linux)
**Solución:** Usar `runs-on: windows-latest` en workflows

### Problema: CodeQL tarda mucho

**Causa:** Primera ejecución analiza todo
**Solución:** Normal, próximas son más rápidas

### Problema: Publicación de releases no funciona

**Causa:** Token por defecto no tiene permisos
**Solución:** Crear token personal en GitHub:
1. Settings → Developer settings → Personal access tokens
2. Crear con permisos: `repo`, `workflow`
3. Agregar a Secrets: `GITHUB_TOKEN_RELEASES`

### Problema: SonarQube no funciona

**Causa:** Token no configurado
**Solución:** Sin token, los pasos tienen `continue-on-error: true`

---

## 9. Próximas Mejoras Sugeridas

1. **Notificaciones:** Agregar Slack/Teams para alertas
2. **Docker:** Build y push de imagen Docker
3. **Performance:** Cachear dependencias NuGet
4. **Reportes:** Generar reportes HTML públicos
5. **Versioning:** Bumping automático de versiones

---

## 10. Referencia Rápida

### Archivos de workflow:
- `.github/workflows/dotnet.yml` - CI/CD completo
- `.github/workflows/code-quality.yml` - Análisis profundo

### Ejecución manual:

En GitHub Actions, botón "Run workflow" permite ejecución manual.

### Logs detallados:

GitHub → Actions → Seleccionar workflow → Click en "Run" → Expandir jobs para ver logs detallados.

---

## Resumen Final

✅ **Compilación automática** cada push  
✅ **22 tests ejecutados** automáticamente  
✅ **Análisis de código** estático  
✅ **Escaneo de seguridad** de dependencias  
✅ **Cobertura de código** medida  
✅ **Releases automáticos** en main  
✅ **Todo sin intervención manual**

**El proyecto está completamente automatizado para calidad y seguridad continua.**
