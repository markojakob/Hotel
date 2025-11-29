namespace HotelApp.Models
{
    public class RoomCategory 
    {
        public int Id { get; set; }
        public string RoomType { get; set; }
        public decimal RoomPrice { get; set; }

        public ICollection<Room> Rooms { get; set; }
    }
}
