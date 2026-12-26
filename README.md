# hotelExtrados

Aplicación de consola en C# para gestionar reservas de un hotel: login con roles, alta de clientes, consulta de habitaciones y registro de reservas sobre SQL Server.

Fue el trabajo final de la etapa de objetos de una capacitación, hecho en enero de 2023 y corregido en diciembre de 2026. Es un **proyecto de aprendizaje y quedó incompleto**: la sección [Estado del proyecto](#estado-del-proyecto) detalla qué falta.

## Funciones por rol

**Acceso**

- Registro de usuario con elección de rol (Aap o Admin).
- Login. Las contraseñas se guardan hasheadas con BCrypt.

**Aap (atención al público)**

- Listar las habitaciones con sus características: camas, VIP o normal, TV, cochera, desayuno, servicio a la habitación e hidromasaje.
- Listar las habitaciones con precio por noche y estado.
- Dar de alta clientes (DNI, nombre, apellido y email).
- Reservar una habitación para un cliente hasta una fecha. La habitación pasa a estado `Ocupado` y se libera al vencer la reserva, la próxima vez que alguien entra al menú de Aap.

**Admin**

- Solo está el menú, con "agregar habitación" y "cambiar estado de una habitación". Ninguna de las dos opciones está implementada.

## Stack

- C# y .NET Framework 4.8 (aplicación de consola)
- SQL Server, con procedimientos almacenados
- [Dapper](https://github.com/DapperLib/Dapper) 2.0.123 para el acceso a datos
- [BCrypt.Net-Next](https://github.com/BcryptNet/bcrypt.net) 4.0.3 para las contraseñas

## Estructura

```
hotelExtrados.sln
hotelExtrados/
├── Program.cs               Punto de entrada
├── App.config               Cadena de conexión
├── Views/                   Menús de consola: Menu, MenuAap, MenuAdmin
├── Business/Services/       Login_Register, Aap y Admin (vacía)
├── Data/Models/             Room, Client, Booking, Book_details, UserControl
└── SqlServer/               Scripts de tablas, datos y procedimientos (.txt)
```

## Modelo de datos

| Tabla | Contenido | Relación |
|---|---|---|
| `listUser` | Usuarios, hash y salt de la contraseña, rol | |
| `room` | Número, camas, precio por noche, estado | |
| `room_status` | Características de la habitación | `room` |
| `booking_client` | Clientes; la clave primaria es el DNI (8 dígitos) | |
| `booking_room` | Reserva: habitación y cliente | `room`, `booking_client` |
| `book_details` | Fechas de inicio y fin de la reserva | `booking_room` |

### Procedimientos almacenados que usa la aplicación

| Procedimiento | Qué hace | Script |
|---|---|---|
| `newUserRegister` | Crea un usuario | `sql_Procedure_Register.txt` |
| `showListRoom` | Lista habitaciones y características | `sql_Procedure_ShowListRoom.txt` |
| `showListRoomStatus` | Lista habitaciones, precio y estado | `sql_Procedure_ShowListStatusRoom.txt` |
| `newClient_booking_Client` | Crea un cliente | `sql_Procedure_NewClient.txt` |
| `newBook` | Crea la reserva | `sql_Procedure_NewBook.txt` |
| `newBookDetails` | Guarda las fechas de la reserva | `sql_Procedure_NewBookDetails.txt` |

El login, la búsqueda de clientes y habitaciones, y los cambios de estado de las habitaciones usan consultas SQL parametrizadas desde el código.

## Cómo correrlo

### Requisitos

- Windows con Visual Studio y el paquete de desarrollo de .NET Framework 4.8
- SQL Server y un cliente para ejecutar los scripts, como SQL Server Management Studio

### 1. Base de datos

Crear la base, que no está incluida en los scripts:

```sql
CREATE DATABASE hotelExtrados;
```

Ejecutar los archivos de `hotelExtrados/SqlServer/` en este orden:

1. `sql_Create_tableRoom.txt`
2. `sql_Create_tableUser.txt`
3. `sql_Alter_booking_client.txt`
4. `sql_InsertRoom_RoomStatus.txt`
5. `sql_Procedure_NewClient.txt`
6. `sql_Procedure_ShowListStatusRoom.txt`
7. `sql_Procedure_Register.txt`
8. `sql_Procedure_ShowListRoom.txt`
9. `sql_Procedure_NewBook.txt`
10. `sql_Procedure_NewBookDetails.txt`

`sql_Procedure_Transation.txt` es un borrador: da error al ejecutarse y la aplicación no lo usa.

### 2. Cadena de conexión

En `hotelExtrados/App.config`, reemplazar la cadena `hotelExtrados` por la del servidor propio. Por ejemplo, con autenticación de Windows:

```xml
<add name="hotelExtrados" connectionString="Server=localhost;Database=hotelExtrados;Integrated Security=True" />
```

### 3. Compilar y ejecutar

Abrir `hotelExtrados.sln` en Visual Studio, restaurar los paquetes NuGet y ejecutar con F5.

## Estado del proyecto

El circuito principal funciona: registro, login, alta de cliente y reserva. Limitaciones conocidas:

- El menú de Admin no tiene acciones implementadas.
- Cualquiera puede registrarse como Admin.
- El nombre de usuario puede repetirse y la contraseña se ve al escribirla.
- Después de cada operación hay que volver a abrir la aplicación.
- No tiene tests automatizados.
