using System.ComponentModel.DataAnnotations;

namespace HotelApp.Models
{
    public class Employee
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string JobTitle { get; set; }
        [Required]
        public string Phone { get; set; }
        [Required]
        public string Address { get; set; }


        public ICollection<Booking> Bookings { get; set; }
        public ICollection<CheckIn> CheckIns { get; set; }
        public ICollection<CheckOut> CheckOuts { get; set; }
    }

}
