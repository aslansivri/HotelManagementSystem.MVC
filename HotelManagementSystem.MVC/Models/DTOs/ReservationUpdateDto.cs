namespace HotelManagementSystem.MVC.Models.DTOs
{
    public class ReservationUpdateDto
    {
        public int ReservationId { get; set; }
        public int NewRoomId { get; set; }
        public DateTime NewStartDate { get; set; }
    }
}
