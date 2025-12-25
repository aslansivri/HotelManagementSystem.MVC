namespace HotelManagementSystem.MVC.Models.DTOs
{
    public class RoomCalendarDto
    {
        public int RoomId { get; set; }

        public string RoomType { get; set; }
        public string roomNumber { get; set; }
        public List<CalendarReservationDto> reservations { get; set; } = new List<CalendarReservationDto>();
    }
}
