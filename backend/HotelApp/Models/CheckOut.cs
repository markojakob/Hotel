using System.ComponentModel.DataAnnotations.Schema;

namespace HotelApp.Models
{
    public class CheckOut
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public Booking Booking { get; set; }

        public int EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        public Employee Employee { get; set; }

        public DateTime CheckOutTime { get; set; } = DateTime.UtcNow;
    }
}
