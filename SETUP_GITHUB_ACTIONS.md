# SETUP GITHUB ACTIONS - Guía Rápida

## 🚀 Cómo Activar los Workflows

### Opción 1: Empujar el código con los workflows

```bash
# Asegúrate de estar en el directorio raíz del proyecto
cd c:\Area\Formacion\NET\IA\AdecuarScripts

# Agregar los archivos de workflow
git add .github/

# Commit
git commit -m "Add CI/CD workflows with GitHub Actions"

# Push
git push origin main
```

Una vez hecho el push, automáticamente:
1. ✅ Se ejecutarán los workflows
2. 📊 Verás los resultados en **GitHub → Actions**

---

## 📊 Ver Resultados

### En GitHub:

1. Ir a tu repositorio en GitHub
2. Click en tab **"Actions"**
3. Ver ejecuciones automáticas
4. Click en una ejecución para ver detalles

### Flujo de ejecución:

```
Push → Checkout → Build → Tests → Code Quality → Security → (Release)
       └─────────────────────────────────────────────────────────┘
       Automático cada push a main/develop
```

---

## ⚙️ Configuración Opcional Avanzada

### 1. SonarQube (Análisis de código profesional)

**Si deseas usar SonarQube Cloud (Gratis):**

1. Ir a https://sonarcloud.io
2. Conectar con GitHub
3. Crear organización
4. Crear proyecto
5. Ir a **Administration → Security → Tokens**
6. Generar token
7. En GitHub: **Settings → Secrets and variables → Actions**
8. Agregar secret: `SONAR_TOKEN` con el valor del token

**O si tienes SonarQube local:**

1. Instalar SonarQube (Docker o instalación local)
2. Acceder a http://localhost:9000
3. Generar token
4. Agregar secrets: `SONAR_HOST_URL` y `SONAR_TOKEN`

### 2. Snyk (Seguridad de dependencias)

1. Ir a https://snyk.io
2. Registrarse con GitHub
3. Generar API token
4. En GitHub Secrets agregar: `SNYK_TOKEN`

### 3. Codecov (Reportes de cobertura)

1. Ir a https://codecov.io
2. Conectar repositorio GitHub
3. (Opcional) Generar token si es privado
4. Los reportes se subirán automáticamente

---

## 🔍 Interpretar Resultados

### ✅ Éxito (Build Passed)

```
build-and-test:       ✅ Éxito
├─ Build:             ✅ Compiló correctamente
├─ Unit Tests:        ✅ 16/16 pasaron
├─ Integration Tests:  ✅ 6/6 pasaron
└─ Publish:           ✅ Ejecutable generado

code-quality:         ✅ Análisis completado
security-scan:        ✅ Sin vulnerabilidades
coverage-analysis:    ✅ Reporte generado
```

### ❌ Fallo (Build Failed)

Ver logs detallados:
1. Click en el workflow fallido
2. Click en el job que falló
3. Ver logs detallados
4. Buscar línea con error (rojo)

---

## 📦 Artefactos Generados

Después de cada ejecución exitosa:

1. **test-results** - Resultados de tests en formato TRX
2. **SqlEncodingFixer-executable** - El ejecutable compilado
3. **coverage-reports** - Reportes de cobertura

### Descargar artefactos:

1. GitHub → Actions → Workflow run
2. Ir a sección "Artifacts"
3. Click en artefacto para descargar ZIP

---

## 🎯 Casos de Uso Comunes

### Nuevo feature en develop

```bash
git checkout -b feature/my-feature
# ... cambios ...
git push origin feature/my-feature
```

**Automáticamente:**
- ✅ Se ejecutan todos los tests
- ✅ Se analiza código
- ✅ Se verifica seguridad
- Estado visible en el PR

### Merge a main (producción)

```bash
# En GitHub: Merge PR a main
```

**Automáticamente:**
- ✅ Todos los workflows
- 📦 Si todo pasa: crea Release automático
- 📝 Adjunta: ZIP, EXE, appsettings.json

### Ejecutar workflow manualmente

En **GitHub Actions → workflow → "Run workflow"** button

```
Útil para:
- Debuggear problemas
- Forzar ejecución sin push
- Probar cambios específicos
```

---

## 🐛 Troubleshooting Común

### Problema: Tests fallan en GitHub pero funcionan local

**Causa:** Diferencia de plataforma
**Solución:** Los workflows usan `windows-latest` para compatibilidad

### Problema: "Posible tipo de valor devuelto nulo" warnings

**Causa:** Propiedades sin inicialización explícita
**Solución:** Warnings apenas informativos, no afectan build

### Problema: SonarQube no funciona

**Causa:** Token no configurado
**Solución:** Sin token, workflow solo avisa pero continúa

---

## 📚 Documentación Relacionada

- **GITHUB_ACTIONS_DOCUMENTATION.md** - Guía completa detallada
- **RESUMEN_CAMBIOS_25_12_2025.md** - Cambios y mejoras
- **README.md** - Descripción general del proyecto
- **GUIA_USUARIO.md** - Cómo usar la aplicación

---

## 💡 Tips

1. **Revisar logs:** Siempre útil para entender qué pasa
2. **Usar branches:** `develop` para desarrollo, `main` para estable
3. **PR reviews:** Los workflows automáticamente verifican cambios
4. **Badges:** Puedes agregar badges de estado en README.md:

```markdown
![.NET](https://github.com/tu-user/SqlEncodingFixer/workflows/.NET%20CI/CD%20Pipeline/badge.svg)
```

5. **Monitoreo:** GitHub envia notificaciones si un workflow falla

---

## ✨ Resultado Final

Con estos workflows tienes:

✅ **Compilación automática** en cada push  
✅ **Tests automáticos** (22 tests)  
✅ **Análisis de código** automático  
✅ **Escaneo de seguridad** automático  
✅ **Releases automáticos** en main  
✅ **Reportes automáticos** de cobertura  

**Sin hacer nada más. El CI/CD está funcionando.** 🚀

---

## 📞 Referencia Rápida

```bash
# Ver estado de workflows
# → GitHub → Actions tab

# Descargar ejecutable
# → GitHub Actions → Artifacts

# Ver release
# → GitHub → Releases

# Ver análisis de seguridad
# → GitHub → Security → Code scanning alerts
```

---

**Setup Completado** ✅

Todos los workflows están listos para usar. Solo necesita hacer push de los cambios a GitHub.
