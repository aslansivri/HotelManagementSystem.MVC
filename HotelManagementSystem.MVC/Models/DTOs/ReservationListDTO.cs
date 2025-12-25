namespace HotelManagementSystem.MVC.Models.DTOs
{
    public class ReservationListDTO
    {
        public int Id { get; set; }
        public string GuestFullName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal PaidAmount { get; set; }
        public string Status { get; set; }
    }
}