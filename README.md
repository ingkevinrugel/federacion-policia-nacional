<div align="center">

# Federación Policía Nacional

**English** · [Español](README.es.md)

### Sports federation management platform

**Public website, memberships with a digital card, event registration with QR check-in, and an admin panel.**

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![React](https://img.shields.io/badge/React-19-149ECA?logo=react&logoColor=white)
![TypeScript](https://img.shields.io/badge/TypeScript-6-3178C6?logo=typescript&logoColor=white)
![Tailwind CSS](https://img.shields.io/badge/Tailwind_CSS-4-06B6D4?logo=tailwindcss&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-EF_Core_10-A4262C)
![Vite](https://img.shields.io/badge/Vite-8-646CFF?logo=vite&logoColor=white)
![JWT](https://img.shields.io/badge/Auth-JWT_%2B_BCrypt-0b1034)

[Tech stack](#tech-stack) · [Architecture](#architecture) · [Features](#features) · [Security](#security) · [Configuration](#configuration) · [Next steps](#next-steps) · [Technical documentation](docs/ARCHITECTURE.md) · [Code samples](samples/README.md)

<img src="docs/img/inicio.jpg" alt="Home page of the public website" width="900">

</div>

## About the project

Sports federations often keep track of members, events and results across spreadsheets, one-off forms and chat messages. This platform brings that work into one system: people can follow the news, apply for membership and sign up for events from their phones, while staff run everything from an admin panel.

It is designed for Ecuador. It validates national ID numbers, works in local time and asks for consent before collecting personal data, with the country's data protection law (LOPDP) in mind.

> [!NOTE]
> **Portfolio project.** This is not an official website of the National Police of Ecuador (Policía Nacional del Ecuador) or of any other institution. It runs in a development environment and has not been deployed yet. The repository contains documentation, screenshots and a few [code samples](samples/README.md); the full source code is private. The interface is in Spanish, the language of its intended users, and all data shown is fictitious.

| 68 | 14 | 16 | 9 |
|:---:|:---:|:---:|:---:|
| REST endpoints | controllers | data entities | question types for event forms |

## Tech stack

| Area | Technology | Purpose |
|---|---|---|
| **API** | ASP.NET Core · .NET 10 · C# | REST endpoints, business rules and security |
| **Data** | SQL Server · EF Core 10 | Code First model with migrations |
| **Web** | React 19 · TypeScript · Vite | Public site and admin panel in a single application |
| **Styling** | Tailwind CSS 4 | Responsive layout and centralized theme colors |
| **Routing and HTTP** | React Router · Axios | Navigation and API calls |
| **Authentication** | JWT · BCrypt | Administrator sessions and password hashing |
| **Reports** | ClosedXML · QuestPDF | Registration lists in Excel and PDF |
| **QR codes** | QRCoder | Membership cards, registration receipts and check-in |
| **Email** | MailKit | Background delivery with custom templates |

## Architecture

```mermaid
flowchart LR
    V["Visitor or member"] --> W
    A["Administrator"] --> W
    W["Frontend<br/>React 19 + TypeScript"] -->|"REST / JSON + JWT"| API

    subgraph S["Backend · ASP.NET Core (.NET 10)"]
        API["Controllers"] --> N["Services<br/>JWT, validation, audit log"]
        API --> EF["EF Core 10"]
        API --> R["Reports<br/>Excel and PDF"]
        API --> Q["Background<br/>email queue"]
    end

    EF --> DB[("SQL Server")]
    Q -->|MailKit| SMTP["SMTP server"]
```

**From registration to check-in**

```mermaid
sequenceDiagram
    actor P as Participant
    participant W as Web
    participant A as API
    participant E as Email
    actor S as Event staff
    P->>W: Fills in the event form
    W->>A: Submits the registration
    A->>A: Validates ID, capacity, dates and answers
    A-->>W: Receipt with a QR code
    A-)E: Queues the confirmation
    E-)P: Email with the QR code embedded
    S->>W: Scans the QR code with a phone
    W->>A: Records attendance
    A-->>S: Confirmed, or already checked in
```

The data model, workflows and design decisions are covered in the **[technical documentation](docs/ARCHITECTURE.md)**. Selected backend code is available in **[code samples](samples/README.md)**.

## Features

### Events with custom forms and QR check-in

Each event has its own questions, capacity and registration window, all set from the admin panel. Participants get a receipt with a QR code. On the day, staff signed in on their phones scan it with the camera and record attendance.

| Form builder | Public registration |
|:---:|:---:|
| <img src="docs/img/admin-constructor.jpg" alt="Question builder for an event form"> | <img src="docs/img/inscripcion.jpg" alt="Public event registration form"> |
| **Registrations, attendance, and Excel and PDF reports** | **Public QR verification with masked data** |
| <img src="docs/img/admin-inscritos.jpg" alt="Registration list with attendance"> | <img src="docs/img/verificacion.jpg" alt="Public verification of a registration"> |

### Membership and digital card

Applications start as pending. Once an administrator approves one, the system issues a numbered card with a QR code that anyone can scan to check whether it is valid. Applicants under 18 must provide a guardian's details.

| Verifiable card | Member management |
|:---:|:---:|
| <img src="docs/img/carnet.jpg" alt="Digital membership card with a QR code"> | <img src="docs/img/admin-afiliados.jpg" alt="Member management in the admin panel"> |

### Tournaments and results

For team sports, standings are calculated from the match scores entered in the admin panel.

<img src="docs/img/posiciones.jpg" alt="Standings and match results" width="720">

### Mobile-friendly

<p>
<img src="docs/img/movil-inicio.jpg" alt="Home page on a phone" width="240">
<img src="docs/img/movil-eventos.jpg" alt="Events on a phone" width="240">
<img src="docs/img/movil-afiliate.jpg" alt="Membership application form on a phone" width="240">
</p>

### Full scope

| Module | Public site | Admin panel |
|---|---|---|
| **Events** | Listing, registration, receipt with QR code, calendar file | Form builder, capacity, attendance, Excel and PDF reports |
| **Members** | Application, card lookup and verification | Search, approval, rejection and permanent deletion |
| **Tournaments** | Calendar, matches and standings | Tournaments, matches and scores |
| **Content** | News, clubs, documents and social links | Publish or hide news, upload documents, manage clubs and social links |
| **Email** | Confirmations and membership decisions, with embedded QR codes | SMTP settings, test message and delivery history |
| **Oversight** | Privacy policy (draft) | Administrators, sports and audit log |

## Security

**What is in place**

- **Access:** passwords hashed with BCrypt, a password policy, and a check on every authenticated request that the account is still active.
- **Abuse prevention:** per-IP rate limits on sign-in, membership applications, event registrations, and card and receipt lookups, plus a honeypot field on public forms.
- **Personal data:** required consent, masked ID numbers on public verification pages, and permanent deletion of membership records.
- **File uploads:** extension, size and file signature are checked, and files are stored under random names.
- **Secrets:** the SMTP password saved from the panel is encrypted and never returned by the API. In production, the API will not start with the development signing key.
- **Browser:** Content Security Policy, `nosniff` and clickjacking protection, plus HSTS in production.
- **Audit log:** approvals, deletions, account changes and other sensitive actions are recorded. Members are identified by record number and masked ID, not by name.

**Known limits**

- All administrators have the same permissions, and there is no two-factor authentication or password recovery by email.
- Rate limits and the email queue live in memory, so the system is designed to run as a single instance.
- The privacy policy is a draft and needs legal review before launch.

More detail in [Limitations](docs/ARCHITECTURE.md#limitations).

## Configuration

| To change… | Where |
|---|---|
| An event's questions, capacity and dates | Admin panel |
| Sports, clubs and social links | Admin panel |
| The mail server | Admin panel or environment variables |
| The organization's name and contact details on the website | `VITE_*` variables, applied when the frontend is built |
| Website colors | Theme variables in one stylesheet (emails have their own palette) |

## Testing

There are no unit tests or continuous integration yet. Several scripts, run by hand, exercise the real API: memberships, events, capacity, tournaments, QR codes, email settings, delivery and templates. They cover permissions, validation, duplicates, and simultaneous registrations and scans.

## Next steps

These are planned or possible improvements that have not been built yet:

- [ ] Deployment to Azure with its own domain
- [ ] Unit tests and continuous integration
- [ ] Annual expiry and renewal of membership cards
- [ ] Administrator roles and password recovery
- [ ] Online membership payments

## Source code

The full source code is in a private repository. If you would like to review it as part of a hiring process, contact me through [my GitHub profile](https://github.com/ingkevinrugel) and I can arrange access or a walkthrough.

## Author

**Kevin Rugel** · [@ingkevinrugel](https://github.com/ingkevinrugel)

The visual direction was inspired by [fede.ec](https://fede.ec). Photographs come from Wikimedia Commons; authors and licenses are listed in [`credits.json`](docs/credits.json).

## License

© 2026 Kevin Rugel. All rights reserved. See [LICENSE](LICENSE). Third-party photographs, libraries, names and trademarks remain the property of their owners and keep their own licenses.
