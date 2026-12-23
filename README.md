# Challenge
Challenge para COTO de una API de ventas de automóviles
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
Se descartó Clean Architecture para simplificar la solución y enfocarse en los requerimientos del challenge.
si los requerimientos fueran más complejos, se podría considerar una arquitectura más robusta, como tener pasarela de pagos, manejar stock de sucursales, autenticacion etc. 
a tener en cuenta de no saltear capas, es muy comun que desde los controllers se acceda a la capa de datos
### Crear una venta

`POST /api/Sale` acepta un centro de distribución y un único tipo de auto por venta. No se envían precios, cantidad ni fecha: el precio y la fecha se resuelven en el servicio, y cada venta representa una unidad.

```json
{
  "distributionCenter": "North",
  "carType": "Sedan"
}
```

La respuesta es `201 Created` con el identificador de la venta, la fecha y los totales. El repositorio actual es temporal y en memoria; usa precios de muestra (Sedan 1000, SVU 1500, Offroad 2000 y Sport 2500) y no aplica impuestos. Al conectar persistencia real, esos datos y las reglas de impuestos deben salir del catálogo/configuración de negocio.
