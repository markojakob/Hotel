using System.ComponentModel.DataAnnotations.Schema;

namespace HotelApp.Models
{
    public class Room
    {
        public enum CurrentStatus
        {
            Vacant,
            Occupied
        }

        public int Id { get; set; }
        public int RoomNumber { get; set; }
        public int CategoryId { get; set; }
        [ForeignKey(nameof(CategoryId))]
        public RoomCategory RoomCategory { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

        public CurrentStatus Status { get; set; } = CurrentStatus.Vacant;
    }
}
