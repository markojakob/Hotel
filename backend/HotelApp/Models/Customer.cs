using System.ComponentModel.DataAnnotations;

namespace HotelApp.Models
{
    public class Customer 
    {
        public int Id { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string Phone { get; set; }
        [Required]
        public string Email { get; set; }
        public string Address { get; set; }

        public ICollection<Booking> Bookings { get; set; }
    }
}
