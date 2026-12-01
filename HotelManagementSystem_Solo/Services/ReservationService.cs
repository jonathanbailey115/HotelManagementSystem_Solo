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

            bool updated = ReservationRepository.UpdateDatesAndNotes(
                connection, transaction, reservationId, checkIn, checkOut, Clean(notes), total);

            transaction.Commit();

            if (!updated)
            {
                return OperationResult.Fail($"Reservation #{reservationId} could not be found. The list has been refreshed.");
            }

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
        /// Checks a guest in. Only a Reserved reservation can be checked in (BR-05),
        /// and the room is marked Occupied in the same transaction.
        /// </summary>
        public static OperationResult CheckIn(int reservationId)
        {
            return ChangeStatus(reservationId, ReservationStatuses.Reserved, ReservationStatuses.CheckedIn, "checked in", RoomStatuses.Occupied);
        }

        /// <summary>
        /// Checks a guest out. Only a Checked In reservation can be checked out (BR-06),
        /// and the room is set back to Available in the same transaction.
        /// </summary>
        public static OperationResult CheckOut(int reservationId)
        {
            return ChangeStatus(reservationId, ReservationStatuses.CheckedIn, ReservationStatuses.CheckedOut, "checked out", RoomStatuses.Available);
        }

        /// <summary>
        /// The shared body of cancel, check in and check out: confirm the caller is
        /// allowed, confirm the reservation is in the status the move requires,
        /// then write the new status and the room status together.
        /// </summary>
        private static OperationResult ChangeStatus(int reservationId, string requiredStatus, string newStatus, string action, string? roomStatus = null)
        {
            ReservationDetails? reservation = LoadForAction(reservationId, out OperationResult? problem);
            if (reservation == null)
            {
                return problem!;
            }

            if (reservation.Status != requiredStatus)
            {
                return OperationResult.Fail($"Reservation #{reservationId} cannot be {action} because it is {reservation.Status}.");
            }

            using SqliteConnection connection = Database.OpenConnection();
            using SqliteTransaction transaction = connection.BeginTransaction(deferred: false);

            bool updated = ReservationRepository.UpdateStatus(connection, transaction, reservationId, newStatus);
            if (!updated)
            {
                transaction.Rollback();
                return OperationResult.Fail($"Reservation #{reservationId} could not be found. The list has been refreshed.");
            }

            // Only check in and check out change the room; cancel leaves it alone.
            if (roomStatus != null)
            {
                RoomRepository.SetStatus(connection, transaction, reservation.RoomId, roomStatus);
            }

            transaction.Commit();

            return OperationResult.Ok($"Reservation #{reservationId} {action}.", reservationId);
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
