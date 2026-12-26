# Challenge
Challenge para COTO de una API de ventas de automóviles

[![Tests](https://github.com/dani-melgarejo/Challenge/actions/workflows/tests.yml/badge.svg)](https://github.com/dani-melgarejo/Challenge/actions/workflows/tests.yml)
![Cobertura](./coverage.svg)
<!-- coverage-summary --> Cobertura de lineas: **100%**. Ramas: **100%**. Tests: **4** aprobados, **0** fallidos, **0** omitidos.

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
Descarté Clean Architecture para simplificar la solución y enfocarme en los requerimientos del challenge; si los requerimientos fueran más complejos, se podría considerar una arquitectura más robusta (como tener pasarela de pagos, manejar stock de sucursales, autenticación, etc.). Hay que tener en cuenta no saltear capas; es muy común que desde los controllers se acceda a la capa de datos como desventaja de esta arquitectura.

También descarté usar CQRS por la complejidad de la misma; me pareció que era hacer sobreingeniería, además de que casi siempre va de la mano con el patrón Mediator (comunicar capas sin que necesariamente se conozcan).

Con respecto a la aplicación de impuestos, opté por generar un modelo de base de datos que contemple el cálculo, ya preparándolo para que se pueda agregar más de un tipo de impuesto, y no usar un patrón Strategy, que quedaría bien para el challenge.
  

