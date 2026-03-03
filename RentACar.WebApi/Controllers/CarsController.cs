using Microsoft.AspNetCore.Mvc;
using RentACar.Business.Abstract;
using RentACar.Core.Entities;

namespace RentACar.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarsController : ControllerBase
    {
        private readonly ICarService _carService;

        // Controller sadece Service'i tanır, Context'i değil!
        public CarsController(ICarService carService)
        {
            _carService = carService;
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            var result = _carService.GetAll();
            return Ok(result);
        }

        [HttpPost("add")]
        public IActionResult Add(Car car)
        {
            _carService.Add(car);
            return Ok("Araba başarıyla eklendi.");
        }

        [HttpPut("update")]
        public IActionResult Update(Car car)
        {
            _carService.Update(car);
            return Ok("Araba başarıyla güncellendi.");
        }

        [HttpDelete("delete")]
        public IActionResult Delete(int id)
        {
            var carToDelete = _carService.GetById(id);
            if (carToDelete == null)
            {
                return BadRequest("Silinecek araba bulunamadı.");
            }
            _carService.Delete(carToDelete);
            return Ok("Araba başarıyla silindi.");
        }

        [HttpGet("getcarddetails")]
        public IActionResult GetCarDetails()
        {
            var result = _carService.GetCarDetails();
            return Ok(result);
        }
    }
}