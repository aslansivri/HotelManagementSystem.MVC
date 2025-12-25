namespace HotelManagementSystem.MVC.Models.DTOs
{
    public class PaymentBalanceDTO
    {
        public decimal Balance { get; set; }
        public List<PaymentDTO> Payments { get; set; }
    }
}
