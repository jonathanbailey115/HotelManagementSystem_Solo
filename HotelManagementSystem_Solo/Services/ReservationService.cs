using System;
using System.Collections.Generic;
using System.Globalization;
using HotelManagementSystem_Solo.Data;
using HotelManagementSystem_Solo.Models;
using Microsoft.Data.Sqlite;

namespace HotelManagementSystem_Solo.Services
{
    /// <summary>
    /// Holds the reservation business rules. Every form calls into this class
    /// instead of running SQL, and every permission is checked here so it still
    /// holds when something other than a button is used.
    /// </summary>
    public static class ReservationService
    {
        /// <summary>
        /// Returns the reservations the signed in user is allowed to see:
        /// a Guest sees their own, a Clerk sees everybody's. Newest first.
        /// </summary>
        public static List<ReservationDetails> GetVisibleReservations()
        {
            if (Session.CurrentUser == null)
            {
                return new List<ReservationDetails>();
            }

            if (Session.IsClerk)
            {
                return ReservationRepository.GetAllDetails();
            }

            return ReservationRepository.GetDetailsForGuest(Session.CurrentUser.UserId);
        }

        /// <summary>
        /// Checks a search before it runs, so an unusable search shows a clear
        /// message instead of quietly returning nothing.
        /// </summary>
        public static OperationResult ValidateSearch(string field, string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return OperationResult.Fail("Enter something to search for.");
            }

            if (field == "Check-in date"
                && !DateTime.TryParseExact(text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                return OperationResult.Fail("Enter a valid date.");
            }

            if (field == "Reservation ID" && !int.TryParse(text.Trim(), out _))
            {
                return OperationResult.Fail("Enter a valid reservation id.");
            }

            return OperationResult.Ok(string.Empty);
        }

        /// <summary>
        /// Searches reservations by one chosen field. Only a Clerk may search;
        /// a Guest is refused and gets nothing back.
        /// </summary>
        public static List<ReservationDetails> Search(string field, string text)
        {
            if (!Session.IsClerk)
            {
                return new List<ReservationDetails>();
            }

            if (!ValidateSearch(field, text).Success)
            {
                return new List<ReservationDetails>();
            }

            return ReservationRepository.Search(field, text.Trim());
        }

        /// <summary>
        /// Works out the total price of a stay: nights times the room's price
        /// per night, rounded to two decimals (BR-10).
        /// </summary>
        public static decimal CalculateTotal(Room room, DateTime checkIn, DateTime checkOut)
        {
            int nights = (int)(checkOut.Date - checkIn.Date).TotalDays;
            if (nights <= 0)
            {
                return 0m;
            }

            return Math.Round(room.PricePerNight * nights, 2);
        }

        /// <summary>
        /// Books a room. A Guest may only book for themselves; a Clerk may book
        /// for any Guest. The room is re-checked and the booking is written
        /// inside one transaction so two people cannot take the same dates (BR-04).
        /// </summary>
        public static OperationResult Create(int guestId, int roomId, DateTime checkIn, DateTime checkOut, string? notes)
        {
            OperationResult signedIn = RequireSignIn();
            if (!signedIn.Success)
            {
                return signedIn;
            }

            if (!Session.IsClerk && guestId != Session.CurrentUser!.UserId)
            {
                return OperationResult.Fail("You can only make a reservation for yourself.");
            }

            OperationResult dates = RoomService.ValidateDates(checkIn, checkOut);
            if (!dates.Success)
            {
                return dates;
            }

            User? guest = UserRepository.GetById(guestId);
            if (guest == null)
            {
                return OperationResult.Fail("That guest could not be found.");
            }

            if (guest.Role != Roles.Guest)
            {
                return OperationResult.Fail("Reservations can only be made for a guest account.");
            }

            Room? room = RoomRepository.GetById(roomId);
            if (room == null)
            {
                return OperationResult.Fail("That room could not be found.");
            }

            decimal total = CalculateTotal(room, checkIn, checkOut);

            // deferred: false takes the database write lock immediately, so the overlap
            // check below and the insert cannot be interrupted by another booking.
            using SqliteConnection connection = Database.OpenConnection();
            using SqliteTransaction transaction = connection.BeginTransaction(deferred: false);

            // Null means "ignore no reservation": this is a brand new booking.
            bool taken = ReservationRepository.HasOverlap(connection, transaction, roomId, checkIn, checkOut, null);
            if (taken)
            {
                transaction.Rollback();
                return OperationResult.Fail($"Room {room.RoomNumber} is not available for those dates.");
            }

            int reservationId = ReservationRepository.Insert(
                connection, transaction, guestId, roomId, checkIn, checkOut,
                ReservationStatuses.Reserved, total, Clean(notes));

            transaction.Commit();

            return OperationResult.Ok($"Reservation #{reservationId} created.", reservationId);
        }

        /// <summary>
        /// Changes the dates and notes of a reservation that is still Reserved (BR-08).
        /// The room and the guest are not changed. Availability is re-checked while
        /// ignoring this reservation, and the total is recalculated (BR-09).
        /// </summary>
        public static OperationResult Modify(int reservationId, DateTime checkIn, DateTime checkOut, string? notes)
        {
            ReservationDetails? reservation = LoadForAction(reservationId, out OperationResult? problem);
            if (reservation == null)
            {
                return problem!;
            }

            OperationResult dates = RoomService.ValidateDates(checkIn, checkOut);
            if (!dates.Success)
            {
                return dates;
            }

            if (reservation.Status != ReservationStatuses.Reserved)
            {
                return OperationResult.Fail($"Only a Reserved reservation can be modified. Reservation #{reservationId} is {reservation.Status}.");
            }

            Room? room = RoomRepository.GetById(reservation.RoomId);
            if (room == null)
            {
                return OperationResult.Fail("That room could not be found.");
            }

            decimal total = CalculateTotal(room, checkIn, checkOut);

            using SqliteConnection connection = Database.OpenConnection();
            using SqliteTransaction transaction = connection.BeginTransaction(deferred: false);

            // Pass this reservation's own id so it does not count as clashing with itself.
            bool taken = ReservationRepository.HasOverlap(connection, transaction, reservation.RoomId, checkIn, checkOut, reservationId);
            if (taken)
            {
                transaction.Rollback();
                return OperationResult.Fail($"Room {reservation.RoomNumber} is not available for those dates.");
            }

            // The update only matches a row that is still Reserved, so a reservation
            // that was cancelled or checked in a moment ago is not changed.
            bool updated = ReservationRepository.UpdateDatesAndNotes(
                connection, transaction, reservationId, checkIn, checkOut, Clean(notes), total);
            if (!updated)
            {
                transaction.Rollback();
                return OperationResult.Fail($"Reservation #{reservationId} was changed by someone else and can no longer be modified. The list has been refreshed.");
            }

            transaction.Commit();

            return OperationResult.Ok($"Reservation #{reservationId} updated.", reservationId);
        }

        /// <summary>
        /// Cancels a reservation that is still Reserved (BR-07). A cancelled
        /// reservation stops blocking its room for those dates.
        /// </summary>
        public static OperationResult Cancel(int reservationId)
        {
            return ChangeStatus(reservationId, ReservationStatuses.Reserved, ReservationStatuses.Cancelled, "cancelled");
        }

        /// <summary>
        /// Checks a guest in. Only a Clerk may do this, only a Reserved reservation
        /// can be checked in (BR-05), and the room is marked Occupied in the same transaction.
        /// </summary>
        public static OperationResult CheckIn(int reservationId)
        {
            if (!Session.IsClerk)
            {
                return OperationResult.Fail("Only a clerk can check a guest in. Please see the front desk.");
            }

            return ChangeStatus(reservationId, ReservationStatuses.Reserved, ReservationStatuses.CheckedIn, "checked in", RoomStatuses.Occupied);
        }

        /// <summary>
        /// Checks a guest out. Only a Clerk may do this, only a Checked In reservation
        /// can be checked out (BR-06), and the room is set back to Available in the same transaction.
        /// </summary>
        public static OperationResult CheckOut(int reservationId)
        {
            if (!Session.IsClerk)
            {
                return OperationResult.Fail("Only a clerk can check a guest out. Please see the front desk.");
            }

            return ChangeStatus(reservationId, ReservationStatuses.CheckedIn, ReservationStatuses.CheckedOut, "checked out", RoomStatuses.Available);
        }

        /// <summary>
        /// The shared body of cancel, check in and check out: confirm the caller is
        /// allowed, then, inside one locked transaction, re-read the reservation,
        /// confirm it is in the status the move requires, and write the new status
        /// and the room status together. Re-reading inside the lock means two people
        /// pressing the same button at the same moment cannot both succeed.
        /// </summary>
        private static OperationResult ChangeStatus(int reservationId, string requiredStatus, string newStatus, string action, string? roomStatus = null)
        {
            ReservationDetails? reservation = LoadForAction(reservationId, out OperationResult? problem);
            if (reservation == null)
            {
                return problem!;
            }

            using SqliteConnection connection = Database.OpenConnection();
            using SqliteTransaction transaction = connection.BeginTransaction(deferred: false);

            // Read it again now that nobody else can write.
            ReservationDetails? current = ReservationRepository.GetDetailsById(connection, transaction, reservationId);
            if (current == null)
            {
                transaction.Rollback();
                return OperationResult.Fail($"Reservation #{reservationId} could not be found. The list has been refreshed.");
            }

            if (current.Status != requiredStatus)
            {
                transaction.Rollback();
                return OperationResult.Fail($"Reservation #{reservationId} cannot be {action} because it is {current.Status}.");
            }

            // Extra rules that only apply when a guest arrives (BR-05).
            if (newStatus == ReservationStatuses.CheckedIn)
            {
                OperationResult arrival = CheckArrival(connection, transaction, current);
                if (!arrival.Success)
                {
                    transaction.Rollback();
                    return arrival;
                }
            }

            bool updated = ReservationRepository.UpdateStatus(connection, transaction, reservationId, newStatus, requiredStatus);
            if (!updated)
            {
                transaction.Rollback();
                return OperationResult.Fail($"Reservation #{reservationId} was changed by someone else. The list has been refreshed.");
            }

            // Only check in and check out change the room; cancel leaves it alone.
            if (roomStatus != null)
            {
                RoomRepository.SetStatus(connection, transaction, current.RoomId, roomStatus);
            }

            transaction.Commit();

            return OperationResult.Ok($"Reservation #{reservationId} {action}.", reservationId);
        }

        /// <summary>
        /// The rules for checking a guest in: the stay must have started, must not
        /// have ended, and nobody else may still be checked in to the room.
        /// </summary>
        private static OperationResult CheckArrival(SqliteConnection connection, SqliteTransaction transaction, ReservationDetails reservation)
        {
            if (DateTime.Today < reservation.CheckInDate.Date)
            {
                return OperationResult.Fail($"Reservation #{reservation.ReservationId} cannot be checked in until {reservation.CheckInDate:yyyy-MM-dd}.");
            }

            if (DateTime.Today >= reservation.CheckOutDate.Date)
            {
                return OperationResult.Fail($"Reservation #{reservation.ReservationId} cannot be checked in because the stay ended on {reservation.CheckOutDate:yyyy-MM-dd}.");
            }

            if (ReservationRepository.HasOtherGuestCheckedIn(connection, transaction, reservation.RoomId, reservation.ReservationId))
            {
                return OperationResult.Fail($"Room {reservation.RoomNumber} is still occupied by another guest. Check that guest out first.");
            }

            return OperationResult.Ok(string.Empty);
        }

        /// <summary>
        /// True when today falls inside the reservation's stay, so the Check in
        /// button can be offered. The full rules are still checked by CheckIn.
        /// </summary>
        public static bool CanCheckInToday(ReservationDetails reservation)
        {
            return reservation.Status == ReservationStatuses.Reserved
                && DateTime.Today >= reservation.CheckInDate.Date
                && DateTime.Today < reservation.CheckOutDate.Date;
        }

        /// <summary>
        /// True when the room has no Reserved or Checked In stay overlapping the dates,
        /// ignoring the given reservation. Used by the reservation screen to warn
        /// before Save is pressed; Create and Modify still check again when saving.
        /// </summary>
        public static bool IsRoomFree(int roomId, DateTime checkIn, DateTime checkOut, int? excludeReservationId)
        {
            using SqliteConnection connection = Database.OpenConnection();
            return !ReservationRepository.HasOverlap(connection, null, roomId, checkIn.Date, checkOut.Date, excludeReservationId);
        }

        /// <summary>
        /// Loads a reservation and checks that the signed in user may act on it.
        /// Returns null and an explanation when the user is not signed in, the
        /// reservation is gone, or it belongs to somebody else.
        /// </summary>
        private static ReservationDetails? LoadForAction(int reservationId, out OperationResult? problem)
        {
            if (Session.CurrentUser == null)
            {
                problem = OperationResult.Fail("You are not signed in.");
                return null;
            }

            ReservationDetails? reservation = ReservationRepository.GetDetailsById(reservationId);
            if (reservation == null)
            {
                problem = OperationResult.Fail($"Reservation #{reservationId} could not be found. The list has been refreshed.");
                return null;
            }

            if (!Session.IsClerk && reservation.GuestId != Session.CurrentUser.UserId)
            {
                problem = OperationResult.Fail("You can only change your own reservations.");
                return null;
            }

            problem = null;
            return reservation;
        }

        /// <summary>
        /// Fails with a clear message when nobody is signed in, so every action
        /// that changes data can refuse early.
        /// </summary>
        private static OperationResult RequireSignIn()
        {
            if (Session.CurrentUser == null)
            {
                return OperationResult.Fail("You are not signed in.");
            }

            return OperationResult.Ok(string.Empty);
        }

        /// <summary>
        /// Notes are optional, so an empty box is stored as no note at all.
        /// </summary>
        private static string? Clean(string? notes)
        {
            return string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        }
    }
}
