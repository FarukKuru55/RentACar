using Microsoft.AspNetCore.Mvc;
using RentACar.Business.Abstract;
using RentACar.Core.Entities;

namespace RentACar.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandsController : ControllerBase
    {
        private readonly IBrandService _brandService;
        public BrandsController(IBrandService brandService) => _brandService = brandService;

        [HttpGet("getall")]
        public IActionResult GetAll() => Ok(_brandService.GetAll());

        [HttpPost("add")]
        public IActionResult Add(Brand brand) { _brandService.Add(brand); return Ok("Marka eklendi."); }

        [HttpPut("guncelleme")]
        public IActionResult Update(Brand brand )
        {
            _brandService.Update(brand);
            return Ok("Marka Başarı ile güncellendi!");
        }

        [HttpDelete("sil")]
        public IActionResult Delete (int id)
        {
            var brandToDelete = _brandService.GetById(id);
            if (brandToDelete == null) return BadRequest("Böyle bir marka bulunamadı!");

            _brandService.Delete(brandToDelete);
            return Ok("Marka başarıyla silindi");
        }
    }
}