using System;
using System.Collections.Generic;
using HotelManagementSystem_Solo.Data;
using HotelManagementSystem_Solo.Models;

namespace HotelManagementSystem_Solo.Services
{
    /// <summary>
    /// Answers the question "which rooms are free for these dates?".
    /// It checks the dates first so a bad range never reaches the database.
    /// </summary>
    public static class RoomService
    {
        /// <summary>
        /// Checks a stay's dates against BR-01, BR-02 and BR-03 and explains
        /// the first problem it finds. Used by every form that picks dates.
        /// </summary>
        public static OperationResult ValidateDates(DateTime checkIn, DateTime checkOut)
        {
            if (checkIn == default || checkOut == default)
            {
                return OperationResult.Fail("Enter a check-in date and a check-out date.");
            }

            if (checkOut.Date <= checkIn.Date)
            {
                return OperationResult.Fail("The check-out date must be after the check-in date.");
            }

            if (checkIn.Date < DateTime.Today)
            {
                return OperationResult.Fail("The check-in date cannot be in the past.");
            }

            return OperationResult.Ok(string.Empty);
        }

        /// <summary>
        /// Returns the rooms that are free for the whole stay between check-in and
        /// check-out, ordered by room number. Returns an empty list when the dates
        /// are not valid; call ValidateDates first to show the user why.
        /// </summary>
        public static List<Room> SearchAvailable(DateTime checkIn, DateTime checkOut)
        {
            if (!ValidateDates(checkIn, checkOut).Success)
            {
                return new List<Room>();
            }

            return RoomRepository.GetAvailable(checkIn.Date, checkOut.Date);
        }

        /// <summary>
        /// Returns every room with whether it can be booked for the dates, so the
        /// Search rooms screen can show at a glance which rooms are free and which
        /// are booked or occupied. Returns an empty list when the dates are not valid.
        /// </summary>
        public static List<RoomAvailability> GetRoomsForDates(DateTime checkIn, DateTime checkOut)
        {
            if (!ValidateDates(checkIn, checkOut).Success)
            {
                return new List<RoomAvailability>();
            }

            return RoomRepository.GetAllWithAvailability(checkIn.Date, checkOut.Date);
        }
    }
}
