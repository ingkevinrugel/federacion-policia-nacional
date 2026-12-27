<div align="center">

# Federación Policía Nacional

[English](README.md) · **Español**

### Plataforma web de gestión deportiva

**Sitio público, afiliación con carnet digital, eventos con inscripción y asistencia por QR, y panel de administración.**

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![React](https://img.shields.io/badge/React-19-149ECA?logo=react&logoColor=white)
![TypeScript](https://img.shields.io/badge/TypeScript-6-3178C6?logo=typescript&logoColor=white)
![Tailwind CSS](https://img.shields.io/badge/Tailwind_CSS-4-06B6D4?logo=tailwindcss&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-EF_Core_10-A4262C)
![Vite](https://img.shields.io/badge/Vite-8-646CFF?logo=vite&logoColor=white)
![JWT](https://img.shields.io/badge/Auth-JWT_%2B_BCrypt-0b1034)

[Tecnologías](#tecnologías) · [Arquitectura](#arquitectura) · [Funcionalidades](#funcionalidades) · [Seguridad](#seguridad) · [Configuración](#configuración) · [Próximos pasos](#próximos-pasos) · [Documentación técnica](docs/ARQUITECTURA.md) · [Fragmentos de código (en inglés)](samples/README.md)

<img src="docs/img/inicio.jpg" alt="Portada del sitio público" width="900">

</div>

## El proyecto

Una federación deportiva suele gestionar afiliados, eventos y resultados con hojas de cálculo, formularios sueltos y mensajes. Esta plataforma reúne ese trabajo en un solo sistema: el público se informa, solicita su afiliación y se inscribe desde el celular, y la federación administra todo desde un panel.

Está pensada para Ecuador: valida la cédula, trabaja en hora local y pide el consentimiento antes de recoger datos personales, teniendo en cuenta la ley de protección de datos del país (LOPDP).

> [!NOTE]
> **Proyecto de portafolio.** No es un sitio oficial de la Policía Nacional del Ecuador ni de ninguna otra institución. Funciona en un entorno de desarrollo y aún no está publicado. El repositorio contiene documentación, capturas y algunos [fragmentos de código](samples/README.md); el código completo es privado. Todos los datos que se muestran son ficticios.

| 68 | 14 | 16 | 9 |
|:---:|:---:|:---:|:---:|
| endpoints REST | controladores | entidades de datos | tipos de pregunta para formularios |

## Tecnologías

| Área | Tecnología | Para qué se usa |
|---|---|---|
| **API** | ASP.NET Core · .NET 10 · C# | Endpoints REST, reglas de negocio y seguridad |
| **Datos** | SQL Server · EF Core 10 | Modelo Code First con migraciones |
| **Web** | React 19 · TypeScript · Vite | Sitio público y panel en una sola aplicación |
| **Estilos** | Tailwind CSS 4 | Diseño adaptable y colores centralizados |
| **Navegación y HTTP** | React Router · Axios | Rutas y consumo de la API |
| **Autenticación** | JWT · BCrypt | Sesiones y contraseñas de administradores |
| **Reportes** | ClosedXML · QuestPDF | Listas de inscritos en Excel y PDF |
| **Códigos QR** | QRCoder | Carnets, comprobantes y asistencia |
| **Correo** | MailKit | Envíos en segundo plano con plantillas propias |

## Arquitectura

```mermaid
flowchart LR
    V["Visitante o afiliado"] --> W
    A["Administrador"] --> W
    W["Frontend<br/>React 19 + TypeScript"] -->|"REST / JSON + JWT"| API

    subgraph S["Backend · ASP.NET Core (.NET 10)"]
        API["Controladores"] --> N["Servicios<br/>JWT, validaciones, auditoría"]
        API --> EF["EF Core 10"]
        API --> R["Reportes<br/>Excel y PDF"]
        API --> Q["Cola de correo<br/>en segundo plano"]
    end

    EF --> DB[("SQL Server")]
    Q -->|MailKit| SMTP["Servidor SMTP"]
```

**De la inscripción a la asistencia**

```mermaid
sequenceDiagram
    actor P as Participante
    participant W as Web
    participant A as API
    participant C as Correo
    actor S as Personal del evento
    P->>W: Llena el formulario del evento
    W->>A: Envía la inscripción
    A->>A: Valida cédula, cupo, fechas y respuestas
    A-->>W: Comprobante con código QR
    A-)C: Encola la confirmación
    C-)P: Correo con el QR incrustado
    S->>W: Escanea el QR con el celular
    W->>A: Registra la asistencia
    A-->>S: Confirmada, o ya estaba registrada
```

El modelo de datos, los flujos y las decisiones de diseño están en la **[documentación técnica](docs/ARQUITECTURA.md)**. Hay una selección de código del backend en **[fragmentos de código](samples/README.md)** (en inglés).

## Funcionalidades

### Eventos con formulario propio y asistencia por QR

Cada evento tiene sus preguntas, su cupo y sus fechas de inscripción, y todo se define en el panel. Quien se inscribe recibe un comprobante con QR. El día del evento, el personal con sesión iniciada en su celular lo escanea con la cámara y registra la asistencia.

| Constructor de formularios | Inscripción pública |
|:---:|:---:|
| <img src="docs/img/admin-constructor.jpg" alt="Constructor de preguntas de un evento"> | <img src="docs/img/inscripcion.jpg" alt="Formulario público de inscripción"> |
| **Inscritos, asistencia y reportes en Excel y PDF** | **Verificación pública del QR, con datos enmascarados** |
| <img src="docs/img/admin-inscritos.jpg" alt="Lista de inscritos con asistencia"> | <img src="docs/img/verificacion.jpg" alt="Verificación pública de una inscripción"> |

### Afiliación y carnet digital

La solicitud entra como pendiente. Cuando un administrador la aprueba, el sistema genera un carnet numerado con un QR que cualquiera puede escanear para comprobar si es válido. Los menores de 18 años deben indicar los datos de un representante.

| Carnet verificable | Gestión de afiliados |
|:---:|:---:|
| <img src="docs/img/carnet.jpg" alt="Carnet digital con código QR"> | <img src="docs/img/admin-afiliados.jpg" alt="Panel de afiliados"> |

### Torneos y resultados

En deportes por equipos, la tabla de posiciones se calcula con los marcadores cargados en el panel.

<img src="docs/img/posiciones.jpg" alt="Tabla de posiciones y resultados" width="720">

### Adaptada al celular

<p>
<img src="docs/img/movil-inicio.jpg" alt="Portada en celular" width="240">
<img src="docs/img/movil-eventos.jpg" alt="Eventos en celular" width="240">
<img src="docs/img/movil-afiliate.jpg" alt="Formulario de afiliación en celular" width="240">
</p>

### Alcance completo

| Módulo | Público | Panel de administración |
|---|---|---|
| **Eventos** | Lista, inscripción, comprobante con QR, archivo de calendario | Constructor de formularios, cupos, asistencia, Excel y PDF |
| **Afiliados** | Solicitud, consulta y verificación del carnet | Búsqueda, aprobación, rechazo y eliminación definitiva |
| **Torneos** | Calendario, partidos y posiciones | Torneos, partidos y marcadores |
| **Contenido** | Noticias, clubes, documentos y redes sociales | Publicar u ocultar noticias, subir documentos, gestionar clubes y redes |
| **Correo** | Confirmaciones y respuesta a la afiliación, con QR incrustado | Servidor SMTP, envío de prueba e historial |
| **Control** | Política de privacidad (borrador) | Administradores, deportes y auditoría |

## Seguridad

**Lo que ya incluye**

- **Accesos:** contraseñas con BCrypt, política de contraseñas y comprobación de que la cuenta sigue activa en cada petición autenticada.
- **Abuso:** límite de intentos por IP en el inicio de sesión, las solicitudes de afiliación, las inscripciones y la consulta de carnets y comprobantes, más un campo trampa contra bots en los formularios públicos.
- **Datos personales:** consentimiento obligatorio, cédula enmascarada en las verificaciones públicas y eliminación definitiva del registro de un afiliado.
- **Archivos:** se comprueban la extensión, el tamaño y la firma del archivo, y se guardan con nombre aleatorio.
- **Secretos:** la contraseña SMTP guardada en el panel se cifra y la API nunca la devuelve. En producción, la API no arranca con la clave de firma de desarrollo.
- **Navegador:** CSP, `nosniff` y protección contra inclusión en marcos, además de HSTS en producción.
- **Auditoría:** quedan registradas las aprobaciones, eliminaciones, cambios de cuentas y otras acciones sensibles. A los afiliados se los identifica por número de registro y cédula enmascarada, no por nombre.

**Límites conocidos**

- Todos los administradores tienen los mismos permisos, y no hay verificación en dos pasos ni recuperación de contraseña por correo.
- Los límites de intentos y la cola de correo viven en memoria: está pensada para una sola instancia.
- La política de privacidad es un borrador y necesita revisión legal antes de publicar el sitio.

Más detalle en [Limitaciones](docs/ARQUITECTURA.md#limitaciones).

## Configuración

| Para cambiar… | Dónde |
|---|---|
| Las preguntas, el cupo y las fechas de un evento | Panel de administración |
| Los deportes, clubes y redes sociales | Panel de administración |
| El servidor de correo | Panel de administración o variables de entorno |
| El nombre y el contacto de la organización en el sitio | Variables `VITE_*`, que se aplican al compilar el frontend |
| Los colores del sitio | Variables de tema en una sola hoja de estilos (los correos llevan su propia paleta) |

## Pruebas

Todavía no hay pruebas unitarias ni integración continua. Varios scripts, que se ejecutan a mano, recorren la API real: afiliaciones, eventos, cupos, torneos, códigos QR, configuración de correo, envíos y plantillas. Cubren permisos, validaciones, duplicados, e inscripciones y escaneos simultáneos.

## Próximos pasos

Mejoras previstas o posibles que aún no están hechas:

- [ ] Publicación en Azure con dominio propio
- [ ] Pruebas unitarias e integración continua
- [ ] Vigencia y renovación anual del carnet
- [ ] Roles de administrador y recuperación de contraseña
- [ ] Pagos de afiliación en línea

## Código fuente

El código completo está en un repositorio privado. Si quieres revisarlo como parte de un proceso de selección, escríbeme a través de [mi perfil de GitHub](https://github.com/ingkevinrugel) y coordinamos el acceso o una demostración.

## Autor

**Kevin Rugel** · [@ingkevinrugel](https://github.com/ingkevinrugel)

Dirección visual inspirada en [fede.ec](https://fede.ec). Fotografías de Wikimedia Commons, con autoría y licencias en [`credits.json`](docs/credits.json).

## Licencia

© 2026 Kevin Rugel. Todos los derechos reservados. Consulta [LICENSE](LICENSE). Las fotografías, librerías, nombres y marcas de terceros pertenecen a sus titulares y conservan sus licencias.
