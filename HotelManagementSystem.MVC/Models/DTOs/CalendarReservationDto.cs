namespace HotelManagementSystem.MVC.Models.DTOs
{
    public class CalendarReservationDto
    {

        public int Id { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string Guest { get; set; }

        public bool IsCheckedOut { get; set; }

        public bool IsCheckedIn { get; set; }
    }
}
