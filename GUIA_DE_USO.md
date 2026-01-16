# 🎯 PromptForge - Guía de Uso Completa

**"Word para Prompts" - Aplicación Desktop Funcional, Moderna y Útil**

---

## 🌟 ¿Qué es PromptForge?

PromptForge transforma la creación de prompts de IA de un proceso caótico a uno profesional y estructurado.

### Problema que Resuelve
- ❌ Prompts improvisados sin estructura
- ❌ Imposible reutilizar prompts anteriores
- ❌ No sabes por qué un prompt funciona y otro no
- ❌ Pierdes tiempo corrigiendo respuestas de la IA

### Solución
- ✅ Editor guiado con 8 secciones profesionales
- ✅ Biblioteca de opciones reutilizables
- ✅ Vista previa en tiempo real
- ✅ Base de datos local para reutilizar conocimiento
- ✅ IA opcional para sugerencias (Ollama)

---

## 🚀 Inicio Rápido

### 1. Lanzar la Aplicación

```powershell
cd c:\Users\juanp\source\repos\PromptForge
dotnet run --project src/PromptForge.Desktop/PromptForge.Desktop/PromptForge.Desktop.csproj
```

O simplemente ejecuta el `.exe` desde:
```
src\PromptForge.Desktop\PromptForge.Desktop\bin\Debug\net8.0-windows\PromptForge.Desktop.exe
```

### 2. Entender el Layout

```
┌──────────────────────────────────────────────────────────────────┐
│ Title: [Mi Prompt]     [New] [Save] [Delete] [Refresh] [Ollama] │
├─────────────┬──────────────────────────────────┬─────────────────┤
│   OPTIONS   │      EDITOR (8 Secciones)        │    PREVIEW      │
│             │                                   │                 │
│ Search:     │ ┌─ Objective ─────────────────┐ │ ## Objective    │
│ [analista]🔍│ │ Crear un análisis de datos  │ │ Crear un...     │
│             │ └─────────────────────────────┘ │                 │
│ Results:    │ ┌─ Context ───────────────────┐ │ ## Context      │
│ • Role: Ana │ │ Dataset de ventas Q4 2025   │ │ Dataset de...   │
│ • Task: Cre │ └─────────────────────────────┘ │                 │
│             │ ┌─ Role ──────────────────────┐ │ ## Role         │
│ (doble-clic │ │ Actúa como analista senior  │ │ Analista senior │
│  inserta)   │ └─────────────────────────────┘ │                 │
│             │ ... (5 secciones más)            │                 │
└─────────────┴──────────────────────────────────┴─────────────────┘
│ StatusBar: "Saved 'Análisis Ventas' successfully"                │
└──────────────────────────────────────────────────────────────────┘
```

---

## 📝 Tutorial Paso a Paso

### ESCENARIO: Crear un Prompt para Análisis de Datos

#### Paso 1: Nuevo Prompt
1. Click en **New** (azul)
2. Campo Title se limpia
3. StatusBar muestra: "New prompt created"
4. Todas las secciones vacías

#### Paso 2: Escribir Título
```
Title: [Análisis de Ventas Q4]
```

#### Paso 3: Completar Secciones Manualmente

**Objective:**
```
Crear un reporte ejecutivo de ventas del Q4 2025
```

**Context:**
```
Dataset de ventas con 50,000 transacciones.
Incluye: producto, región, vendedor, monto, fecha.
```

**Task:**
```
Analiza tendencias, identifica top 5 productos, 
calcula crecimiento vs Q3, y genera recomendaciones.
```

→ **Preview se actualiza automáticamente** ✅

#### Paso 4: Usar Opciones Predefinidas

1. En panel Options, escribe: `role`
2. Click **Search**
3. Resultados aparecen:
   - Role: Data Analyst
   - Role: Senior Consultant
   - Role: Business Analyst

4. **Doble-clic en "Data Analyst"**
5. Contenido se inserta en sección **Role** automáticamente
6. StatusBar: "Inserted 'Data Analyst' into Role"

#### Paso 5: Guardar
1. Click **Save** (verde)
2. DB cuenta aumenta de 0 → 1
3. StatusBar: "Saved 'Análisis de Ventas Q4' successfully"
4. WindowTitle: "PromptForge - Análisis de Ventas Q4"

#### Paso 6: Verificar Persistencia
1. Click **New** (crear nuevo prompt)
2. Campos se limpian
3. Click **Refresh** (morado)
4. Si hay un prompt guardado, se recarga
5. StatusBar: "Refreshed 'Análisis de Ventas Q4'"

---

## 🤖 Usar Sugerencias de IA (Ollama)

### Prerrequisitos
```powershell
# Instalar Ollama
winget install Ollama.Ollama

# Descargar modelo Mistral
ollama pull mistral

# Verificar que está corriendo
ollama list
```

### Flujo de Uso

#### 1. Escribe Contexto Base
```
Objective: Crear reporte de ventas
Task: Analizar tendencias y generar recomendaciones
```

#### 2. Click en **Ollama** (botón morado)

**Si está online:**
- StatusBar: "Generated 5 AI suggestions (double-click to insert)"
- Panel Options se llena con sugerencias generadas por IA
- Ejemplo:
  - "Analiza patrones estacionales de compra"
  - "Identifica productos con mayor margen"
  - "Segmenta clientes por comportamiento"

**Si está offline:**
- StatusBar: "Ollama is offline - AI suggestions unavailable"
- App sigue funcionando normalmente (degradación graceful)

#### 3. Insertar Sugerencias
1. **Doble-clic** en cualquier sugerencia
2. Se inserta en la sección apropiada
3. Modifica según necesites

---

## 🔍 Búsqueda de Opciones

### Búsqueda por Texto
```
Panel Options → [summarize] → Search
```
Resultados ordenados por relevancia (BM25 ranking):
- Summarize Text
- Summarize with Bullets
- Executive Summary Format

### Búsqueda por Categoría
```
[role:]      → Roles predefinidos
[format:]    → Formatos de salida
[constraint:]→ Reglas y validaciones
```

### Inserción Inteligente
El sistema detecta la categoría y agrega a la sección correcta:
- `Category: "role"` → inserta en **Role**
- `Category: "format"` → inserta en **Output Format**
- `Category: "task"` → inserta en **Task**
- Sin categoría → inserta en **Objective** (default)

---

## 💾 Gestión de Prompts

### Guardar
```
Save → SQLite → promptforge.db
```
Log muestra:
```
DB diagnostics BEFORE save: PromptDocuments=0
DB diagnostics AFTER save: PromptDocuments=1
```

### Cargar
```
Refresh → Lee DB → Rellena editor
```
Usa parser inteligente que reconoce:
```markdown
## Objective
Tu texto aquí...

## Context
Más texto...
```

### Eliminar
```
Delete → Confirma con StatusBar → Crea nuevo vacío
```
Log muestra:
```
DB diagnostics BEFORE delete: PromptDocuments=1
DB diagnostics AFTER delete: PromptDocuments=0
```

---

## 🎨 Las 8 Secciones Explicadas

### 1. **Objective** - ¿Qué quieres lograr?
```
Ejemplo: Crear un script de Python para web scraping
```

### 2. **Context** - Información relevante
```
Ejemplo: Necesito extraer precios de productos de Amazon.
Tengo experiencia básica en Python.
```

### 3. **Role** - ¿Qué rol debe asumir la IA?
```
Ejemplo: Actúa como un desarrollador Python senior experto en scraping.
```

### 4. **Inputs** - Datos de entrada
```
Ejemplo: URL del producto, nombre del producto
```

### 5. **Task** - ¿Qué debe hacer exactamente?
```
Ejemplo:
1. Conectar a la URL
2. Extraer precio actual
3. Guardar en CSV con timestamp
4. Manejar errores comunes
```

### 6. **Output Format** - ¿Cómo debe responder?
```
Ejemplo: Código Python comentado + README con instrucciones de instalación
```

### 7. **Rules & Constraints** - Restricciones
```
Ejemplo:
- Usar BeautifulSoup4 (no Selenium)
- Código debe correr en Python 3.10+
- Sin dependencias externas pesadas
```

### 8. **Iteration** - ¿Cómo refinar?
```
Ejemplo: Si el código falla, ajusta los selectores CSS y vuelve a intentar.
```

---

## 📊 StatusBar - Mensajes Clave

| Acción | Mensaje |
|--------|---------|
| New | "New prompt created" |
| Save (new) | "Saved 'My Prompt' successfully" |
| Save (update) | "Saved 'My Prompt' successfully" |
| Delete | "Deleted 'Old Prompt' successfully" |
| Refresh | "Refreshed 'My Prompt'" |
| Insert Option | "Inserted 'Data Analyst' into Role" |
| Ollama Success | "Generated 5 AI suggestions (double-click to insert)" |
| Ollama Offline | "Ollama is offline - AI suggestions unavailable" |
| Error | "Save failed: Database locked" |

---

## 🐛 Troubleshooting

### App no abre
```powershell
# Verificar .NET 8 instalado
dotnet --version
# Debe mostrar: 8.0.xxx
```

### DB Locked Error
```powershell
# Cerrar todas las instancias de la app
taskkill /IM PromptForge.Desktop.exe /F

# Eliminar DB y recrear
cd bin\Debug\net8.0-windows
del promptforge.db
# Volver a abrir app
```

### Ollama No Responde
```powershell
# Verificar que esté corriendo
curl http://localhost:11434/api/tags

# Reiniciar servicio
ollama stop
ollama serve
```

### Ver Logs Detallados
1. Abre Visual Studio Code
2. F5 (Debug mode)
3. Mira Debug Console:
```
PromptForge starting. CWD=C:\...\PromptForge
SQLite database path: C:\...\promptforge.db
SQLite tables: PromptDocuments, PromptOptions, ...
Counts - PromptDocuments=3
```

---

## 🎯 Mejores Prácticas

### 1. Usa la Biblioteca
No escribas desde cero. Busca opciones existentes y modifícalas.

### 2. Sé Específico en Task
Malo: "Analiza los datos"
Bueno: "Calcula promedio, mediana, y desviación estándar. Identifica outliers."

### 3. Define el Formato
Malo: (no especificar)
Bueno: "Responde en JSON con keys: summary, insights, recommendations"

### 4. Prueba con Ollama
Genera sugerencias para secciones que te cuesten trabajo.

### 5. Guarda Versiones
Usa títulos descriptivos:
- "Análisis Ventas - v1"
- "Análisis Ventas - con segmentación - v2"

---

## 🚀 Flujo Completo de Ejemplo

```
1. New                     → Limpia editor
2. Title: "Code Review"    → Define nombre
3. Search "reviewer"       → Busca opciones
4. Doble-clic "Senior Dev" → Inserta en Role
5. Escribe Objective       → "Review PR #123"
6. Escribe Context         → "Changes in auth module"
7. Ollama                  → Genera sugerencias
8. Doble-clic sugerencias  → Completa Task
9. Preview                 → Verifica prompt final
10. Save                   → Persiste en DB
11. StatusBar              → "Saved 'Code Review' successfully"
```

**Resultado:** Prompt estructurado, profesional y reutilizable en <3 minutos.

---

## 🎓 Conceptos Clave

### "Select + Write"
Nunca empiezas con un campo vacío. Siempre hay opciones que puedes insertar y modificar.

### Local-First
Tu conocimiento (prompts + opciones) vive en SQLite local. Sin cloud, sin autenticación.

### Graceful Degradation
Si Ollama no está → app funciona.
Si DB falla → log detallado, no crash.

### Evidence-First
Cada acción loguea before/after counts. Sabes que funcionó.

---

## 📞 Soporte

### Logs
```
bin\Debug\net8.0-windows\
```
Debug Console muestra todos los eventos.

### Base de Datos
```powershell
sqlite3 promptforge.db
sqlite> .tables
sqlite> SELECT * FROM PromptDocuments;
```

### Reportar Issues
1. Captura Debug Console output
2. Describe pasos para reproducir
3. Incluye versión: `dotnet --version`

---

## 🎉 Próximos Pasos

Ahora que dominas PromptForge:
1. Crea tu primer prompt profesional
2. Construye tu biblioteca de opciones
3. Experimenta con Ollama
4. Reutiliza y refina

**PromptForge convierte el caos en ingeniería.**

---

**Happy Prompt Crafting! 🚀**
