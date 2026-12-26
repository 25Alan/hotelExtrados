# hotelExtrados

Aplicación de consola en C# para gestionar reservas de un hotel: login con roles, alta de clientes, consulta de habitaciones y registro de reservas sobre SQL Server.

Fue el trabajo final de la etapa de objetos de una capacitación, hecho en enero de 2023. Es un **proyecto de aprendizaje y quedó incompleto**: la sección [Estado del proyecto](#estado-del-proyecto) detalla qué falta.

## Funciones por rol

**Acceso**

- Registro de usuario con elección de rol (Aap o Admin).
- Login. Las contraseñas se guardan hasheadas con BCrypt.

**Aap (atención al público)**

- Listar las habitaciones con sus características: camas, VIP o normal, TV, cochera, desayuno, servicio a la habitación e hidromasaje.
- Listar las habitaciones con precio por noche y estado.
- Dar de alta clientes (DNI, nombre, apellido y email).
- Reservar una habitación para un cliente hasta una fecha. La habitación pasa a estado `Ocupado`.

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
| `newBook` | Crea la reserva | **No está en el repositorio** |
| `newBookDetails` | Guarda las fechas de la reserva | **No está en el repositorio** |

El login, la búsqueda de clientes y habitaciones y el cambio a `Ocupado` usan consultas SQL parametrizadas desde el código.

## Cómo correrlo

> Con los scripts del repositorio se pueden crear las tablas, los datos de prueba y cuatro de los seis procedimientos. Para usar la aplicación de punta a punta hay que resolver además lo que figura en [Estado del proyecto](#estado-del-proyecto).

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
7. `sql_Procedure_Register.txt` (cambiar antes `ALTER PROCEDURE` por `CREATE PROCEDURE`)
8. `sql_Procedure_ShowListRoom.txt` (el mismo cambio)

`sql_Procedure_Transation.txt` es un borrador: da error al ejecutarse y la aplicación no lo usa.

### 2. Cadena de conexión

En `hotelExtrados/App.config`, reemplazar la cadena `hotelExtrados` por la del servidor propio. Por ejemplo, con autenticación de Windows:

```xml
<add name="hotelExtrados" connectionString="Server=localhost;Database=hotelExtrados;Integrated Security=True" />
```

### 3. Compilar y ejecutar

Abrir `hotelExtrados.sln` en Visual Studio, restaurar los paquetes NuGet y ejecutar con F5.

## Estado del proyecto

Lo que impide usarlo completo con lo que hay en el repositorio:

- Faltan los scripts de `newBook` y `newBookDetails`, así que no se pueden registrar reservas.
- El registro de usuarios falla: `listUser` tiene una columna `password_User` obligatoria que `newUserRegister` no completa.
- El menú inicial pasa siempre por el login, incluso al elegir "Register". Con la base vacía no se puede crear el primer usuario desde la aplicación.

Otras limitaciones conocidas:

- El control de acceso no es correcto: con una contraseña equivocada igual se muestra el menú de Admin, que no tiene acciones implementadas.
- No se valida lo que se ingresa por teclado ni se controla si la habitación ya está ocupada.
- Las habitaciones no vuelven a `Disponible` al terminar la reserva.
- En los datos de prueba, las características de las habitaciones 106 en adelante quedaron asignadas a la 105.
- `showListRoom` no devuelve la columna de TV, por lo que siempre aparece como `False`.
- No tiene tests automatizados.
