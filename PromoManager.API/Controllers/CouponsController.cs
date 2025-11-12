using Microsoft.AspNetCore.Mvc;
using PromoManager.Application.Services;

namespace PromoManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CouponsController : ControllerBase
    {
        private readonly CouponAppService servicio;

        public CouponsController(CouponAppService service)
        {
            servicio = service;
        }

        [HttpPost]
        public IActionResult Create([FromBody] CouponRequest request)
        {
            var cupon = servicio.Create(request.Kind, request.Amount, request.ExpiresAt);
            return Ok(cupon);
        }

        [HttpGet]
        public IActionResult List() => Ok(servicio.List());

        [HttpGet("{code}")]
        public IActionResult GetByCode(string code)
        {
            var cupon = servicio.GetByCode(code);
            if (cupon == null) return NotFound();
            return Ok(cupon);
        }

        [HttpPost("{code}/deactivate")]
        public IActionResult Deactivate(string code)
        {
            servicio.Deactivate(code);
            return Ok();
        }

        [HttpDelete("{code}")]
        public IActionResult Delete(string code)
        {
            servicio.Delete(code);
            return Ok();
        }

        [HttpGet("{code}/validate")]
        public IActionResult Validate(string code)
        {
            var resultado = servicio.Validate(code);
            return Ok(resultado);
        }
    }

    public class CouponRequest
    {
        public string Kind { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }
}
