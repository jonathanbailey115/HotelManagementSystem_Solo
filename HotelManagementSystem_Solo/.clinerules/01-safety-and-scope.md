# Safety and scope

Project root = the folder that contains `HotelManagementSystem_Solo.csproj`. All paths are relative to it.

## Working rules
- Do only the task in the current prompt. If it needs a file that is not in the prompt's "Allowed files" list, stop and ask.
- In Plan mode: read only. Do not edit files or run commands. End with a plan and wait for approval.
- Before editing, list the exact files you will change or create.
- Make the smallest change that satisfies the task. Do not refactor unrelated code.
- After finishing: list changed files, summarize each change, report the command result, then stop and wait.

## Never edit (unless the prompt explicitly lists the file)
- `**/*.Designer.cs`, `**/*.resx`
- `*.csproj`, `*.sln`, `*.slnx`, `Properties/**`
- `bin/`, `obj/`, `.vs/`, `.git/`, `.clinerules/`, `docs/`

## Never do (unless the prompt explicitly authorizes it)
- Run Git commands.
- Install, update, remove, or restore NuGet packages.
- Create, delete, rename, or move files that the prompt does not name.
- Access `.env` files, credentials, secrets, or make network requests.

## Terminal commands
- Run only the exact command written in the prompt. Default verification command:
  `dotnet build HotelManagementSystem_Solo.csproj --no-restore`
- If the build fails, report the full text of every error. Make at most one fix attempt, then stop and report.
- Never run the app, `dotnet test`, `dotnet publish`, scripts, or destructive commands (`del`, `rm`, `Remove-Item`, `git reset`, `git clean`).

## Scope of the product
This is a student Hotel Management System. Do NOT add: payment processing, refunds, email notifications, loyalty programs, housekeeping, maintenance requests, employee scheduling, multiple hotels, dynamic pricing, or third-party booking integrations. If you think a feature is missing, list it as an "optional enhancement" in your report; do not build it.
