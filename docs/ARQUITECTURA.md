# Documentación técnica

[← Volver al inicio](../README.es.md) · [English](ARCHITECTURE.md)

**Contenido:** [Backend](#backend) · [Frontend](#frontend) · [Modelo de datos](#modelo-de-datos) · [Flujos principales](#flujos-principales) · [Decisiones de diseño](#decisiones-de-diseño) · [Limitaciones](#limitaciones)

## Backend

Una API en ASP.NET Core con una estructura simple de tres capas: controladores, contexto de EF Core y entidades. Lo que comparten varios controladores, como las sesiones, las validaciones, el correo, los reportes y la auditoría, vive en clases aparte.

Expone 68 endpoints bajo `/api`. Los de administración exigen un JWT.

| Grupo | Endpoints | Responsabilidad |
|---|:---:|---|
| `/auth`, `/usuarios` | 7 | Inicio de sesión y cuentas de administradores |
| `/afiliados`, `/carnet` | 7 | Solicitudes de afiliación, aprobación, consulta y verificación del carnet |
| `/eventos` | 17 | Eventos, inscripciones, QR, asistencia y reportes |
| `/torneos`, `/partidos` | 9 | Torneos, partidos y posiciones |
| `/noticias`, `/documentos`, `/clubes`, `/deportes`, `/redes` | 22 | Contenido y catálogos |
| `/correo`, `/auditoria` | 6 | Configuración del correo, historial de envíos y auditoría |

Al arrancar, la API aplica las migraciones pendientes y, si las tablas están vacías, agrega ocho deportes y el primer administrador.

## Frontend

Una SPA en React y TypeScript que contiene el sitio público y el panel de administración. Cada página carga sus propios datos con un pequeño hook compartido, sin librería de estado global.

Un cliente de Axios agrega el token de sesión y convierte los errores de la API en mensajes legibles. El frontend llama a `/api` en su mismo origen, así que en producción la API también puede servir el sitio compilado.

## Modelo de datos

```mermaid
erDiagram
    DEPORTE ||--o{ AFILIADO : practica
    CLUB |o--o{ AFILIADO : agrupa
    DEPORTE ||--o{ TORNEO : organiza
    TORNEO ||--o{ PARTIDO : incluye
    DEPORTE |o--o{ EVENTO : clasifica
    EVENTO ||--o{ CAMPO_EVENTO : pregunta
    EVENTO ||--o{ INSCRIPCION : recibe
    INSCRIPCION ||--o{ RESPUESTA : contiene
    CAMPO_EVENTO ||--o{ RESPUESTA : responde

    AFILIADO {
        int Id PK
        string Cedula "única por deporte"
        string Estado "Pendiente, Aprobado, Rechazado"
        string NumeroCarnet
        guid CodigoVerificacion
        bool ConsentimientoDatos
    }
    EVENTO {
        int Id PK
        string Titulo
        datetime FechaInicio
        int CupoMaximo "opcional"
        bool Publicado
    }
    CAMPO_EVENTO {
        int Id PK
        string Etiqueta
        string Tipo "9 tipos"
        bool Obligatorio
        int Orden
    }
    INSCRIPCION {
        int Id PK
        string Cedula "única por evento"
        guid Codigo "va en el enlace del QR"
        datetime AsistioEn
    }
    RESPUESTA {
        int Id PK
        string Valor
    }
    PARTIDO {
        int Id PK
        string Local
        string Visitante
        int PuntosLocal
        int PuntosVisitante
    }
```

El diagrama muestra solo los campos principales. Quedan fuera siete entidades sin relaciones: `Usuario`, `Noticia`, `Documento`, `RedSocial`, `Auditoria`, `ConfiguracionCorreo` y `EnvioCorreo`.

## Flujos principales

### Estado de una afiliación

```mermaid
stateDiagram-v2
    [*] --> Pendiente: solicitud pública
    Pendiente --> Aprobado: genera carnet y QR
    Pendiente --> Rechazado
    Aprobado --> Rechazado: el carnet deja de ser válido
    Rechazado --> Aprobado: carnet nuevo o válido otra vez
```

Un administrador puede eliminar definitivamente una afiliación en cualquier estado. Su carnet deja de funcionar y la auditoría conserva el número de registro, la cédula enmascarada y el motivo, si se indicó.

### Qué ve cada persona al escanear el QR de un evento

```mermaid
flowchart TD
    Q["Escaneo del QR"] --> C{"¿El código existe?"}
    C -->|No| X["No encontrado"]
    C -->|Sí| S{"¿Sesión de<br/>administrador?"}
    S -->|No| P["Nombre corto y cédula enmascarada"]
    P --> D{"¿Escribe la cédula correcta?"}
    D -->|Sí| F["Comprobante completo"]
    D -->|No| N["Los datos no coinciden"]
    S -->|Sí| A["Detalle completo"]
    A --> R{"¿Ya asistió?"}
    R -->|No| G["Puede registrar la asistencia"]
    R -->|Sí| V["Muestra la hora y quién la registró"]
```

Esto vale para las inscripciones a eventos. El QR del carnet abre otra página, que muestra el nombre completo del afiliado, su deporte, el número de carnet y si está vigente, con la cédula enmascarada.

### Correo

```mermaid
flowchart LR
    A["Solicitud guardada"] --> B["Mensaje en la cola<br/>en memoria"]
    A --> R["Respuesta<br/>al usuario"]
    B --> C{"¿El correo está activado?"}
    C -->|No| D["Consta como no enviado"]
    C -->|Sí| E["Intento de envío"]
    E --> F["Resultado en el historial<br/>durante 90 días"]
```

El historial guarda el destinatario, el asunto y el resultado, pero no el cuerpo del mensaje.

## Decisiones de diseño

| Decisión | Motivo | Contrapartida |
|---|---|---|
| El QR de un evento contiene solo un enlace con un código aleatorio | Una foto del código no contiene datos personales | Para comprobarlo hace falta conexión |
| La asistencia se registra con una actualización atómica | Si dos personas escanean a la vez, solo se registra una vez | La auditoría se guarda en un paso aparte |
| El correo sale por una cola en segundo plano | La respuesta al usuario no depende del servidor SMTP | Si la API se reinicia, se pierden los mensajes que seguían en la cola |
| El QR va incrustado en el correo | Se ve aunque el cliente bloquee imágenes remotas | Mensajes un poco más pesados |
| La contraseña SMTP se cifra con Data Protection | La base de datos por sí sola no basta para leerla | Si se pierden las claves, hay que volver a escribirla |
| Las posiciones se calculan en cada consulta | Siempre coinciden con los marcadores cargados | El cálculo se repite en cada visita |
| Tres capas, sin CQRS | Es proporcional al tamaño del proyecto | Parte de las reglas vive en los controladores |

## Limitaciones

- **Una sola instancia.** Los límites de intentos, la configuración del correo y la cola de envíos viven en memoria.
- **El correo no se reintenta.** Los envíos fallidos quedan en el historial, pero hay que atenderlos a mano.
- **El cupo no es estricto con mucha carga.** Se comprueba justo antes de guardar, así que varias inscripciones simultáneas pueden superarlo.
- **La tabla de posiciones sirve para deportes por equipos**, no para pruebas individuales como atletismo o natación.
- **La validación de la cédula revisa el formato y el dígito verificador.** No confirma que la persona exista. El RUC se acepta solo para personas naturales, no para empresas.
- **La eliminación cubre el registro de afiliación.** Las inscripciones a eventos se eliminan aparte, y el historial de correo conserva las direcciones 90 días.
- **Todos los administradores tienen los mismos permisos.**
- **No hay pruebas unitarias ni integración continua.**
