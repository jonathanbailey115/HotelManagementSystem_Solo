namespace HotelManagementSystem_Solo.Models
{
    /// <summary>
    /// The result of a service call. Services return this for expected failures
    /// (for example "that room is not free") instead of throwing.
    /// </summary>
    public class OperationResult
    {
        // True when the operation worked, false when it was refused.
        public bool Success { get; set; }

        // Text the forms show to the user, whether it worked or not.
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// The id of the row that was created or changed, when there is one.
        /// </summary>
        public int? Id { get; set; }

        /// <summary>
        /// A successful result, optionally carrying the id of the affected row.
        /// </summary>
        public static OperationResult Ok(string message, int? id = null)
        {
            return new OperationResult { Success = true, Message = message, Id = id };
        }

        /// <summary>
        /// A failed result. The message is shown to the user.
        /// </summary>
        public static OperationResult Fail(string message)
        {
            return new OperationResult { Success = false, Message = message };
        }
    }
}
