namespace HotelManagementSystem.MVC.Models.DTOs
{
    public class ReservationCreateDTO
    {

        public int? GuestId { get; set; }

        public string GuestFirstName { get; set; }

        public string GuestLastName { get; set; }

        public string GuestNationalId { get; set; }

        public string GuestPhone { get; set; }

        public string GuestEmail { get; set; }



        public int RoomId { get; set; }



        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }



        public decimal? DailyPrice { get; set; }

        public decimal? TotalPrice { get; set; }

        public int UserId { get; set; }



    }
}
