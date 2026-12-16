# VentasPro ERP — Sistema de Gestión Comercial, Pedidos, Stock y Caja

Backend y sistema de gestión empresarial desarrollado en **C# / .NET (ASP.NET Core & Entity Framework Core)** conectado a **Microsoft SQL Server**, diseñado para administrar pedidos multicanal, control de stock con recetas e insumos, movimientos de caja, pagos parciales y auditoría de operaciones.

## Modelo de Datos (DER — 13 Entidades)
![Diagrama Entidad-Relación](Diagrama%20sin%20título.drawio.png)

* **Seguridad y Auditoría:** `ROL`, `USUARIO`, `LOG_AUDITORIA`
* **Ventas, Canales y Caja:** `CLIENTE`, `PLATAFORMA`, `PEDIDO`, `DETALLE_PEDIDO`, `PAGO`, `CAJA`
* **Catálogo, Recetas y Stock:** `PRODUCTO`, `INSUMO`, `RECETA_DETALLE`, `MOVIMIENTO_STOCK`

*(El script completo de creación de base de datos y relaciones se encuentra en [`VentasPro_ERP_Schema.sql`](VentasPro_ERP_Schema.sql)).*

## Estructura de la Solución (`MeltPizza.slnx`)
* **`MeltPizza.API`:** Controladores REST, configuración de autenticación JWT, middleware centralizado de excepciones y documentación Swagger/Scalar.
* **`MeltPizza.BLL`:** Servicios de lógica de negocio, validaciones de estado, cálculo de recetas/stock y manejo transaccional (*Unit of Work*).
* **`MeltPizza.DAL`:** Contexto de Entity Framework Core, repositorios, mapeos y acceso a SQL Server.
* **`MeltPizza.Entity`:** Entidades de dominio correspondientes a las 13 tablas del modelo relacional.

## Tecnologías Utilizadas
* **Backend:** C#, .NET, ASP.NET Core, Entity Framework Core
* **Base de Datos:** Microsoft SQL Server (T-SQL)
* **Seguridad y Calidad:** JWT, BCrypt (`PasswordHash`), Unit of Work, Manejo global de excepciones
* **Modelado:** UML, DER (Draw.io)

## Estado del Proyecto y Próximas Mejoras (Roadmap)
🚧 **En desarrollo activo** — El núcleo del backend (API REST, modelo relacional de 13 entidades, control de recetas/stock, caja y auditoría) se encuentra funcional y en constante evolución.

* **Próximas implementaciones:**
  * Módulo de compras a proveedores y reposición automática por punto de pedido.
  * Pruebas unitarias y de integración automatizadas (`xUnit`).
  * Despliegue en entorno productivo (*Docker* / nube) y conexión con interfaz web frontend.
