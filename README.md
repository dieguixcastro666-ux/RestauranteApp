# Sistema de Gestión de Restaurante

Proyecto final de la cátedra **Programación I**, Universidad Salvadoreña Alberto Masferrer (USAM). Docente: Ing. Guillermo Antonio Pérez Mancía.

## Descripción

Aplicación de escritorio para administrar un restaurante: menú de productos organizado por categorías, control de mesas, toma de pedidos, cobro con recibo y reportes de ventas.

## Tecnologías

- C# con Windows Forms en .NET 8
- SQL Server (Express) con ADO.NET (`Microsoft.Data.SqlClient`), sin Entity Framework
- Visual Studio 2022 y SQL Server Management Studio

## Funcionalidades

- **Categorías y productos:** alta, edición y eliminación con validaciones (nombres únicos, precios mayores que cero).
- **Mesas:** alta, eliminación y liberación; se muestran libres u ocupadas.
- **Pedidos:** se elige una mesa, se agregan productos con cantidad y se calcula el total. Un pedido abierto se puede retomar y modificar.
- **Cobro:** pago en efectivo (con cálculo de cambio) o tarjeta, recibo de pago y liberación automática de la mesa.
- **Reportes:** ventas por fecha y productos más vendidos.
- No se aplican impuestos (IVA): solo subtotal y total.

## Estructura del proyecto

- `Modelos/`: clases del dominio (Categoria, Producto, Mesa, Pedido, DetallePedido, Pago) con encapsulamiento y validaciones.
- `Datos/`: acceso a SQL Server con consultas parametrizadas y transacciones.
- `Formularios/`: interfaz de usuario (menú principal, categorías, productos, mesas, pedidos, cobro y reportes).
- `BaseDatos/`: script SQL para crear la base de datos.

## Cómo ejecutarlo

1. Instalar Visual Studio 2022 con la carga de trabajo de escritorio de .NET, y SQL Server Express.
2. Ejecutar el script `BaseDatos/01_CrearBaseDatos.sql` en SQL Server Management Studio. Crea la base `RestauranteDB` con datos de prueba.
3. Revisar la cadena de conexión en `Datos/Conexion.cs`. Por defecto usa `localhost\SQLEXPRESS` con autenticación de Windows.
4. Abrir la solución en Visual Studio y ejecutar con **F5**.

## Autores

- Diego Ezequiel Portillo Castro
- Josue Edenilson Del Cid Chevez