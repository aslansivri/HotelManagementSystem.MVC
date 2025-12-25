using System.Net.Http;
using System.Text.Json;
using HotelManagementSystem.MVC.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagementSystem.MVC.Controllers
{
    public class HomeController : Controller
    {

        private readonly IHttpClientFactory _clientFactory;

        public HomeController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task<IActionResult> Index(string startDate = null, string direction = null)
        {

            

            var client = _clientFactory.CreateClient("HotelApi");

            var calendarResponse = await client.GetAsync($"Reservation/calendar/1");
            var calendarData = new List<RoomCalendarDto>();

            if (calendarResponse.IsSuccessStatusCode)
            {
                var jsonString = await calendarResponse.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                calendarData = JsonSerializer.Deserialize<List<RoomCalendarDto>>(jsonString, options);
                ViewBag.JsonData = jsonString;
                ViewBag.ResCount = calendarData.Sum(r => r.reservations.Count);
            }
            else
            {
                ViewBag.JsonData = "Takvim verisi alınamadı.";
                ViewBag.ResCount = 0;
            }

            var dateResponse = await client.GetAsync("systemdate");
            DateTime systemDate = DateTime.Now.Date;
            if (dateResponse.IsSuccessStatusCode)
                systemDate = await dateResponse.Content.ReadFromJsonAsync<DateTime>();

            ViewBag.SystemDate = systemDate.ToString("dd.MM.yyyy");

            DateTime start;
            if (!string.IsNullOrEmpty(startDate) && DateTime.TryParse(startDate, out start))
                ViewBag.StartDate = start.ToString("yyyy-MM-dd");
            else
                ViewBag.StartDate = systemDate.AddDays(-6).ToString("yyyy-MM-dd");

            return View(calendarData);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var client = _clientFactory.CreateClient();
            var response = await client.GetAsync($"http://localhost:5123/api/Reservation/detail/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var content = await response.Content.ReadAsStringAsync();
            var dto = JsonSerializer.Deserialize<ReservationDetailDto>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            
            return View(dto);
        }

        public async Task<IActionResult> DailyPrices(int reservationId)
        {
            var client = _clientFactory.CreateClient("HotelApi");

            var response = await client.GetAsync($"Reservation/detail/{reservationId}");


            if(!response.IsSuccessStatusCode)
                return PartialView("_DailyPrices",null);

            var json = await response.Content.ReadAsStringAsync();
            var dto = JsonSerializer.Deserialize<ReservationDetailDto>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            // null kontrolü
            if (dto == null )
                return PartialView("_DailyPrices",null);

            return PartialView("_DailyPrices", dto);
        }
        public async Task<IActionResult> GeneralInfo(int reservationId)
        {
            var client = _clientFactory.CreateClient("HotelApi");
            var response = await client.GetAsync($"Reservation/detail/{reservationId}");

            if (!response.IsSuccessStatusCode)
                return Content("Hata oluştu");

            var content = await response.Content.ReadAsStringAsync();
            var dto = JsonSerializer.Deserialize<ReservationDetailDto>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return PartialView("_GeneralInfo", dto);
        }

        [HttpPost]
        public async Task<IActionResult> AddPayment([FromBody] PaymentAddDTO dto)
        {
            var client = _clientFactory.CreateClient("HotelApi");
            var response = await client.PostAsJsonAsync("Payment/add", dto);

            if (response.IsSuccessStatusCode)
                return Ok("Ödeme başarılı.");
            else
                return BadRequest("Ödeme başarısız.");
        }


        public async Task<IActionResult> Payments(int reservationId)
        {
            var client = _clientFactory.CreateClient("HotelApi");

            // Rezervasyon detayları (oda no, toplam fiyat, vb.)
            var resResponse = await client.GetAsync($"Reservation/detail/{reservationId}");
            if (!resResponse.IsSuccessStatusCode)
                return PartialView("_Payments", null);

            var resContent = await resResponse.Content.ReadAsStringAsync();
            var reservation = JsonSerializer.Deserialize<ReservationDetailDto>(resContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            // Ödemeler ve bakiye
            var balanceResponse = await client.GetAsync($"Payment/balance/{reservationId}");
            if (!balanceResponse.IsSuccessStatusCode)
                return PartialView("_Payments", null);

            var balanceContent = await balanceResponse.Content.ReadAsStringAsync();
            var balanceDto = JsonSerializer.Deserialize<PaymentBalanceDTO>(balanceContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            // ViewModel olarak birleştir
            reservation.Payments = balanceDto.Payments;
            reservation.Balance = balanceDto.Balance;

            return PartialView("_Payments", reservation);
        }

        [HttpPost]
        public async Task<IActionResult> AddReservation([FromBody] ReservationCreateDTO dto)
        {
            var client = _clientFactory.CreateClient("HotelApi");
            var response = await client.PostAsJsonAsync("Reservation/add", dto);
            if (!response.IsSuccessStatusCode)
                return BadRequest("Rezervasyon eklenemedi.");
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRooms()
        {
            var client = _clientFactory.CreateClient("HotelApi");
            var response = await client.GetAsync("Room/all");

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, "Oda verileri alınamadı.");

            var json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var rooms = JsonSerializer.Deserialize<List<RoomMiniDTO>>(json, options);

            return Ok(rooms);
        }
    }
}
