# Hotel Management System (Solo) - Project Spec

Source of truth for implementation. Items marked **Assumption** fill gaps in the original brief; the project owner can change them.

## 1. Purpose and scope

A desktop app that replaces paper records or spreadsheets with one system for room availability, guest information, reservations, check-ins, and check-outs. Two roles: **Guest** and **Clerk**.

**In scope:** login/logout; Guest and Clerk roles; room availability search by date range; create, view, modify, and cancel a reservation; check in; check out; accurate status updates; prevention of overlapping reservations; storage of user, room, and reservation data.

**Out of scope:** payments, credit cards, refunds, email notifications, loyalty programs, maintenance requests, housekeeping, employee scheduling, multiple hotels.

## 2. Tech stack and folders

- .NET 10, Windows Forms, C#, SQLite via `Microsoft.Data.Sqlite`.
- Database file: `%LocalAppData%\HotelManagementSystem_Solo\hotel.db`. Created and seeded automatically on first run.

```
Models/     User.cs, Room.cs, Reservation.cs, ReservationDetails.cs, OperationResult.cs
Data/       Database.cs, UserRepository.cs, RoomRepository.cs, ReservationRepository.cs
Services/   PasswordHasher.cs, Session.cs, AuthService.cs, RoomService.cs, ReservationService.cs
Forms       LoginForm, MainForm, SearchRoomsForm, ReservationForm, ReservationsForm (already designed)
```

## 3. Roles and permissions

| Action | Guest | Clerk |
|---|---|---|
| Log in / log out | Yes | Yes |
| Search available rooms | Yes | Yes |
| Create a reservation | For self only | For any Guest (chosen in `cboGuest`) |
| View reservations | Own only | All |
| Search reservations by field | No (search card hidden) | Yes |
| Modify / cancel a reservation | Own only, when status is `Reserved` | Any, when status is `Reserved` |
| Check in / check out | Own only | Any |

Permissions are enforced in `ReservationService`, not only by hiding buttons.

## 4. Data model (exact schema)

```sql
CREATE TABLE IF NOT EXISTS Users (
    UserId       INTEGER PRIMARY KEY AUTOINCREMENT,
    Username     TEXT NOT NULL UNIQUE COLLATE NOCASE,
    PasswordHash TEXT NOT NULL,
    Role         TEXT NOT NULL CHECK (Role IN ('Guest','Clerk')),
    GuestName    TEXT NOT NULL,
    Email        TEXT NOT NULL UNIQUE COLLATE NOCASE,
    Phone        TEXT
);

CREATE TABLE IF NOT EXISTS Rooms (
    RoomId        INTEGER PRIMARY KEY AUTOINCREMENT,
    RoomNumber    TEXT NOT NULL UNIQUE,
    RoomType      TEXT NOT NULL CHECK (RoomType IN ('Single','Double','Suite','Accessible')),
    PricePerNight REAL NOT NULL CHECK (PricePerNight > 0),
    MaxOccupancy  INTEGER NOT NULL CHECK (MaxOccupancy > 0),
    RoomStatus    TEXT NOT NULL DEFAULT 'Available' CHECK (RoomStatus IN ('Available','Occupied')),
    Details       TEXT
);

CREATE TABLE IF NOT EXISTS Reservations (
    ReservationId INTEGER PRIMARY KEY AUTOINCREMENT,
    GuestId       INTEGER NOT NULL REFERENCES Users(UserId),
    RoomId        INTEGER NOT NULL REFERENCES Rooms(RoomId),
    CheckInDate   TEXT NOT NULL,   -- yyyy-MM-dd
    CheckOutDate  TEXT NOT NULL,   -- yyyy-MM-dd
    CreatedDate   TEXT NOT NULL,   -- yyyy-MM-dd HH:mm:ss
    Status        TEXT NOT NULL CHECK (Status IN ('Reserved','Checked In','Checked Out','Cancelled')),
    TotalPrice    REAL NOT NULL,
    Notes         TEXT,
    CHECK (CheckOutDate > CheckInDate)
);

CREATE INDEX IF NOT EXISTS IX_Reservations_Room_Dates ON Reservations (RoomId, CheckInDate, CheckOutDate);
CREATE INDEX IF NOT EXISTS IX_Reservations_Guest ON Reservations (GuestId);
```

Notes:
- **Assumption:** the stored `RoomStatus` column only ever holds `Available` or `Occupied`. `Unavailable` is not stored; it is a per-date-range result computed from overlapping reservations. This follows the brief: availability is decided by dates.
- Money is `decimal` in C#, rounded to 2 decimals, stored as REAL.
- Password format: `PBKDF2$<iterations>$<saltBase64>$<hashBase64>` (SHA-256, 16-byte salt, 32-byte hash).

### Seed data (only when `Users` is empty; demo credentials)

| Username | Password | Role | Name | Email | Phone |
|---|---|---|---|---|---|
| clerk1 | Clerk123! | Clerk | Sam Carter | clerk1@hotel.test | 555-0100 |
| guest1 | Guest123! | Guest | Alex Morgan | alex.morgan@example.com | 555-0111 |
| guest2 | Guest123! | Guest | Jamie Rivera | jamie.rivera@example.com | 555-0122 |

| Room | Type | Price | Max occupancy | Details |
|---|---|---|---|---|
| 101 | Single | 89.00 | 1 | Queen bed, city view |
| 102 | Single | 89.00 | 1 | Queen bed, garden view |
| 103 | Double | 119.00 | 2 | Two double beds |
| 104 | Double | 119.00 | 2 | Two double beds, balcony |
| 105 | Accessible | 109.00 | 2 | Roll-in shower, wide doorways |
| 201 | Double | 129.00 | 3 | King bed plus sofa bed |
| 202 | Double | 129.00 | 3 | King bed plus sofa bed, balcony |
| 203 | Suite | 199.00 | 4 | Living area, kitchenette |
| 204 | Suite | 219.00 | 4 | Living area, two bathrooms |
| 205 | Accessible | 139.00 | 3 | Roll-in shower, king bed |

Two sample reservations, dated relative to today so the demo never goes stale (status `Reserved`):
- guest1, Room 101, check-in today + 7 days, 3 nights.
- guest2, Room 203, check-in today + 10 days, 2 nights.

## 5. Status rules and availability

| Reservation status | Meaning | Blocks the room? |
|---|---|---|
| Reserved | Booked, guest has not arrived | Yes |
| Checked In | Guest is staying now | Yes |
| Checked Out | Stay completed | No |
| Cancelled | Reservation cancelled | No |

Allowed transitions: `Reserved -> Checked In`, `Checked In -> Checked Out`, `Reserved -> Cancelled`. Nothing else.

Stored room status: check in sets the room to `Occupied`; check out sets it back to `Available`. The stored status is NOT used to decide availability for a date range, so an `Occupied` room can still be reserved for later dates.

**Overlap rule.** Two date ranges overlap when `existing.CheckIn < new.CheckOut AND existing.CheckOut > new.CheckIn`. A check-out date equal to another reservation's check-in date is allowed (same-day turnover). Only reservations with status `Reserved` or `Checked In` count.

```sql
-- Overlap check (excludeId is NULL when creating)
SELECT COUNT(1) FROM Reservations
WHERE RoomId = @roomId
  AND Status IN ('Reserved','Checked In')
  AND CheckInDate < @checkOut AND CheckOutDate > @checkIn
  AND (@excludeId IS NULL OR ReservationId <> @excludeId);

-- Rooms free for a date range
SELECT r.* FROM Rooms r
WHERE NOT EXISTS (
    SELECT 1 FROM Reservations x
    WHERE x.RoomId = r.RoomId
      AND x.Status IN ('Reserved','Checked In')
      AND x.CheckInDate < @checkOut AND x.CheckOutDate > @checkIn)
ORDER BY r.RoomNumber;
```

Example: Room 101 reserved October 10-13 blocks nights of the 10th, 11th, and 12th. A new reservation from October 13 onward is allowed.

Create and modify must run the overlap check and the write inside one transaction (`BEGIN IMMEDIATE`) so two users cannot double book.

## 6. Business rules

| ID | Rule |
|---|---|
| BR-01 | A reservation must have a valid check-in date and check-out date. |
| BR-02 | The check-out date must be after the check-in date. |
| BR-03 | **Assumption:** a new or modified reservation cannot have a check-in date before today. |
| BR-04 | A room cannot have two active reservations that overlap (rule in section 5). |
| BR-05 | Only a reservation with status `Reserved` can be checked in. A `Cancelled` reservation can never be checked in. |
| BR-06 | Only a reservation with status `Checked In` can be checked out. |
| BR-07 | **Assumption:** only a `Reserved` reservation can be cancelled. Cancelling frees the room for that date range (a `Cancelled` reservation no longer blocks). |
| BR-08 | **Assumption:** only a `Reserved` reservation can be modified. Modify changes check-in date, check-out date, and notes only. Room and guest do not change (to change the room, cancel and rebook). |
| BR-09 | Modifying re-checks availability before saving, ignoring the reservation being edited. The total price is recalculated. |
| BR-10 | Total price = number of nights x room `PricePerNight`, rounded to 2 decimals. |
| BR-11 | A Guest can only view or change their own reservations. A Clerk can manage reservations for any Guest. |
| BR-12 | The system shows a useful error message when a reservation, room, or user cannot be found. |
| BR-13 | The system asks the user to confirm create, modify, cancel, check in, and check out before doing them. |
| BR-14 | **Assumption:** check-in has no date restriction (a `Reserved` reservation can be checked in on any day). Optional enhancement: only allow check-in on the check-in date. |

## 7. Services (suggested public API)

`OperationResult { bool Success; string Message; int? Id }` is returned for expected failures.

- `PasswordHasher`: `Hash(string password)`, `Verify(string password, string storedHash)`.
- `Session` (static): `CurrentUser`, `IsClerk`, `IsLoggedIn`, `SignIn(User)`, `SignOut()`.
- `AuthService`: `User? Login(string usernameOrEmail, string password)`. Looks up by username OR email. Returns null on any failure.
- `RoomService`: `List<Room> SearchAvailable(DateTime checkIn, DateTime checkOut)`; validates dates (BR-01 to BR-03).
- `ReservationService`, all using `Session.CurrentUser` for permission checks:
  - `OperationResult Create(int guestId, int roomId, DateTime checkIn, DateTime checkOut, string notes)`
  - `OperationResult Modify(int reservationId, DateTime checkIn, DateTime checkOut, string notes)`
  - `OperationResult Cancel(int reservationId)`, `CheckIn(int reservationId)`, `CheckOut(int reservationId)`
  - `List<ReservationDetails> GetVisibleReservations()` (Guest: own; Clerk: all)
  - `List<ReservationDetails> Search(string field, string text)` (Clerk only)
  - `decimal CalculateTotal(Room room, DateTime checkIn, DateTime checkOut)`

`ReservationDetails` (for grids) carries: ReservationId, GuestId, GuestName, Email, Phone, RoomId, RoomNumber, RoomType, CheckInDate, CheckOutDate, Status, TotalPrice, Notes, CreatedDate.

## 8. Navigation flow

1. `Program.Main` initializes the database, then loops: show `LoginForm` as a dialog. If it returns OK, run `MainForm`. If `MainForm` closed because the user chose **Log out**, loop back to `LoginForm`. If the user closed the window with X, exit the app. If `LoginForm` is closed without logging in, exit.
2. `MainForm` -> **Search rooms** opens `SearchRoomsForm`; **View reservations** opens `ReservationsForm`.
3. `SearchRoomsForm` -> **Reserve selected room** opens `ReservationForm` in create mode.
4. `ReservationsForm` -> **Modify** opens `ReservationForm` in modify mode.

## 9. Form specifications

Control names are fixed (they already exist in the designer). Message colors are in `.clinerules/02-winforms-and-csharp.md`.

### LoginForm
Controls: `txtUsername`, `txtPassword`, `btnLogin`, `lblError`.
- On Log in: trim the username; if either box is empty, `lblError` = "Enter your username or email and your password."
- Call `AuthService.Login`. On failure, `lblError` = "Invalid username or password." (never say which one was wrong).
- On success: `Session.SignIn`, set `DialogResult.OK`, close.
- Clear `lblError` whenever either text box changes. `txtPassword` is already masked.

### MainForm
Controls: `lblWelcome`, `btnSearchRooms`, `btnViewReservations`, `btnLogout`.
- On Load: `lblWelcome` = "Welcome, {GuestName} ({Role})".
- Buttons open the forms described in section 8.
- **Log out** asks "Log out of the Hotel Management System?" (Yes/No). On Yes: `Session.SignOut()` and close so `Program.Main` returns to `LoginForm`.

### SearchRoomsForm
Controls: `dtpCheckIn`, `dtpCheckOut`, `btnSearch`, `dgvRooms`, `btnReserve`, `btnBack`, `lblMessage`.
- On Load: `dtpCheckIn` minimum = today, value = today; `dtpCheckOut` value = tomorrow. When check-in changes and check-out is not after it, set check-out to check-in + 1 day.
- **Find rooms**: validate (BR-01 to BR-03) and show problems in `lblMessage`. Fill `dgvRooms` with columns Room, Type, Price per night, Max occupancy, Details (hide RoomId). Message: "{n} room(s) available for {nights} night(s)." or "No rooms are free from {in} to {out}. Try different dates."
- `btnReserve` needs a selected room; otherwise `lblMessage` = "Select a room first." Open `ReservationForm(room, checkIn, checkOut)`. On OK: `lblMessage` = "Reservation #{id} created." and refresh the results (the room disappears).
- Enable `btnReserve` only when a row is selected (subscribe to `SelectionChanged` in code).
- **Back to menu** closes the form.

### ReservationForm
Controls: `lblTitle`, `lblRoom`, `cboGuest`, `dtpCheckIn`, `dtpCheckOut`, `txtNotes`, `lblTotalPrice`, `lblMessage`, `btnSave`, `btnCancel`.
- Constructors: `ReservationForm()`, `ReservationForm(Room room, DateTime checkIn, DateTime checkOut)` (create), `ReservationForm(ReservationDetails reservation)` (modify).
- `lblTitle` = "New reservation" or "Modify reservation". `lblRoom` = "Room {number} - {type}".
- `cboGuest`: for a Clerk in create mode, list all Guests (`DisplayMember` shows name and email, `ValueMember` = UserId). For a Guest, show only themselves and disable the box. In modify mode, show the reservation's guest and disable the box.
- On date change, update `lblTotalPrice` = "${total} ({n} night(s))". If the dates are invalid, show "$0.00" and an explanatory `lblMessage`.
- **Save reservation**: validate, then ask for confirmation (create: "Reserve Room {n} from {in} to {out} for ${total}?"; modify: "Save changes to reservation #{id}?"). On service failure, show the message in `lblMessage` (for example "Room 101 is not available for those dates."). On success set `DialogResult.OK` and close.
- `btnCancel` already closes the form with `DialogResult.Cancel`.
- Notes: max 500 characters (already set).

### ReservationsForm
Controls: `pnlSearch`, `cboSearchBy`, `txtSearch`, `btnSearch`, `btnClear`, `dgvReservations`, `btnModify`, `btnCancelReservation`, `btnCheckIn`, `btnCheckOut`, `btnClose`, `lblMessage`.
- On Load: select the first item of `cboSearchBy`, load `GetVisibleReservations()`.
- Guest: hide `pnlSearch`, move `dgvReservations` up and make it taller to use the space. Clerk: search card visible.
- Grid columns: Reservation ID, Guest, Room, Check-in, Check-out, Status, Total price (hide internal IDs). Newest reservation first.
- **Search**: `cboSearchBy` items are Reservation ID, Guest name, Email address, Phone number, Room number, Check-in date. Reservation ID is an exact whole number; Room number is exact; Guest name, Email, and Phone are "contains" matches; Check-in date must parse as a date (show "Enter a valid date." otherwise). Empty text: show "Enter something to search for." Whitelist the field; never concatenate it into SQL.
- **Show all** clears `txtSearch` and reloads everything visible to the user.
- Button enable rules (re-evaluate on `SelectionChanged` and after each refresh; subscribe in code):
  - No selection: all four action buttons disabled.
  - `Reserved`: Modify, Cancel reservation, and Check in enabled.
  - `Checked In`: only Check out enabled.
  - `Checked Out` or `Cancelled`: all disabled.
- **Modify** opens `ReservationForm(reservation)`; refresh on OK.
- **Cancel reservation**, **Check in**, **Check out** each ask for Yes/No confirmation naming the reservation and guest (cancel adds "This will make the room available again for those dates."). Show the result in `lblMessage` ("Reservation #{id} cancelled.", "checked in", "checked out") and refresh.
- If a reservation no longer exists: `lblMessage` = "Reservation #{id} could not be found. The list has been refreshed."
- **Close** closes the form.

## 10. Assumptions and optional enhancements

Assumptions (see BR-03, BR-07, BR-08, BR-14): no check-in in the past; only `Reserved` reservations can be modified or cancelled; modify does not change room or guest; check-in has no date restriction; stored room status is only `Available` or `Occupied`; login accepts username or email.

Optional enhancements (do NOT build unless asked): a "New guest" form for Clerks; occupancy filter in room search; check-in only on the check-in date; change room during modify; room maintenance status.
