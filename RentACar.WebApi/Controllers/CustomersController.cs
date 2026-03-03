using Microsoft.AspNetCore.Mvc;
using RentACar.Business.Abstract;
using RentACar.Core.Entities;

namespace RentACar.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet("getall")]
        public IActionResult GetAll() => Ok(_customerService.GetAll());

        [HttpPost("add")]
        public IActionResult Add(Customer customer)
        {
            _customerService.Add(customer);
            return Ok("Müşteri başarıyla kaydedildi.");
        }

        [HttpPut("update")]
        public IActionResult Update(Customer customer)
        {
            _customerService.Update(customer);
            return Ok("Müşteri bilgileri güncellendi.");
        }

        [HttpDelete("delete")]
        public IActionResult Delete(int id)
        {
            var customer = _customerService.GetById(id);
            if (customer == null) return BadRequest("Müşteri bulunamadı.");
            _customerService.Delete(customer);
            return Ok("Müşteri silindi.");
        }
    }
}