using API.Model;   // nhớ thêm namespace Models
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _http;

        public WeatherForecastController(IConfiguration config)
        {
            _config = config;
            _http = new HttpClient();
        }

        // GET /WeatherForecast/forecast?city=Ho Chi Minh
        [HttpGet("forecast")]
        public async Task<IActionResult> GetForecast(string city = "Ho Chi Minh")
        {
            try
            {
                city = city.ToLower().Trim();

                string realCity = city switch
                {
                    "dongthap" => "Dong Thap",
                    "hanoi" => "Ha Noi",
                    "dalat" => "Da Lat",
                    "hcm" => "Ho Chi Minh",
                    _ => city   // Nếu nhập tự do thì dùng nguyên
                };
                // Lấy cấu hình từ appsettings.json
                var apiKey = _config["WeatherSettings:ApiKey"];
                var baseUrl = _config["WeatherSettings:BaseUrl"];

                // Tạo URL gọi OpenWeatherMap
                var url = $"{baseUrl}?q={city}&appid={apiKey}&units=metric";

                // Gọi API
                var response = await _http.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return BadRequest("Không thể lấy dữ liệu thời tiết.");

                // Đọc nội dung JSON
                var json = await response.Content.ReadAsStringAsync();

                // Chuyển JSON thành object WeatherResponse
                var data = JsonSerializer.Deserialize<WeatherResponse>(json);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest("Lỗi: " + ex.Message);
            }
        }
    }
}