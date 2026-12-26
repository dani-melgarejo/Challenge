# Challenge
Challenge para COTO de una API de ventas de automóviles

[![Tests](https://github.com/dani-melgarejo/Challenge/actions/workflows/tests.yml/badge.svg)](https://github.com/dani-melgarejo/Challenge/actions/workflows/tests.yml)
[![codecov](https://codecov.io/gh/dani-melgarejo/Challenge/branch/main/graph/badge.svg)](https://codecov.io/gh/dani-melgarejo/Challenge)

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

### Decisiones técnicas 
Se descartó Clean Architecture para simplificar la solución y enfocarse en los requerimientos del challenge.
si los requerimientos fueran más complejos, se podría considerar una arquitectura más robusta, como tener pasarela de pagos, manejar stock de sucursales, autenticacion etc. 
a tener en cuenta de no saltear capas, es muy común que desde los controllers se acceda a la capa de datos como contra de esta arquitectura
tambien descarte usar CQRS por la complejidad de la misma me pareció que era hacer sobreingenieria, ademas que casi siempre va de la mano con el patron Mediator (comunicar capas sin que necesariamente se conozcan) 
Con respecto a la aplicación de impuestos opte por generar un modelo de base de datos que contemple el cálculo, ya preparandolo para que se pueda agregar mas de un tipo de impuestos, y no usar un patrón Strategy que quedaria bien para el challenge
  

