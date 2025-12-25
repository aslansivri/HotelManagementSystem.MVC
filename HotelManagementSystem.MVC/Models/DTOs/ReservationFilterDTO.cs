namespace HotelManagementSystem.MVC.Models.DTOs
{
    public class ReservationFilterDTO
    {
        public string? GuestName { get; set; }

        public DateTime? StartDateFrom { get; set; }

        public DateTime? StartDateTo { get; set; }

        public DateTime? EndDateFrom { get; set; }

        public DateTime? EndDateTo { get; set; }

        public DateTime? CreatedDateFrom { get; set; }

        public DateTime? CreatedDateTo { get; set; }


        public string? Status { get; set; }

        public int UserId { get; set; }


    }
}