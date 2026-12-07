# API de reserva de canchas (Evaluación Final Definitiva)

## Integrantes
- Enzo Gabriel Caballero Crisostomo
- Juan Sebastian Quevedo Briceño
- Jhonatan Jeremy Mautino Antay

## Lenguaje de programación
C# + ASP.NET Core

## Framework
Entity Framework (EF)

## Autenticación
ASP.NET Core Identity + JWT Bearer (roles `Admin` y `Cliente`)

## Base de datos
MySQL

# Contenido

## Modelos definidos
- Cancha
- Cliente
- Reserva

## Estructura
- Modelos
- Repositorios
- Servicios
- Controladores
- DTOs
- Middleware
- Excepciones
- Data (Contexto de BD)

## Migraciones (Entity Framework Core, Code-First)

La base de datos ya no se crea con `EnsureCreated()`. Ahora la estructura se maneja con migraciones
(carpeta `Migrations/`) y la API aplica las pendientes al iniciar con `Database.Migrate()`.

### Primera vez (o al clonar el proyecto)
1. Tener MySQL encendido y la cadena `connMySQL` de `appsettings.json` correcta.
2. Si ya existía la base `bd_reserva_canchas` creada con `EnsureCreated`, borrarla:
   `DROP DATABASE bd_reserva_canchas;` (o `dotnet ef database drop`).
3. `dotnet tool restore` (instala `dotnet-ef` 9.0.0 desde `.config/dotnet-tools.json`).
4. `dotnet run` (aplica la migración `Inicial` y crea las tablas) o `dotnet ef database update`.

### Ciclo de trabajo al cambiar el modelo
1. Cambiar las clases (`Modelos/`) o `ApplicationDbContext`.
2. `dotnet ef migrations add NombreDelCambio`
3. `dotnet ef database update`

### Comandos útiles
| Comando | Qué hace |
|---|---|
| `dotnet ef migrations list` | Lista las migraciones y cuáles están aplicadas |
| `dotnet ef migrations remove` | Borra la última migración (solo si aún no se aplicó) |
| `dotnet ef database update NombreAnterior` | Vuelve la base a una migración anterior |
| `dotnet ef migrations script` | Genera el SQL de las migraciones |

---

## Configuración inicial (usuario administrador y configuración del JWT anteriormente puestos en appsettings.json)

Al iniciar, la API crea los roles `Admin` y `Cliente` y un usuario administrador si todavía no existe
(`Data/InicializadorSeguridad.cs`). Las credenciales del administrador no están en el repositorio y la configuración del JWT no se ubican en appsettings.json, pues estos se guardan con **user-secrets**.

```bash
dotnet user-secrets init

dotnet user-secrets set "Jwt:SecretKey" "clavesecretagenerada"
dotnet user-secrets set "Jwt:Issuer" "ReservaCanchasApi"
dotnet user-secrets set "Jwt:Audience" "ReservaCanchasClientes"
dotnet user-secrets set "Jwt:ExpirationTimeMinutes" 60

dotnet user-secrets set "Admin:Correo" "admin@reservacanchas.com"
dotnet user-secrets set "Admin:Contrasena" "admin1234"
```

- Si faltan estos valores, la API no puede iniciar.
- La contraseña debe cumplir las reglas de Identity (ver [Contraseñas](#contraseñas)).
- La sección `Jwt` de `appsettings.json` define `SecretKey`, `Issuer`, `Audience` y `ExpirationTimeMinutes`
  (60 minutos). En un entorno real, `SecretKey` debe venir de user-secrets o variables de entorno, no del archivo.

---

## Autenticación y roles

| Rol | Cómo se obtiene | Qué puede hacer |
|---|---|---|
| Público (sin token) | — | Consultar canchas y clientes (`GET`) |
| `Cliente` | Todo usuario que se registra en `POST /api/auth/registro` | Crear reservas |
| `Admin` | Se crea al iniciar la API, o lo otorga otro Admin con `POST /api/auth/grant` | Crear, editar y eliminar canchas y clientes; listar, consultar, actualizar y eliminar reservas; otorgar el rol Admin (no puede crear reservas) |

**Cómo usar el token:** hacer login, copiar el valor de `token` y enviarlo en cada petición protegida:

```http
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
```

**Importante**
- Los roles viajan dentro del token. Si a un usuario se le cambian los roles (por ejemplo, con `grant`), debe
  **volver a hacer login** para que su token nuevo los incluya.
- El token expira a los 60 minutos. Pasado ese tiempo, responde 401.
- Un token con el rol equivocado responde **403**, mientras que un token ausente, inválido o vencido responde **401**.

---

## Resumen de endpoints

| Método | Ruta | Acceso | Éxito |
|---|---|---|---|
| POST | `/api/auth/registro` | Público | 201 |
| POST | `/api/auth/login` | Público | 200 |
| GET | `/api/auth/@me` | Token (cualquier rol) | 200 |
| POST | `/api/auth/grant` | Admin | 200 |
| GET | `/api/canchas` | Público | 200 |
| GET | `/api/canchas/buscar` | Público | 200 |
| GET | `/api/canchas/{codigo}` | Público | 200 |
| POST | `/api/canchas` | Admin | 201 |
| PUT | `/api/canchas/{codigo}` | Admin | 200 |
| DELETE | `/api/canchas/{codigo}` | Admin | 204 |
| GET | `/api/clientes` | Público | 200 |
| GET | `/api/clientes/buscar` | Público | 200 |
| GET | `/api/clientes/{codigo}` | Público | 200 |
| GET | `/api/clientes/{codigo}/detalle` | Público | 200 |
| POST | `/api/clientes` | Admin | 201 |
| PATCH | `/api/clientes/{codigo}` | Admin | 200 |
| DELETE | `/api/clientes/{codigo}` | Admin | 204 |
| GET | `/api/reservas` | Admin | 200 |
| GET | `/api/reservas/buscar` | Admin | 200 |
| GET | `/api/reservas/{codigo}` | Admin | 200 |
| POST | `/api/reservas` | Cliente | 201 |
| PATCH | `/api/reservas/{codigo}` | Admin | 200 |
| DELETE | `/api/reservas/{codigo}` | Admin | 204 |

Los códigos de cancha, cliente y reserva tienen el formato `AAA-0000` (3 letras mayúsculas, guion y 4 números),
por ejemplo `CAN-0001`, `CLI-0001`, `RES-0001`.


## Errores de seguridad (401 y 403 sin token válido o sin permiso)

Los genera ASP.NET antes de llegar al controlador y **no traen cuerpo**. El motivo del 401 viene en la
cabecera `WWW-Authenticate` (el texto lo genera ASP.NET, en inglés):

| Situación | Estado | Cabecera / detalle |
|---|---|---|
| No se envía token | 401 | `WWW-Authenticate: Bearer` |
| Token vencido | 401 | `WWW-Authenticate: Bearer error="invalid_token", error_description="The token expired at '...'"` |
| Audiencia o emisor incorrectos | 401 | `WWW-Authenticate: Bearer error="invalid_token", error_description="The audience '...' is invalid"` |
| Token válido pero con rol insuficiente | 403 | Sin cuerpo |

---

## Ejemplos de peticiones y respuestas

Los valores (ids, fechas, token) son ilustrativos.

### Auth

**Registro** — `POST /api/auth/registro` (público)

```json
{
  "correo": "cliente@correo.com",
  "contrasena": "cliente123"
}
```

Respuesta `201 Created` (cabecera `Location: /api/auth/@me`):

```json
{
  "id": "8f3c2a1e-5b7d-4c9a-9e21-0d4f6a7b8c90",
  "correo": "cliente@correo.com"
}
```

**Login** — `POST /api/auth/login` (público)

```json
{
  "correo": "cliente@correo.com",
  "contrasena": "cliente123"
}
```

Respuesta `200 OK`:

```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "expires": "2026-12-02T19:42:07.123Z"
}
```

**Perfil** — `GET /api/auth/@me` (requiere token)

Respuesta `200 OK`:

```json
{
  "id": "8f3c2a1e-5b7d-4c9a-9e21-0d4f6a7b8c90",
  "correo": "cliente@correo.com",
  "roles": ["Cliente"]
}
```

**Otorgar rol Admin** — `POST /api/auth/grant` (Admin)

```json
{
  "correo": "cliente@correo.com"
}
```

Respuesta `200 OK` (el usuario conserva el rol Cliente):

```json
{
  "id": "8f3c2a1e-5b7d-4c9a-9e21-0d4f6a7b8c90",
  "correo": "cliente@correo.com",
  "roles": ["Cliente", "Admin"]
}
```

### Canchas

**Crear cancha** — `POST /api/canchas` (Admin)

```json
{
  "codigo": "CAN-0001",
  "nombre": "Cancha 1",
  "tipo": "Grass sintético",
  "precioTurno": 80.00
}
```

Respuesta `201 Created` (la cancha siempre se crea con estado `Libre`):

```json
{
  "id": 1,
  "codigo": "CAN-0001",
  "nombre": "Cancha 1",
  "tipo": "Grass sintético",
  "precioTurno": 80.00,
  "estado": "Libre"
}
```

**Actualizar cancha** — `PUT /api/canchas/CAN-0001` (Admin). Solo cambia nombre, tipo y precio; el código y el
estado no se modifican.

```json
{
  "nombre": "Cancha Principal VIP",
  "tipo": "Grass sintético premium",
  "precioTurno": 100.00
}
```

Respuesta `200 OK`: la cancha actualizada, con la misma forma del ejemplo anterior.

**Listar todas** — `GET /api/canchas` → `200 OK` con un arreglo de canchas (`[]` si no hay ninguna).

**Eliminar** — `DELETE /api/canchas/CAN-0001` → `204 No Content`, sin cuerpo.

### Clientes

**Registrar cliente** — `POST /api/clientes` (Admin). El `correo` debe ser el del usuario que luego hará las
reservas (ver [Reglas de negocio](#reglas-de-negocio-y-notas)).

```json
{
  "codigo": "CLI-0001",
  "correo": "cliente@correo.com",
  "dni": "12345678",
  "nombre": "John",
  "apellido": "Díaz",
  "telefono": "987654321"
}
```

Respuesta `201 Created`:

```json
{
  "id": 1,
  "codigo": "CLI-0001",
  "correo": "cliente@correo.com",
  "dni": "12345678",
  "nombre": "John",
  "apellido": "Díaz",
  "telefono": "987654321"
}
```

**Actualizar cliente** — `PATCH /api/clientes/CLI-0001` (Admin). Solo cambia nombre, apellido y teléfono.

```json
{
  "nombre": "John Andrés",
  "apellido": "Díaz Gómez",
  "telefono": "912345678"
}
```

Respuesta `200 OK`: el cliente actualizado.

**Detalle de cliente** — `GET /api/clientes/CLI-0001/detalle` (público). Devuelve menos campos que el cliente
completo (sin `id` ni `correo`):

```json
{
  "codigo": "CLI-0001",
  "dni": "12345678",
  "nombre": "John",
  "apellido": "Díaz",
  "telefono": "987654321"
}
```

### Reservas

**Registrar reserva** — `POST /api/reservas` (rol Cliente). **No se envía el código del cliente**: la API toma el
correo del token y busca el cliente registrado con ese correo.

```json
{
  "codigo": "RES-0001",
  "codCancha": "CAN-0001",
  "fecha": "2026-11-01T00:00:00",
  "horaInicio": "18:00:00",
  "estado": "Confirmada",
  "precio": 80.00
}
```

Respuesta `201 Created`:

```json
{
  "id": 1,
  "codigo": "RES-0001",
  "codCliente": "CLI-0001",
  "cliente": "John Díaz",
  "codCancha": "CAN-0001",
  "cancha": "Cancha 1",
  "tipoCancha": "Grass sintético",
  "fecha": "2026-11-01T00:00:00",
  "horaInicio": "18:00:00",
  "estado": "Confirmada",
  "precio": 80.00
}
```

**Actualizar reserva** — `PATCH /api/reservas/RES-0001` (Admin). Solo cambia el estado.

```json
{
  "estado": "Completada"
}
```

Respuesta `200 OK`: la reserva con el estado nuevo, con la misma forma del ejemplo anterior.

### Búsqueda paginada

`GET /api/canchas/buscar`, `GET /api/clientes/buscar` y `GET /api/reservas/buscar` aceptan estos parámetros en la URL:

| Parámetro | Canchas | Clientes | Reservas | Descripción |
|---|:-:|:-:|:-:|---|
| `nombre` | Sí | Sí | No se aplica | Contiene el texto |
| `codigo` | Sí | Sí | Sí | Contiene el texto |
| `orden` | `nombre` (por defecto) o `codigo` | `nombre` (por defecto) o `codigo` | `fecha` (por defecto) o `codigo` | `nombre` y `fecha` ordenan de forma ascendente; `codigo` ordena de forma **descendente** |
| `pagina` | Sí | Sí | Sí | De 1 a 1000 (por defecto 1) |
| `tamano` | Sí | Sí | Sí | De 1 a 50 (por defecto 10) |

Ejemplo: `GET /api/canchas/buscar?nombre=cancha&orden=nombre&pagina=1&tamano=2`

Respuesta `200 OK`:

```json
{
  "datos": [
    {
      "id": 1,
      "codigo": "CAN-0001",
      "nombre": "Cancha 1",
      "tipo": "Grass sintético",
      "precioTurno": 80.00,
      "estado": "Ocupado"
    },
    {
      "id": 2,
      "codigo": "CAN-0002",
      "nombre": "Cancha 2",
      "tipo": "Losa",
      "precioTurno": 50.00,
      "estado": "Libre"
    }
  ],
  "total": 5,
  "pagina": 1,
  "tamanoPagina": 2,
  "totalPaginas": 3
}
```

Si no hay resultados, `datos` es `[]`, `total` es `0` y `totalPaginas` es `0` (la respuesta sigue siendo 200).

---

## Casos de error

### Contraseñas

Al registrarse, la contraseña pasa por dos validaciones:

1. **DTO** (400 con formato de validación): entre 6 y 50 caracteres.
2. **Identity** (400 con formato `mensaje`): debe tener al menos **una minúscula y un dígito**. No se exigen
   mayúsculas ni símbolos. Los mensajes de Identity están en inglés y, si fallan varias reglas, se unen en un solo texto.

Ejemplo con la contraseña `abcdefgh` (sin dígito):

```json
{
  "status": 400,
  "mensaje": "Passwords must have at least one digit ('0'-'9').",
  "fecha": "2026-12-02T18:42:07.1234567"
}
```

La contraseña `123456` también se rechaza: cumple el largo, pero no tiene ninguna minúscula
(`Passwords must have at least one lowercase ('a'-'z').`).

### Auth

| Endpoint | Estado | Cuándo ocurre | `mensaje` |
|---|---|---|---|
| `POST /api/auth/registro` | 400 | Correo vacío o con formato inválido, o contraseña de menos de 6 o más de 50 caracteres | Formato de validación (`errors`) |
| `POST /api/auth/registro` | 400 | La contraseña no cumple las reglas de Identity | Mensaje de Identity (ver arriba) |
| `POST /api/auth/registro` | 409 | El correo ya está registrado | `Ya existe un usuario con ese correo` |
| `POST /api/auth/login` | 400 | Falta el correo o la contraseña, o el correo tiene formato inválido | Formato de validación (`errors`) |
| `POST /api/auth/login` | 401 | Correo inexistente o contraseña incorrecta | `Correo o contraseña incorrectas.` |
| `GET /api/auth/@me` | 401 | No hay token, es inválido o está vencido | Sin cuerpo |
| `POST /api/auth/grant` | 401 / 403 | Sin token / el token no es de un Admin | Sin cuerpo |
| `POST /api/auth/grant` | 404 | El correo no pertenece a ningún usuario | `No existe el usuario con el siguiente correo: {correo}` |
| `POST /api/auth/grant` | 409 | El usuario ya es Admin | `El usuario ya tiene privilegios de Admin.` |

Ejemplo de login incorrecto, `401 Unauthorized`:

```json
{
  "status": 401,
  "mensaje": "Correo o contraseña incorrectas.",
  "fecha": "2026-12-02T18:42:07.1234567"
}
```

> Por seguridad, el mensaje es el mismo si el correo no existe o si la contraseña es incorrecta.

### Canchas

| Endpoint | Estado | Cuándo ocurre | `mensaje` |
|---|---|---|---|
| `GET /api/canchas/{codigo}` | 404 | El código no existe | `No existe una cancha con el código consultado.` |
| `GET /api/canchas/buscar` | 400 | `orden` distinto de `nombre` o `codigo`, `pagina` fuera de 1–1000, o `tamano` fuera de 1–50 | Formato de validación (`errors`) |
| `POST /api/canchas` | 400 | Código sin el formato `AAA-0000`, nombre o tipo de menos de 3 o más de 100 caracteres, o precio fuera de 0–1000 | Formato de validación (`errors`) |
| `POST /api/canchas` | 401 / 403 | Sin token / el token no es de un Admin | Sin cuerpo |
| `POST /api/canchas` | 409 | Ya existe una cancha con ese código | `Ya existe una cancha con el código asignado.` |
| `PUT /api/canchas/{codigo}` | 400 | Nombre, tipo o precio inválidos | Formato de validación (`errors`) |
| `PUT /api/canchas/{codigo}` | 404 | El código no existe | `No existe una cancha con el código asignado.` |
| `DELETE /api/canchas/{codigo}` | 401 / 403 | Sin token / el token no es de un Admin | Sin cuerpo |

### Clientes

| Endpoint | Estado | Cuándo ocurre | `mensaje` |
|---|---|---|---|
| `GET /api/clientes/{codigo}` y `/detalle` | 404 | El código no existe | `No existe un cliente con el código consultado.` |
| `GET /api/clientes/buscar` | 400 | `orden`, `pagina` o `tamano` inválidos | Formato de validación (`errors`) |
| `POST /api/clientes` | 400 | Código sin el formato `AAA-0000`, correo con formato inválido, DNI que no tenga exactamente 8 dígitos, teléfono que no tenga exactamente 9 dígitos, o nombre y apellido de menos de 3 o más de 100 caracteres | Formato de validación (`errors`) |
| `POST /api/clientes` | 401 / 403 | Sin token / el token no es de un Admin | Sin cuerpo |
| `POST /api/clientes` | 409 | Ya existe un cliente con ese código | `Ya existe un cliente con el código asignado.` |
| `PATCH /api/clientes/{codigo}` | 400 | Nombre, apellido o teléfono inválidos | Formato de validación (`errors`) |
| `PATCH /api/clientes/{codigo}` | 404 | El código no existe | `No existe un cliente con el código asignado.` |
| `DELETE /api/clientes/{codigo}` | 401 / 403 | Sin token / el token no es de un Admin | Sin cuerpo |

### Reservas

Al crear una reserva, la API revisa en este orden y se detiene en el primer problema:

| Orden | Estado | Cuándo ocurre | `mensaje` |
|---|---|---|---|
| 0 | 401 / 403 | Sin token / el token no tiene el rol `Cliente` (un Admin tampoco puede reservar) | Sin cuerpo |
| 1 | 400 | Código sin el formato `AAA-0000`, `codCancha` sin ese formato, `estado` vacío o precio fuera de 0–1000 | Formato de validación (`errors`) |
| 2 | 409 | Ya existe una reserva con ese código | `Ya existe un reserva con el código asignado.` |
| 3 | 404 | El correo del token no corresponde a ningún cliente registrado | `El usuario no está vinculado a ningún cliente.` |
| 4 | 404 | La cancha no existe | `La cancha no existe.` |
| 5 | 409 | La cancha ya está en estado `Ocupado` | `La cancha ya se encuentra ocupada.` |

Otros casos de reservas:

| Endpoint | Estado | Cuándo ocurre | `mensaje` |
|---|---|---|---|
| `GET /api/reservas`, `/buscar`, `/{codigo}` | 401 / 403 | Sin token / el token no es de un Admin | Sin cuerpo |
| `GET /api/reservas/{codigo}` | 404 | El código no existe | `No existe una reserva con el código consultado.` |
| `GET /api/reservas/buscar` | 400 | `orden` distinto de `fecha` o `codigo`, `pagina` o `tamano` fuera de rango | Formato de validación (`errors`) |
| `PATCH /api/reservas/{codigo}` | 400 | `estado` vacío | Formato de validación (`errors`) |
| `PATCH /api/reservas/{codigo}` | 404 | El código no existe | `No existe una reserva con el código asignado.` |
| `DELETE /api/reservas/{codigo}` | 401 / 403 | Sin token / el token no es de un Admin | Sin cuerpo |

### Error inesperado (500)

Cualquier fallo no previsto (por ejemplo, la base de datos apagada) responde con un mensaje genérico. El detalle
técnico solo se registra en el log del servidor:

```json
{
  "status": 500,
  "mensaje": "Error inesperado. Intentelo nuevamente.",
  "fecha": "2026-12-02T18:42:07.1234567"
}
```

---

## Reglas de negocio y notas

- **Estados de la cancha:** nace en `Libre`. Al crear una reserva pasa a `Ocupado` y, mientras esté ocupada, no se
  puede reservar de nuevo (409). Actualmente, actualizar o eliminar una reserva **no** devuelve la cancha a `Libre`.
- **Reservas vinculadas al correo:** para reservar, un Admin debe haber registrado antes un cliente con el **mismo
  correo** del usuario autenticado. Si no, la reserva responde 404.
- **Estado de la reserva:** es un texto libre (por ejemplo, `Confirmada` o `Completada`); la API solo exige que no esté vacío.
- **`DELETE` es idempotente:** devuelve 204 aunque el código no exista; no responde 404.
- **Eliminar en cascada:** al eliminar un cliente o una cancha se eliminan también sus reservas (las claves foráneas
  de la migración `Inicial` usan `Cascade`).
- **Fechas y horas:** `fecha` se envía como `2026-11-01T00:00:00` y `horaInicio` como `18:00:00`. El campo `expires`
  del login está en UTC.
- **Nombres de los campos:** las respuestas JSON usan `camelCase` (`precioTurno`, `codCancha`).

---

## Pruebas con Postman

El archivo `ReservaCanchas.postman_collection.json` incluye todos los endpoints, con el token correcto en cada uno
(`{{tokenAdmin}}` o `{{tokenCliente}}`) y una carpeta **Pruebas de permisos** que comprueba los casos 401 y 403.

Orden recomendado:
1. En las variables de la colección, completar `adminCorreo` y `adminContrasena` con los valores de *user-secrets*.
2. **Auth → Login Admin** (guarda el token de admin).
3. **Auth → Registro** y **Auth → Login Cliente** (guarda el token de cliente).
4. Con el admin: **Crear cancha** y **Registrar cliente** (con el mismo correo del usuario registrado).
5. Con el cliente: **Registrar reserva**.
6. Con el admin: gestionar reservas y ejecutar las **Pruebas de permisos**.
