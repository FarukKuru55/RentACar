using Microsoft.AspNetCore.Mvc;
using RentACar.Business.Abstract;
using RentACar.Core.Entities;

namespace RentACar.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ColorsController : ControllerBase
    {
        private readonly IColorService _colorService;
        public ColorsController(IColorService colorService) => _colorService = colorService;

        [HttpGet("getall")]
        public IActionResult GetAll() => Ok(_colorService.GetAll());

        [HttpPost("add")]
        public IActionResult Add(Color color)
        {
            _colorService.Add(color);
            return Ok("Renk eklendi.");
        } 

        [HttpPut("guncelleme")]
        public IActionResult Update(Color color)
        {
            _colorService.Update(color);
            return Ok("Renk Başarı ile güncellendi!");
        } 

        [HttpDelete("sil")]
        public IActionResult Delete(int id)
        {
            var colorToDelete = _colorService.GetById(id);
            if (colorToDelete == null)
            {
                return BadRequest("Böyle bir renk yok");
            }

            _colorService.Delete(colorToDelete);
            return Ok("Renk başarıyla silindi.");
        } 

    } 
} 