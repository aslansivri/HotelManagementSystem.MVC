namespace HotelManagementSystem.MVC.Models.DTOs
{
    public class ReservationOverviewViewModel
    {
        public List<ReservationListDTO> AllReservations { get; set; }

        public List<ReservationListDTO> TodayNewReservations { get; set; }

        public List<ReservationListDTO> TodayCheckIns { get; set; }

        public List<ReservationListDTO> TodayCheckOuts { get; set; }

        public List<ReservationListDTO> CurrentlyStaying { get; set; }

        public List<ReservationListDTO> CancelledReservations { get; set; }

        public ReservationFilterDTO Filters { get; set; } = new();
    }
}
