# Cline prompt sequence

Stable constraints (forbidden files, no Git, no packages, command policy, coding conventions) live in `.clinerules/`, so each prompt below stays short. The spec is `docs/PROJECT_SPEC.md`.

## Before you start (you do these, not Cline)

1. **Commit** your current project (forms with designers and starter `.cs` files) so you can always roll back.
2. **Add the NuGet package** in Visual Studio: Tools > NuGet Package Manager > Manage NuGet Packages for Solution > Browse > install the latest stable `Microsoft.Data.Sqlite` into the project. Build once so the packages are restored.
3. **Add a `.gitignore`** if you don't have one (the Visual Studio/.NET one ignores `bin/`, `obj/`, `.vs/`, `*.user`).
4. **Copy the `.clinerules` folder and the `docs` folder** into the project folder (the one containing `HotelManagementSystem_Solo.csproj`). Open that folder in VS Code and check that Cline's Rules panel lists the three rule files.
5. **Cline settings:** auto-approve file reads only. Keep edits, terminal commands, browser, and MCP tools on manual approval.
6. **Close the files in Visual Studio** while Cline edits them. After each step, save and reload in Visual Studio, and confirm the form designers still open.

## How to run each step

For every step: run the **Plan** wrapper in Plan mode, review the plan, then switch to Act mode and run the **Act** wrapper. After the build passes, commit (you, not Cline).

**Plan wrapper** (Plan mode):

```
PLAN ONLY. Do not edit files or run commands.
Read docs/PROJECT_SPEC.md and the task below. Then return:
1. The exact files you would create or change.
2. A numbered implementation plan.
3. Risks, assumptions, and any conflict with the spec.
4. Questions, if any.
Stop and wait for my approval.

[paste the STEP text here]
```

**Act wrapper** (Act mode):

```
Approved. Implement the plan exactly, within the allowed files only.
Run only the command listed in the task. Then report and stop.

[paste the same STEP text here]
```

Every step ends with this report request (already included in the step text):
changed files, one-line summary of each change, the exact command and result (errors and warnings), and any optional enhancements you noticed but did not build.

---

## STEP 1 - Models, password hasher, database

```
TASK: Create the data models, password hasher, and SQLite database initializer.

Read: docs/PROJECT_SPEC.md sections 2, 4, and 5.

Allowed files (all NEW):
- Models/User.cs, Models/Room.cs, Models/Reservation.cs,
  Models/ReservationDetails.cs, Models/OperationResult.cs
- Services/PasswordHasher.cs
- Data/Database.cs

Requirements:
- Models match the tables in section 4. Use enums or constants for Role and Status so the stored text is exactly as written in the spec.
- PasswordHasher: Hash and Verify using the format in the spec.
- Database: a connection helper that opens SQLite with foreign keys enabled; Initialize() creates the folder and file if missing, creates the tables and indexes from section 4 if missing, and inserts the seed data only when Users is empty. Initialize() must be safe to run every launch.
- Do not call Initialize() anywhere yet (Program.cs is changed in Step 4).

Command (only this): dotnet build HotelManagementSystem_Solo.csproj --no-restore

Report: changed files, one-line summary each, the command result, optional enhancements noticed but not built.
```

## STEP 2 - Repositories

```
TASK: Create the repository classes that run SQL.

Read: docs/PROJECT_SPEC.md sections 4, 5, and 7. Follow the style of the files from Step 1.

Allowed files (all NEW):
- Data/UserRepository.cs, Data/RoomRepository.cs, Data/ReservationRepository.cs

Requirements:
- UserRepository: GetByUsernameOrEmail, GetById, GetAllGuests.
- RoomRepository: GetById, GetAvailable(checkIn, checkOut) using the "rooms free" query, SetStatus.
- ReservationRepository: GetDetailsById, GetDetailsForGuest, GetAllDetails (join Users and Rooms into ReservationDetails), Search(field, text) with a whitelist of fields, HasOverlap(roomId, checkIn, checkOut, excludeId), Insert, UpdateDatesAndNotes, UpdateStatus.
- Parameterized SQL only.
- Create and modify must be able to run the overlap check and the write in one transaction (BEGIN IMMEDIATE), for example by exposing methods that accept an open connection and transaction.
- No business rules here.

Command (only this): dotnet build HotelManagementSystem_Solo.csproj --no-restore

Report: changed files, one-line summary each, the command result, optional enhancements noticed but not built.
```

## STEP 3 - Services (business rules)

```
TASK: Create the session and service classes that hold all business rules.

Read: docs/PROJECT_SPEC.md sections 3, 5, 6, and 7.

Allowed files (all NEW):
- Services/Session.cs, Services/AuthService.cs, Services/RoomService.cs, Services/ReservationService.cs

Requirements:
- Implement the API in section 7 with rules BR-01 to BR-14.
- ReservationService enforces permissions from section 3 using Session.CurrentUser (a Guest may only act on their own reservations; only a Clerk may Search or create for another guest).
- Create and Modify run the overlap check and the write in one transaction.
- Check in sets the room to Occupied; Check out sets it back to Available.
- Return OperationResult with clear messages from the spec; do not throw for expected failures.

Command (only this): dotnet build HotelManagementSystem_Solo.csproj --no-restore

Report: changed files, one-line summary each, the command result, optional enhancements noticed but not built.
```

**Stop and commit.** Ask me (Claude in the chat) to review the three service files before you continue, because everything else depends on them.

## STEP 4 - Program.cs and LoginForm

```
TASK: Start the database and make login and logout work.

Read: docs/PROJECT_SPEC.md sections 8 and 9 (LoginForm).

Allowed files (EDIT only): Program.cs, LoginForm.cs

Requirements:
- Program.Main: call Database.Initialize(), then the login/main loop from section 8.
- LoginForm: implement btnLogin_Click and clear lblError from the existing TextChanged handlers, as in section 9. Use the existing stubs; do not edit LoginForm.Designer.cs.

Command (only this): dotnet build HotelManagementSystem_Solo.csproj --no-restore

Report: changed files, one-line summary each, the command result, optional enhancements noticed but not built.
```

## STEP 5 - MainForm

```
TASK: Wire up the main menu form.

Read: docs/PROJECT_SPEC.md sections 8 and 9 (MainForm).

Allowed files (EDIT only): MainForm.cs

Requirements: implement MainForm_Load, btnSearchRooms_Click, btnViewReservations_Click, and btnLogout_Click exactly as in section 9. Logging out must let Program.Main return to LoginForm.

Command (only this): dotnet build HotelManagementSystem_Solo.csproj --no-restore

Report: changed files, one-line summary each, the command result, optional enhancements noticed but not built.
```

## STEP 6 - ReservationForm

```
TASK: Implement the create/modify reservation form.

Read: docs/PROJECT_SPEC.md sections 6 and 9 (ReservationForm).

Allowed files (EDIT only): ReservationForm.cs

Requirements: the three constructors, guest picker rules, live total price, confirmation prompts, and save logic exactly as in section 9. Keep the empty stubs (lblRoom_Click, lblTotalPrice_Click, txtNotes_TextChanged, btnCancel_Click) unchanged.

Command (only this): dotnet build HotelManagementSystem_Solo.csproj --no-restore

Report: changed files, one-line summary each, the command result, optional enhancements noticed but not built.
```

## STEP 7 - SearchRoomsForm

```
TASK: Implement room search and the hand-off to ReservationForm.

Read: docs/PROJECT_SPEC.md sections 5, 6, and 9 (SearchRoomsForm).

Allowed files (EDIT only): SearchRoomsForm.cs

Requirements: date defaults and linking, search, results grid, message text, and reserve flow exactly as in section 9. Subscribe to dgvRooms.SelectionChanged in code; leave dgvRooms_CellContentClick as an empty stub.

Command (only this): dotnet build HotelManagementSystem_Solo.csproj --no-restore

Report: changed files, one-line summary each, the command result, optional enhancements noticed but not built.
```

## STEP 8 - ReservationsForm

```
TASK: Implement viewing, searching, and managing reservations.

Read: docs/PROJECT_SPEC.md sections 3, 6, and 9 (ReservationsForm).

Allowed files (EDIT only): ReservationsForm.cs

Requirements: role-based loading, search by field, button enable rules, and the confirm/refresh flow for Modify, Cancel reservation, Check in, and Check out exactly as in section 9. Subscribe to dgvReservations.SelectionChanged in code; leave dgvReservations_CellContentClick as an empty stub.

Command (only this): dotnet build HotelManagementSystem_Solo.csproj --no-restore

Report: changed files, one-line summary each, the command result, optional enhancements noticed but not built.
```

## STEP 9 - Verify, then fix one bug at a time

Build only (Act mode):

```
Do not edit files. Run exactly: dotnet build HotelManagementSystem_Solo.csproj --no-restore
Report: exit code, error count, warning count, and the full text of every error and warning. Do not attempt fixes. Wait for approval.
```

Then run the app from Visual Studio and go through the test cases below. Log in as `clerk1 / Clerk123!`, `guest1 / Guest123!`, or `guest2 / Guest123!`. For each bug you find, use this template (Plan first):

```
BUG: [what you did, what you expected, what happened].
Read only the files needed. Allowed files: [list]. Fix only this bug.
Command (only this): dotnet build HotelManagementSystem_Solo.csproj --no-restore
Report: root cause, changed files, one-line summary each, command result.
```

## Test cases

Fill in the last column as you test. Preconditions assume a fresh database (delete `%LocalAppData%\HotelManagementSystem_Solo\hotel.db` to reset).

| ID | Preconditions | Steps | Expected result | Pass/Fail |
|---|---|---|---|---|
| TC-01 | App started | Log in as guest1 with the right password | Main menu opens; welcome shows "Alex Morgan (Guest)" | |
| TC-02 | App started | Log in with a wrong password | "Invalid username or password."; stays on login | |
| TC-03 | Logged in | Click Log out, choose Yes | Returns to the login form; session cleared | |
| TC-04 | Logged in as guest1 | Search rooms with check-out on or before check-in | Clear validation message; no search runs | |
| TC-05 | Logged in as guest1 | Search 3 nights starting in 20 days; reserve Room 103 | Confirmation prompt, then "Reservation #n created."; Room 103 no longer listed for those dates | |
| TC-06 | TC-05 done | As guest2, search the same dates | Room 103 is not listed | |
| TC-07 | TC-05 done | Search starting on the check-out date of TC-05 | Room 103 is listed (same-day turnover) | |
| TC-08 | TC-05 done | As guest1 open View reservations | Only guest1's reservations appear; no search card | |
| TC-09 | TC-05 done | As guest1, modify the TC-05 reservation to overlap another Reserved booking on Room 103 | Error message; nothing saved | |
| TC-10 | TC-05 done | As guest1, modify to a free date range | Confirmation, new dates and total price saved | |
| TC-11 | A `Reserved` reservation | Cancel it (confirm Yes) | Status becomes Cancelled; buttons disabled; room searchable again for those dates | |
| TC-12 | A `Cancelled` reservation | Select it | Check in is disabled | |
| TC-13 | A `Reserved` reservation | Check in (confirm Yes) | Status Checked In; only Check out enabled | |
| TC-14 | TC-13 done | Check out (confirm Yes) | Status Checked Out; all action buttons disabled | |
| TC-15 | Logged in as clerk1 | View reservations | All guests' reservations appear; search card visible | |
| TC-16 | Logged in as clerk1 | Search by each field (ID, name, email, phone, room, check-in date) | Correct rows returned; invalid date gives "Enter a valid date." | |
| TC-17 | Logged in as clerk1 | Reserve a room choosing guest2 in the guest box | Reservation belongs to guest2 | |
| TC-18 | Logged in as guest1 | Open a new reservation | Guest box shows only guest1 and is disabled | |
| TC-19 | Any reservation id that no longer exists | Trigger an action on it (for example after deleting a row in the database) | "Reservation #n could not be found. The list has been refreshed." | |

## Commit checkpoints (you run these)

After each step's build passes and its checks look right:

```powershell
git status
git diff
git add -A
git commit -m "Step N: <short description>"
```

Confirm `git status` shows no `*.Designer.cs` or `.csproj` changes you did not expect before every commit.
