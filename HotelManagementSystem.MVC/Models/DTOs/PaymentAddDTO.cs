namespace HotelManagementSystem.MVC.Models.DTOs
{
    public class PaymentAddDTO
    {
        public int ReservationId { get; set; }

        public DateTime PaymentDate { get; set; }

        public decimal Amount { get; set; }

        public string Description { get; set; }
    }
}
