# CeibaTest

Prueba técnica de aseguramiento de la calidad (QA): pruebas automatizadas de interfaz (UI) y de API,
prueba de rendimiento y pipeline de integración continua.

## Descripción del proyecto

El repositorio contiene cuatro componentes:

| Componente | Sistema bajo prueba | Alcance |
|---|---|---|
| [Pruebas de UI](ui/README.md) | [SauceDemo](https://www.saucedemo.com) | Inicio de sesión, selección dinámica de productos, compra, carrito y validaciones del checkout |
| [Pruebas de API](api/README.md) | [Restful Booker](https://restful-booker.herokuapp.com) | Ciclo de vida completo de una reserva (POST, GET, PUT, DELETE), manejo de errores y validación de contrato |
| [Prueba de rendimiento](performance/README.md) | Restful Booker, `GET /booking` | Prueba de carga con 10 usuarios virtuales |
| [Pipeline CI](.github/workflows/qa-pipeline.yml) | Todo lo anterior | Ejecución automática en cada push y pull request, con reportes publicados como artefactos |

```
CeibaTest/
├── ui/UiTests/              Pruebas de UI (Selenium + Reqnroll)
├── api/ApiTests/            Pruebas de API (RestSharp)
├── performance/             Prueba de carga (k6)
├── documentation/           Reporte de defectos y reporte de rendimiento
└── .github/workflows/       Pipeline de GitHub Actions
```

## Herramientas utilizadas

| Herramienta | Versión | Uso |
|---|---|---|
| C# / .NET | 8.0 | Lenguaje y plataforma de las pruebas de UI y API |
| NUnit | 3.14 | Framework de pruebas |
| Selenium WebDriver | 4.54 | Automatización del navegador (Chrome) |
| Reqnroll | 3.3 | BDD: escenarios en Gherkin para la UI |
| RestSharp | 114.1 | Cliente HTTP para las pruebas de API |
| JsonSchema.Net | 9.7 | Validación de la estructura de las respuestas con JSON Schema |
| k6 | 0.43 o superior | Prueba de rendimiento |
| Allure | 2.15 (adaptadores) / 2.29 o superior (CLI) | Reportes de pruebas |
| GitHub Actions | — | Pipeline de integración continua |

## Requisitos

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)
- Google Chrome (Selenium Manager descarga automáticamente el chromedriver compatible)
- [k6](https://grafana.com/docs/k6/latest/set-up/install-k6/) v0.43 o superior
- Opcional, para ver los reportes de Allure en local: [Allure CLI](https://allurereport.org/docs/install/) y Java 8 o superior
- Acceso a internet: las pruebas se ejecutan contra SauceDemo y Restful Booker públicos

## Instalación

```bash
git clone https://github.com/EstebanLinares/CeibaTest.git
cd CeibaTest

# Instala las dependencias de .NET de ambas suites
dotnet restore

# Compila la solución
dotnet build
```

k6 se instala aparte, según el sistema operativo (por ejemplo, `winget install k6` en Windows o
`brew install k6` en macOS).

## Configuración

Ningún valor es obligatorio: todos tienen un valor por defecto y se pueden sobrescribir con variables
de entorno.

**UI**

| Variable | Valor por defecto | Descripción |
|---|---|---|
| `SAUCE_BASE_URL` | `https://www.saucedemo.com` | URL de la aplicación |
| `SAUCE_USERNAME` / `SAUCE_PASSWORD` | `standard_user` / `secret_sauce` | Usuario de prueba |
| `SAUCE_LOCKED_USERNAME` | `locked_out_user` | Usuario bloqueado |
| `HEADLESS` | `false` | `true` ejecuta Chrome sin ventana (el pipeline lo activa) |
| `EXPLICIT_WAIT_SECONDS` | `10` | Tiempo máximo de las esperas explícitas |
| `STEP_DELAY_MS` | `500` | Pausa entre pasos para demostraciones; `0` la desactiva (el pipeline usa `0`) |

**API**

| Variable | Valor por defecto | Descripción |
|---|---|---|
| `BOOKER_BASE_URL` | `https://restful-booker.herokuapp.com` | URL de la API |
| `BOOKER_USERNAME` / `BOOKER_PASSWORD` | `admin` / `password123` | Credenciales para obtener el token |
| `MAX_RESPONSE_TIME_MS` | `3000` | Tiempo máximo de respuesta aceptado por petición |

**Rendimiento**

| Variable | Valor por defecto | Descripción |
|---|---|---|
| `BASE_URL` | `https://restful-booker.herokuapp.com` | Servicio bajo prueba |
| `VUS` | `10` | Usuarios virtuales |
| `RAMP_UP` | `30s` | Tiempo para llegar de 0 a `VUS` usuarios |
| `STEADY` | `90s` | Tiempo de carga sostenida después de la rampa |
| `THINK_TIME` | `1` | Segundos de pausa entre peticiones de cada usuario |

## Ejecución

Todos los comandos se ejecutan desde la raíz del repositorio.

### UI

```bash
# Regresión (excluye los defectos conocidos)
dotnet test ui/UiTests --filter "TestCategory!=KnownDefect"

# Solo smoke
dotnet test ui/UiTests --filter "TestCategory=Smoke"

# Defectos conocidos (fallan a propósito mientras el bug exista)
dotnet test ui/UiTests --filter "TestCategory=KnownDefect"

# Un caso de prueba puntual
dotnet test ui/UiTests --filter "TestCategory=TC-UI-01"
```

En PowerShell, las variables se definen antes del comando, por ejemplo `$env:HEADLESS="true"`.

### API

```bash
# Regresión (excluye los defectos conocidos)
dotnet test api/ApiTests --filter "TestCategory!=KnownDefect"

# Solo smoke
dotnet test api/ApiTests --filter "TestCategory=Smoke"

# Defectos conocidos
dotnet test api/ApiTests --filter "TestCategory=KnownDefect"

# Un caso de prueba puntual
dotnet test api/ApiTests --filter "TestCategory=TC-API-03"
```

Para ver el resultado de cada prueba en la consola, se agrega
`--logger "console;verbosity=normal"`.

### Performance

```bash
k6 run performance/booking-load-test.js
```

La ejecución dura unos 2 minutos. k6 termina con un código de error si se incumple alguno de los
umbrales de aceptación.

### Pipeline

El pipeline [`.github/workflows/qa-pipeline.yml`](.github/workflows/qa-pipeline.yml) se ejecuta
automáticamente en cada **push** y en cada **pull request** hacia `main`.

| Job | Pasos |
|---|---|
| UI tests | Obtener código → instalar .NET 8 → restaurar dependencias → compilar → ejecutar pruebas (Chrome headless) → publicar resultados |
| API tests | Obtener código → instalar .NET 8 → restaurar dependencias → compilar → ejecutar pruebas → publicar resultados |
| Performance test | Obtener código → instalar k6 → ejecutar la prueba de carga → publicar métricas en el resumen |
| Allure report | Unir los resultados de UI y API y generar el reporte HTML |
| Pipeline result | Tabla con el estado de cada job; marca la ejecución como fallida si algún job falló |

**Ejecución exitosa y fallida.** Las ejecuciones automáticas excluyen las pruebas `KnownDefect`, así
que pasan mientras el producto se comporte como está documentado. Para obtener una ejecución fallida,
se lanza el pipeline manualmente (**Actions → QA pipeline → Run workflow**) marcando
**include_known_defects**: esas pruebas reproducen defectos reales, así que los jobs de UI y API
fallan y la ejecución queda marcada como fallida.

## Generación de reportes

**En el pipeline.** Cada ejecución publica estos artefactos, que se descargan desde la sección
**Artifacts** de la ejecución:

| Artefacto | Contenido |
|---|---|
| `ui-test-reports` | Resultados en TRX y JUnit XML, y capturas de pantalla de los escenarios fallidos |
| `api-test-reports` | Resultados en TRX y JUnit XML |
| `allure-report` | Reporte HTML de Allure con los resultados de UI y API |
| `k6-reports` | `summary.md` y `summary.json` de la prueba de carga |

Los resultados también aparecen como *check runs* ("UI test results" y "API test results"), con la
lista de pruebas fallidas.

**En local, con Allure.** Después de ejecutar las pruebas:

```bash
# Genera el reporte y lo abre en el navegador
allure serve ui/UiTests/bin/Debug/net8.0/allure-results
allure serve api/ApiTests/bin/Debug/net8.0/allure-results
```

Para abrir el reporte descargado del pipeline:

```bash
allure open <carpeta-descomprimida>/allure-report
```

El reporte no se puede abrir con doble clic sobre `index.html`: el navegador bloquea la carga de datos
desde `file://` y la página queda en "Loading…". `allure open` levanta un servidor local.

**Rendimiento.** k6 escribe `summary.md` (tabla de métricas con el veredicto de cada umbral) y
`summary.json` en `performance/results/`.

## Resultados

### UI

- Casos TC-UI-01 a TC-UI-10: pasan.
- TC-UI-11 reproduce el defecto **BUG-UI-01** (el checkout se puede completar con el carrito vacío).

### API

- Casos TC-API-01 a TC-API-06: pasan. Cubren el ciclo de vida completo, el 404 de una reserva
  inexistente, el 403 al modificar o eliminar sin token o con un token inválido, y las credenciales
  inválidas.
- TC-API-07 a TC-API-09 reproducen defectos reales de la API:

| Caso | Defecto | Esperado | Obtenido |
|---|---|---|---|
| TC-API-07 | BUG-API-03: credenciales inválidas | 401 | 200 |
| TC-API-08 | BUG-API-01: reserva sin campos obligatorios | 400 | 500 |
| TC-API-09 | BUG-API-02: fecha de salida anterior a la de entrada | 400 | 200 (la acepta) |

El detalle de cada defecto (pasos, resultado esperado y obtenido, impacto) está en el
[reporte de defectos](documentation/defects-report.md).

### Rendimiento

10 usuarios virtuales, rampa de 30 s y duración total de 2 minutos:

| Métrica | Resultado | Umbral |
|---|---|---|
| Peticiones | 917 | — |
| Tiempo promedio de respuesta | 125 ms | — |
| P90 / P95 | 207 ms / 210 ms | < 800 ms / < 1000 ms ✔ |
| Throughput (carga sostenida) | ≈ 8,84 req/s | — |
| Errores | 0,00 % | < 1 % ✔ |

**Conclusión:** el endpoint soporta adecuadamente la carga definida. El análisis completo está en el
[reporte de rendimiento](documentation/performance-report.md).

### Evidencias y documentación

| Documento | Contenido |
|---|---|
| [Documentación de errores encontrados](<documentation/Documentación de errores encontrados.pdf>) | Defectos encontrados en UI y API |
| [Respuestas a preguntas específicas](<documentation/Respuestas a preguntas específicas del documento de la prueba técnica.pdf>) | Riesgo principal, regresión, pruebas adicionales y oportunidades de mejora |
| [Documento de la prueba técnica](documentation/DocumentoPruebaTecnicaCeiba.pdf) | Documento completo de la prueba |
| [Reporte de defectos](documentation/defects-report.md) | Pasos, resultado esperado y obtenido, e impacto de cada defecto |
| [Reporte de rendimiento](documentation/performance-report.md) | Diseño, métricas y conclusión de la prueba de carga |

**Ejecuciones del pipeline** ([carpeta](<documentation/EvidenciasEjecuciónPipelines>)):

| Evidencia | Descripción |
|---|---|
| [Ejecución exitosa](<documentation/EvidenciasEjecuciónPipelines/RunPipelineExitoso.jpeg>) | Ejecución por push a la rama del pipeline |
| [Ejecución exitosa después del pull request](<documentation/EvidenciasEjecuciónPipelines/RnPipelineExitoso_despuesPullrequest.jpeg>) | Ejecución en `main` después del merge |
| [Ejecución fallida](<documentation/EvidenciasEjecuciónPipelines/PipelineFallido_defectosconocidos.jpeg>) | Ejecución manual con `include_known_defects` |
| [Resumen de ejecuciones](<documentation/EvidenciasEjecuciónPipelines/ResumenEjecuciones.png>) | Historial de ejecuciones del pipeline |

**Reportes generados** ([carpeta](documentation/ReportesGeneradosAllureyK6)): reporte de Allure de la
ejecución exitosa (`allure-report_todoexitoso.zip`), reporte de Allure de la ejecución fallida
(`allure-reportConErrores.zip`) y resultados de k6 (`k6-reports.zip`). Los reportes de Allure se abren
con `allure open` después de descomprimirlos (ver [Generación de reportes](#generación-de-reportes)).

## Decisiones técnicas relevantes

**Generales**
- **Defectos conocidos como pruebas.** Cada defecto encontrado tiene una prueba con la categoría
  `KnownDefect`, que se excluye de la ejecución por defecto. Así la regresión queda en verde, el
  defecto queda documentado y reproducible, y la prueba pasa a la regresión cuando el bug se corrija.
- **Trazabilidad.** Cada prueba lleva el identificador de su caso de prueba (`TC-UI-xx`,
  `TC-API-xx`) como categoría, de modo que se puede ejecutar por separado y ubicar en los reportes.
- **Configuración por variables de entorno**, con valores por defecto, para ejecutar lo mismo en
  local y en el pipeline sin modificar el código.
- **Warm-up previo.** Restful Booker corre en Heroku, que suspende el servicio cuando no tiene uso.
  Tanto la suite de API como la prueba de carga envían peticiones previas para despertarlo antes de
  medir.

**UI**
- **BDD con Reqnroll y Page Object Model.** Los escenarios en Gherkin describen el negocio; los Page
  Objects encapsulan las acciones sobre la página y no contienen validaciones.
- **Selección dinámica de productos** por el precio leído en tiempo de ejecución, nunca por nombre o
  posición, para que la prueba no dependa del catálogo.
- **Montos como `decimal`**, para que el cálculo del total sea exacto.
- **Solo esperas explícitas** (`WebDriverWait`): la espera implícita es 0 y no se usa `Thread.Sleep`.
- **Un navegador por escenario** y ejecución en paralelo por feature.
- **Captura de pantalla automática** cuando un escenario falla, adjunta al reporte de Allure.

**API**
- **`bookingid` dinámico.** Se obtiene de la respuesta del POST y nunca se escribe en el código.
- **Limpieza garantizada.** Cada reserva creada se registra en cuanto se conoce su id y se elimina en
  el `TearDown`, aunque la prueba falle a mitad de camino.
- **Validación en dos niveles:** la estructura y los tipos con JSON Schema, y los valores comparando
  los datos enviados con los recibidos.
- **Pruebas independientes:** cada una crea sus propios datos, así que se pueden ejecutar en
  cualquier orden y en paralelo.

**Rendimiento**
- **Duración interpretada como total:** 30 s de rampa más 90 s de carga sostenida. Se puede cambiar
  con `-e STEADY=120s` si los 2 minutos se refieren solo a la carga sostenida.
- **Warm-up excluido de las métricas:** sus peticiones se etiquetan aparte (`phase=warmup`) y todos
  los umbrales se calculan solo sobre la fase de carga.
- **Umbrales de aceptación definidos por el equipo de pruebas** (errores < 1 %, P90 < 800 ms,
  P95 < 1000 ms), porque el enunciado no los especifica.

**Pipeline**
- **Jobs en paralelo** para UI, API y rendimiento, de modo que un fallo en uno no impide obtener los
  resultados de los demás.
- **Reportes publicados aunque las pruebas fallen**, que es justamente cuando más se necesitan.
- **Ejecución manual con defectos conocidos** para demostrar una ejecución fallida sin romper el
  código.
