using System.ComponentModel.DataAnnotations.Schema;

namespace HotelApp.Models
{
    public class Booking
    {
        public enum BookingStatus
        {
            Reserved,
            CheckedIn,
            CheckedOut,
            Cancelled
        }

        public int Id { get; set; }

        public int RoomNumber { get; set; }
        [ForeignKey(nameof(RoomNumber))]
        public Room Room { get; set; } 

        public int CustomerId { get; set; } 
        [ForeignKey(nameof(CustomerId))]
        public Customer Customer { get; set; } 

        public int EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public Employee Employee { get; set; } 

        public DateTime PlannedCheckIn { get; set; }
        public DateTime PlannedCheckOut { get; set; }

        public BookingStatus Status { get; set; }
    }

}
