# Project context

- Read `docs/PROJECT_SPEC.md` first. It is the source of truth for the schema, business rules, status rules, roles, and form behavior. If a prompt conflicts with the spec, stop and ask.
- Use these exact terms everywhere (code, messages, comments): Guest, Clerk, Reservation, Room, Check in, Check out.
- Reservation statuses are exactly: `Reserved`, `Checked In`, `Checked Out`, `Cancelled` (British spelling "Cancelled", with a space in "Checked In" and "Checked Out").
- Room statuses are exactly: `Available`, `Unavailable`, `Occupied`. Room availability is decided by reservation date ranges, not by one permanent status value.
- Two roles only: `Guest` and `Clerk`. Guests may only see and change their own reservations. Enforce this in the service layer, not only in the UI.
- Current status of the build is tracked by the user. Do not edit `docs/` files.
