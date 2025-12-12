using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Models
{
    public class Room
    {
        public enum CurrentStatus
        {
            Vacant,
            Occupied
        }

        
        [PrimaryKey]
        public int Id { get; set; }
        public int CategoryId { get; set; }
        [ForeignKey(nameof(CategoryId))]
        public RoomCategory RoomCategory { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

        public CurrentStatus Status { get; set; } = CurrentStatus.Vacant;
    }
}
