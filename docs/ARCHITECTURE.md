# Technical documentation

[← Back to the README](../README.md) · [Español](ARQUITECTURA.md)

**Contents:** [Backend](#backend) · [Frontend](#frontend) · [Data model](#data-model) · [Main workflows](#main-workflows) · [Design decisions](#design-decisions) · [Limitations](#limitations)

Names in the diagrams are translated into English. The code itself uses Spanish names; the [code samples](../samples/README.md#glossary) include a glossary.

## Backend

An ASP.NET Core API with a simple three-layer structure: controllers, an EF Core context and entities. Concerns shared by several controllers, such as sessions, validation, email, reports and the audit log, live in separate classes.

It exposes 68 endpoints under `/api`. Administrative endpoints require a JWT.

| Group | Endpoints | Responsibility |
|---|:---:|---|
| `/auth`, `/usuarios` | 7 | Sign-in and administrator accounts |
| `/afiliados`, `/carnet` | 7 | Membership applications, approval, card lookup and verification |
| `/eventos` | 17 | Events, registrations, QR codes, attendance and reports |
| `/torneos`, `/partidos` | 9 | Tournaments, matches and standings |
| `/noticias`, `/documentos`, `/clubes`, `/deportes`, `/redes` | 22 | Content and catalogs |
| `/correo`, `/auditoria` | 6 | Email settings, delivery history and audit log |

On startup, the API applies pending migrations and, if the tables are empty, adds eight sports and the first administrator.

## Frontend

A React and TypeScript SPA that contains both the public site and the admin panel. Each page loads its own data through a small shared hook, so there is no global state library.

An Axios client adds the session token and turns API errors into readable messages. The frontend calls `/api` on its own origin, so in production the API can also serve the compiled site.

## Data model

```mermaid
erDiagram
    SPORT ||--o{ MEMBER : practices
    CLUB |o--o{ MEMBER : groups
    SPORT ||--o{ TOURNAMENT : has
    TOURNAMENT ||--o{ MATCH : includes
    SPORT |o--o{ EVENT : categorizes
    EVENT ||--o{ EVENT_FIELD : asks
    EVENT ||--o{ REGISTRATION : receives
    REGISTRATION ||--o{ ANSWER : contains
    EVENT_FIELD ||--o{ ANSWER : answered_by

    MEMBER {
        int Id PK
        string NationalId "unique per sport"
        string Status "Pending, Approved, Rejected"
        string CardNumber
        guid VerificationCode
        bool DataConsent
    }
    EVENT {
        int Id PK
        string Title
        datetime StartsAt
        int Capacity "optional"
        bool IsPublished
    }
    EVENT_FIELD {
        int Id PK
        string Label
        string Type "9 types"
        bool IsRequired
        int Order
    }
    REGISTRATION {
        int Id PK
        string NationalId "unique per event"
        guid Code "used in the QR link"
        datetime AttendedAt
    }
    ANSWER {
        int Id PK
        string Value
    }
    MATCH {
        int Id PK
        string HomeTeam
        string AwayTeam
        int HomeScore
        int AwayScore
    }
```

The diagram shows the main fields only. Seven entities have no relationships and are left out: administrators, news, documents, social links, audit log, email settings and email delivery history.

## Main workflows

### Membership status

```mermaid
stateDiagram-v2
    [*] --> Pending: public application
    Pending --> Approved: card and QR code issued
    Pending --> Rejected
    Approved --> Rejected: card no longer valid
    Rejected --> Approved: card issued or valid again
```

An administrator can permanently delete a membership from any status. Its card then stops working, and the audit log keeps the record number, the masked ID and the reason, if one was given.

### What each person sees after scanning an event QR code

```mermaid
flowchart TD
    Q["QR code scanned"] --> C{"Does the code exist?"}
    C -->|No| X["Not found"]
    C -->|Yes| S{"Signed in as<br/>an administrator?"}
    S -->|No| P["Short name and masked ID"]
    P --> D{"Enters the matching ID?"}
    D -->|Yes| F["Full receipt"]
    D -->|No| N["Details do not match"]
    S -->|Yes| A["Full details"]
    A --> R{"Already checked in?"}
    R -->|No| G["Can record attendance"]
    R -->|Yes| V["Shows the time and who recorded it"]
```

This applies to event registrations. The QR code on a membership card opens a different page, which shows the member's full name, sport, card number and validity, with the ID masked.

### Email

```mermaid
flowchart LR
    A["Request saved"] --> B["Message added to<br/>the in-memory queue"]
    A --> R["Response sent<br/>to the user"]
    B --> C{"Is email enabled?"}
    C -->|No| D["Recorded as not sent"]
    C -->|Yes| E["Delivery attempted"]
    E --> F["Result saved in the history<br/>for 90 days"]
```

The history stores the recipient, subject and result, but not the body of the message.

## Design decisions

| Decision | Reason | Trade-off |
|---|---|---|
| Event QR codes contain only a link with a random code | A photo of the code does not contain personal data | Checking it requires a connection |
| Attendance is recorded with an atomic update | If two people scan at once, only one check-in is recorded | The audit entry is saved in a separate step |
| Email goes through a background queue | The user's response does not depend on the SMTP server | Messages still in the queue are lost if the API restarts |
| QR codes are embedded in the email | They are visible even when remote images are blocked | Slightly larger messages |
| The SMTP password is encrypted with Data Protection | The database alone is not enough to read it | If the keys are lost, the password has to be entered again |
| Standings are calculated on request | They always match the recorded scores | The calculation is repeated on every visit |
| Three layers, without CQRS | Proportionate to the size of the project | Some business rules live in the controllers |

## Limitations

- **Single instance.** Rate limits, email settings and the email queue are held in memory.
- **Email is not retried.** Failed messages stay in the history, but have to be handled by hand.
- **Capacity is not strict under load.** It is checked just before saving, so simultaneous registrations can exceed it.
- **Standings suit team sports**, not individual events such as athletics or swimming.
- **ID validation checks the format and check digit.** It does not confirm that the person exists. Taxpayer numbers (RUC) are accepted for individuals only, not companies.
- **Deletion covers the membership record.** Event registrations are deleted separately, and the email history keeps addresses for 90 days.
- **Administrators all have the same permissions.**
- **No unit tests or continuous integration.**
