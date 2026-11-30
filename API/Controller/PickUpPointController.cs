using API.DTO;
using API.Interfaces;
using API.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PVZController : ControllerBase
    {
        private readonly IPVZService _service;
        public PVZController(IPVZService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return result.ToActionResult();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PickUpPointDTO pickup)
        {
            if (pickup == null || string.IsNullOrWhiteSpace(pickup.Address))
            {
                return BadRequest("Введите адрес пункта выдачи");
            }
               
            var result = await _service.CreateAsync(pickup);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PickUpPointDTO pickup)
        {
            if (pickup == null || string.IsNullOrWhiteSpace(pickup.Address))
            {
                return BadRequest("Введите адрес пункта выдачи");
            }
                
            var result = await _service.UpdateAsync(id, pickup);
            if (result == null)
            {
                return NotFound("Пункт выдачи не найден");
            }
                
            return Ok(result);
        }
    }
}
