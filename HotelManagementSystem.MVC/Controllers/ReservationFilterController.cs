using HotelManagementSystem.MVC.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagementSystem.MVC.Controllers
{
    public class ReservationFilterController : Controller
    {

        private readonly IHttpClientFactory _httpClientFactory;

        public ReservationFilterController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            

            

            var client = _httpClientFactory.CreateClient("API");
            var response = await client.GetAsync($"http://localhost:5123/api/Reservation/overview?userId=1"); 
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Rezervasyonlar alınamadı.";
                return View(new ReservationOverviewViewModel());
            }

            var result = await response.Content.ReadFromJsonAsync<ReservationOverviewViewModel>();
            if (result == null || result.AllReservations == null)
            {
                ViewBag.Error = "Veri alınamadı";
                return View(new List<ReservationOverviewViewModel>());
            }
            return View(result);
        }


        [HttpPost]
        public async Task<IActionResult> Index(ReservationFilterDTO filter)
        {
            

            filter.UserId = 1;

            var client = _httpClientFactory.CreateClient("API");
            var response = await client.PostAsJsonAsync("http://localhost:5123/api/Reservation/overview", filter);
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Filtreli rezervasyonlar alınamadı.";
                return View(new ReservationOverviewViewModel());
            }

            var result = await response.Content.ReadFromJsonAsync<ReservationOverviewViewModel>();
            return View(result);
        }


    }


}
