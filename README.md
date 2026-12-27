# Challenge
Challenge para COTO de una API de ventas de automóviles

[![Tests](https://github.com/dani-melgarejo/Challenge/actions/workflows/tests.yml/badge.svg)](https://github.com/dani-melgarejo/Challenge/actions/workflows/tests.yml)
![Cobertura](./coverage.svg)
<!-- coverage-summary --> Cobertura de lineas: **99.59%**. Ramas: **100%**. Tests: **20** aprobados, **0** fallidos, **0** omitidos.

## Cómo ejecutar y probar la aplicación

### Prerrequisitos

1. **[SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0)**: la versión instalada se puede verificar con `dotnet --version`.
2. **Git**: para clonar el repositorio.

No hace falta instalar una base de datos ni ningún otro servicio, porque los datos se guardan en memoria.

### Ejecutar la API

```shell
git clone https://github.com/dani-melgarejo/Challenge.git
cd Challenge
dotnet run --project COTO.Factory.Challenge
```

La API queda escuchando en `http://localhost:5019` y se detiene con `Ctrl+C`. Los comandos de esta sección se ejecutan desde la raíz del repositorio.

### Probar la API

Con la API en ejecución, desde otra terminal se puede crear una venta.

En PowerShell:

```powershell
Invoke-RestMethod -Method Post -Uri http://localhost:5019/api/sales -ContentType "application/json" -Body '{"distributionCenter":"North","carType":"Sport"}'
```

En Bash (Linux, macOS o Git Bash):

```bash
curl -i -X POST http://localhost:5019/api/sales -H "Content-Type: application/json" -d '{"distributionCenter":"North","carType":"Sport"}'
```

La respuesta es un `201 Created` con los datos de la venta. En este ejemplo el total incluye el impuesto del 7 % que se aplica a los autos Sport:

```json
{
  "id": "901c3844-0ccd-4231-be32-c3730612f887",
  "saleDate": "2026-12-26",
  "subtotalPrice": 18200,
  "totalPrice": 19474.00
}
```

Por cada solicitud, la consola donde corre la API imprime el tiempo de ejecución de cada método del servicio y de los repositorios. El tiempo del servicio incluye el de los repositorios que llama:

```text
info: COTO.Factory.Challenge.Decorators.CarRepositoryTimingDecorator[0]
      InMemoryCarRepository.GetByTypeAsync ejecutado en 0.0582 ms
info: COTO.Factory.Challenge.Decorators.SaleRepositoryTimingDecorator[0]
      InMemorySaleRepository.CreateAsync ejecutado en 0.0283 ms
info: COTO.Factory.Challenge.Decorators.SaleServiceTimingDecorator[0]
      SaleService.CreateAsync ejecutado en 0.4629 ms
```

Los valores aceptados, sin distinguir mayúsculas de minúsculas, son:

| Campo | Valores |
| --- | --- |
| `distributionCenter` | `North`, `South`, `East`, `West` |
| `carType` | `Sedan`, `SUV`, `Offroad`, `Sport` |

Cualquier otro valor responde un `400 Bad Request` con el detalle del error. La descripción OpenAPI está disponible en `http://localhost:5019/openapi/v1.json`.

Los reportes se consultan con un `GET` y responden un `200 OK`:

| Reporte | Endpoint |
| --- | --- |
| Volumen de ventas total | `/api/sales/reports/total-volume` |
| Volumen de ventas por centro | `/api/sales/reports/volume-by-distribution-center` |
| Porcentaje de unidades de cada modelo vendido en cada centro sobre el total de ventas | `/api/sales/reports/car-model-percentage-by-distribution-center` |

Las tres llamadas con `curl` (en Windows PowerShell hay que escribir `curl.exe`):

```bash
curl http://localhost:5019/api/sales/reports/total-volume
curl http://localhost:5019/api/sales/reports/volume-by-distribution-center
curl http://localhost:5019/api/sales/reports/car-model-percentage-by-distribution-center
```

El volumen se informa en unidades (`units`) y en importe con impuestos incluidos (`totalAmount`). Los reportes por centro incluyen los cuatro centros, también los que no tienen ventas.

También hay solicitudes de ejemplo en `COTO.Factory.Challenge/COTO.Factory.Challenge.http`, para enviarlas desde Visual Studio o desde VS Code con la extensión REST Client. Para Postman, se puede importar la colección `COTO.Factory.Challenge.postman_collection.json`, que está en la raíz del repositorio. Junto a la colección hay dos environments para importar, `COTO.Factory.Challenge.local.postman_environment.json` (localhost) y `COTO.Factory.Challenge.prod.postman_environment.json` (la API publicada); se elige uno u otro desde el selector de environments de Postman. Sin ninguno elegido, la colección apunta a localhost.

### Ejecutar los tests

```shell
dotnet test
```

No hace falta tener la API en ejecución: los tests la levantan en memoria.

Para medir también la cobertura, en el mismo formato que usa el workflow de GitHub Actions:

```shell
dotnet test --collect:"XPlat Code Coverage" --results-directory TestResults -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Format=opencover
```

El reporte queda en `TestResults/<id>/coverage.opencover.xml`; los porcentajes que figuran al principio de este README se leen del elemento `Summary` de ese archivo.

Ese comando no imprime los porcentajes, solo genera el archivo. Para verlos en pantalla, este otro lee el `Summary` de la corrida más reciente.

En Windows (cmd o PowerShell):

```shell
powershell -NoProfile -Command "([xml](Get-Content (Get-ChildItem TestResults -Recurse -Filter coverage.opencover.xml | Sort-Object LastWriteTime | Select-Object -Last 1).FullName)).CoverageSession.Summary | Format-List sequenceCoverage, branchCoverage"
```

En Bash (Linux, macOS o Git Bash):

```bash
grep -m1 -oE '(sequenceCoverage|branchCoverage)="[^"]*"' "$(ls -t TestResults/*/coverage.opencover.xml | head -1)"
```

`sequenceCoverage` es la cobertura de líneas y `branchCoverage` la de ramas. El resultado en Windows es:

```text
sequenceCoverage : 99.57
branchCoverage   : 100
```

## CI/CD

Agregué integración y despliegue continuo con GitHub Actions para publicar la API en un hosting:

1. **Sin push directo a `main`**: la rama está protegida y todo cambio entra por una pull request.
2. **Los tests tienen que pasar para integrarse a `main`**: cada pull request corre los tests (`.github/workflows/tests.yml`) y no se puede mergear si fallan.
3. **Despliegue automático**: al mergear una pull request a `main` se vuelven a correr los tests, se publica la API y se sube al hosting (`.github/workflows/deploy.yml`). Las credenciales del hosting están guardadas como secrets del repositorio; no figuran en el código ni en los logs.

Ejemplo de un despliegue: https://github.com/dani-melgarejo/Challenge/actions/runs/52185973076

La API publicada, para probar en "prod", está en http://challengecoto.doasp.net. Por ejemplo:

```bash
curl http://challengecoto.doasp.net/api/sales/reports/total-volume
```

Igual que en local, las ventas se guardan en memoria: se pierden en cada despliegue o cuando el hosting reinicia la aplicación.

## Estructura del proyecto

La solución está organizada en tres capas para separar las responsabilidades:

1. **API / Controllers (`COTO.Factory.Challenge`)**: recibe las solicitudes HTTP y devuelve respuestas. Los controladores usan DTOs y delegan las operaciones a DomainLogic; no acceden directamente a las entidades ni al repositorio.
2. **Lógica de negocio (`COTO.Factory.DomainLogic`)**: contiene los servicios y contratos de aplicación. Valida los datos de entrada y coordina las operaciones de ventas.
3. **Acceso a datos (`COTO.Factory.DataAccess`)**: contiene las entidades y los contratos e implementaciones de repositorio. Actualmente las ventas se guardan en memoria mediante `InMemorySaleRepository`; este almacenamiento es temporal y no persiste al reiniciar la aplicación.

```mermaid
flowchart LR
    Client[Cliente HTTP] --> API["API / Controllers<br/>COTO.Factory.Challenge"]
    API -->|DTOs y llamadas al servicio| Logic["Lógica de negocio<br/>COTO.Factory.DomainLogic"]
    Logic -->|Entidades y repositorios| Data["Acceso a datos<br/>COTO.Factory.DataAccess"]
    Data --> Memory[(Almacenamiento en memoria)]
```

### Patrones utilizados

1. **Arquitectura en capas**: es la estructura descrita arriba, con las dependencias en un solo sentido (API, lógica de negocio y acceso a datos).
2. **Inyección de dependencias**: el controlador y el servicio reciben sus dependencias por constructor y dependen de interfaces, no de implementaciones concretas; el registro está en `Program.cs`. El repositorio de ventas se registra como Singleton porque los datos en memoria tienen que persistir durante toda la vida de la aplicación; el servicio, como Scoped.
3. **Repository (`ISaleRepository`, `ICarRepository`)**: la lógica de negocio no sabe dónde se guardan los datos. Hay un repositorio para las ventas y otro para el catálogo de autos; reemplazar el almacenamiento en memoria por una base de datos es agregar una implementación nueva y cambiar el registro, sin tocar el servicio.
4. **Service Layer (`ISaleService`, `ISaleReportService`)**: el caso de uso completo (validar, calcular el impuesto y guardar la venta) vive en un solo lugar; el controlador solo traduce entre HTTP y el servicio. Los reportes tienen su propio servicio, separado del que registra las ventas.
5. **DTO (`CreateSaleRequestDto`, `SaleCreatedResponseDto`)**: el contrato HTTP no expone las entidades y puede cambiar sin tocar el modelo. Son inmutables: no se pueden heredar ni modificar una vez creados.
6. **Filtro global de excepciones (`BusinessRuleExceptionFilter`)**: traduce los errores de negocio a respuestas HTTP en un único lugar; está detallado en Manejo de errores.
7. **Decorator (`SaleServiceTimingDecorator`, `SaleReportServiceTimingDecorator`, `SaleRepositoryTimingDecorator`, `CarRepositoryTimingDecorator`)**: cada decorador implementa la misma interfaz que la clase real, la envuelve e imprime por consola el tiempo de ejecución de cada método; el servicio y los repositorios no saben que se los mide. La medición está una sola vez, en la clase base `TimingDecorator`, y el registro en `Program.cs` hace que cada interfaz se resuelva con su decorador.
8. **Stub en los tests**: los tests reemplazan un repositorio real por uno falso para simular lo que el almacenamiento en memoria no permite, como un catálogo sin el auto pedido o una falla al guardar. Es posible gracias a la inyección de dependencias y al patrón Repository.

### Manejo de errores

Los errores se manejan con un filtro global de excepciones, de forma que cada capa conserva su responsabilidad:

1. **Lógica de negocio (`COTO.Factory.DomainLogic`)**: cuando la solicitud no cumple una regla, por ejemplo un centro de distribución o un tipo de auto que no existe, lanza una `BusinessRuleException`. No conoce nada de HTTP.
2. **API / Controllers (`COTO.Factory.Challenge`)**: el filtro `BusinessRuleExceptionFilter` atrapa esa excepción y la traduce a un 400 en un único lugar; los controladores no tienen bloques try/catch. También rechaza con un 400 las solicitudes a las que les faltan campos obligatorios.

Cualquier otra excepción se considera una falla interna y responde un 500 genérico, sin exponer detalles. Todas las respuestas de error usan el mismo formato estándar (`ProblemDetails`), así quien consume la API recibe siempre la misma estructura.

### Decisiones técnicas 
Descarté Clean Architecture para simplificar la solución y enfocarme en los requerimientos del challenge; si los requerimientos fueran más complejos, se podría considerar una arquitectura más robusta (como tener pasarela de pagos, manejar stock de sucursales, autenticación, etc.). Hay que tener en cuenta no saltear capas; es muy común que desde los controllers se acceda a la capa de datos como desventaja de esta arquitectura.

También descarté usar CQRS por la complejidad de la misma; me pareció que era hacer sobreingeniería, además de que casi siempre va de la mano con el patrón Mediator (comunicar capas sin que necesariamente se conozcan).

Con respecto a la aplicación de impuestos, opté por generar un modelo de base de datos que contemple el cálculo, ya preparándolo para que se pueda agregar más de un tipo de impuesto, y no usar un patrón Strategy, que quedaría bien para el challenge.

Para el manejo de errores opté por excepciones de negocio con un filtro global y no usar el patrón Result (devolver un objeto con el éxito o el error en lugar de lanzar excepciones). Hay que tener en cuenta que las excepciones no son lo ideal como control de flujo; si hubiera muchas validaciones de negocio, convendría reconsiderarlo.

### Pendientes: cosas no pedidas en el challenge que considero fundamentales

- [ ] **Autenticación**: lo primero es definir un tipo de autenticación, al menos con una API Key.
- [ ] **Paginado y fechas en los reportes**: hacer un GET de registros sin filtros es muy peligroso.
- [ ] **Idempotencia en la creación de ventas**: que varios POST iguales y continuos no generen ventas duplicadas.

### Siguientes pasos

Así seguiría con el proyecto:

1. **Usar un ORM**: reemplazar el almacenamiento en memoria por un ORM, como Entity Framework Core. Gracias al patrón Repository, es agregar una implementación nueva de `ISaleRepository` e `ICarRepository` y cambiar el registro en `Program.cs`, sin tocar los servicios.
2. **Definir qué base de datos usar**: con el ORM ya en su lugar, elegir el motor pasa a ser una decisión de configuración y no de código.
  

