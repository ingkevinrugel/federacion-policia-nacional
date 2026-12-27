# Code samples

[← Back to the README](../README.md)

Four short pieces of the backend, chosen because each one solves a specific problem. They come from the private codebase and are meant to be read, not run: some depend on classes that are not included here.

The code is unchanged except for its comments, which were translated into English, and its indentation. Names and user-facing messages remain in Spanish, the language of the application.

| Sample | Problem | Solution |
|---|---|---|
| [AttendanceCheckIn.cs](AttendanceCheckIn.cs) | Two staff members may scan the same QR code at the same moment | One conditional `UPDATE` lets the database decide who was first; the other person sees the original time and who recorded it |
| [FormAnswerValidation.cs](FormAnswerValidation.cs) | Administrators design the form, so its questions are not known when the code is written | Each answer is validated by question type, and numbers, options and yes/no answers are normalized before saving |
| [EventFormSync.cs](EventFormSync.cs) | Editing a form can add, change, reorder and remove questions in one request | Questions are matched by id, and every change is saved in one transaction |
| [EcuadorianId.cs](EcuadorianId.cs) | Mistyped ID numbers would create wrong records, and full IDs should not appear on public pages | The check digit is verified (modulo 10), and only the last four characters are shown publicly |

## Limitations

- **AttendanceCheckIn:** the audit entry is saved after the update, not in the same transaction. If that second step failed, the attendance would remain recorded without its audit entry.
- **FormAnswerValidation:** a comma is read as a decimal separator, so numbers with thousands separators may be rejected or misread. Error messages exist only in Spanish.
- **EventFormSync:** removing a question permanently deletes its answers; the admin panel warns about this first. If two administrators edit the same event, the last one to save wins.
- **EcuadorianId:** it checks that a number is well formed, not that it belongs to a real person. Taxpayer numbers (RUC) are accepted for individuals only, and passports are checked only for length and allowed characters.
- **Business rules live in the controllers.** This keeps a small system simple. With more rules, or unit tests, they would move into services.

## Glossary

| Spanish | English |
|---|---|
| Afiliado | Member |
| Asistencia / `AsistioEn` | Attendance / attended at |
| `aud.Registrar` | Add an audit log entry |
| Campo / Etiqueta | Form question / label |
| Cédula | National ID |
| Código | Code |
| Conservar / Quitar | Keep / remove |
| Enmascarar | Mask |
| Evento | Event |
| Inscripción | Registration |
| Obligatorio | Required |
| Opciones | Options |
| Orden | Order |
| Quién | Who |
| Respuesta | Answer |
| RUC | Taxpayer number |
| Validar | Validate |
| Ya estaba | Already recorded |

These samples are covered by the repository's [LICENSE](../LICENSE): all rights reserved.
