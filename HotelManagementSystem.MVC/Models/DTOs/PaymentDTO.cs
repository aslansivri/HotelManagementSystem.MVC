namespace HotelManagementSystem.MVC.Models.DTOs
{
    public class PaymentDTO
    {
        public int Id { get; set; }

        public int ReservationId { get; set; }

        public DateTime PaymentDate { get; set; }

        public decimal Amount { get; set; }

        public string Description { get; set; }

    }
}
