# Windows Forms and C# conventions

## Platform
- .NET 10 (`net10.0-windows`), Windows Forms, C#, nullable reference types on, implicit usings on.
- Only NuGet package allowed: `Microsoft.Data.Sqlite` (already installed by the user). Use built-in `System.Security.Cryptography` for password hashing.

## Forms and the designer
- The UI was built in the Visual Studio designer. Control names are fixed. Use the exact names in `docs/PROJECT_SPEC.md` section 9. Never rename a control or add/remove controls.
- Do not edit `*.Designer.cs`. If a UI change seems to require it, stop and explain why.
- Leave the existing empty event-handler stubs alone (for example `lblRoom_Click`, `panel1_Paint`, `dgvRooms_CellContentClick`). Some are wired in the designer; deleting them breaks the build.
- To handle an event that has no stub (for example `SelectionChanged` on a grid), subscribe in code in the form's constructor or `Load` handler. Do not touch the designer.
- Keep every form's parameterless constructor calling `InitializeComponent()`. Add extra constructors that chain with `: this()`.
- Open child forms with `using var form = new X(...); form.ShowDialog(this);`.

## Code structure
- `Models/`: plain data classes and enums.
- `Data/`: SQLite access only. No business rules and no UI.
- `Services/`: all business rules and permission checks. Forms call services; forms never run SQL.
- Forms: read controls, call a service, show the result. No business rules in forms.

## Coding rules
- SQL: parameterized commands only. Never build SQL by concatenating user input. Whitelist column names when searching by a chosen field.
- Passwords: PBKDF2 (`Rfc2898DeriveBytes.Pbkdf2`, SHA-256, random salt, at least 100,000 iterations) with `CryptographicOperations.FixedTimeEquals` to compare. Never store, log, or display a plain password.
- Dates: use `DateTime.Date`; store as text `yyyy-MM-dd` so string comparison orders correctly.
- Use `using` for every connection, command, and reader. Enable `PRAGMA foreign_keys = ON` on every connection.
- Services return an `OperationResult` (Success + Message) for expected failures instead of throwing. Catch unexpected exceptions at the form level and show a clear message.
- Confirmations use `MessageBox.Show` with Yes/No. Validation and result messages go in the form's message label.
- Message label colors: error `Color.FromArgb(169, 50, 38)`, success `Color.FromArgb(24, 58, 52)`, neutral `Color.FromArgb(100, 112, 108)`.
- Naming: PascalCase for types and methods, `_camelCase` for private fields. Add a short XML summary on each public service method.
- Write clear, plain code a student can explain in a code review. No clever tricks, no unused code.
