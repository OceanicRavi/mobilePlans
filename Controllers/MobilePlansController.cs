using Microsoft.AspNetCore.Mvc;
using TwoDegrees.MobilePlans.API.Interfaces;
using TwoDegrees.MobilePlans.API.Models;

namespace TwoDegrees.MobilePlans.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MobilePlansController : ControllerBase
    {
        private readonly IMobilePlanService _mobilePlanService;
        public MobilePlansController(IMobilePlanService service) 
        {
            _mobilePlanService = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() 
        { 
            return Ok(await _mobilePlanService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var plan = await _mobilePlanService.GetByIdAsync(id);
            return plan == null ? NotFound() : Ok(plan);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mobilePlanService.DeleteAsync(id);
            return result ? NoContent() : NotFound();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, MobilePlan plan)
        {
            if (id != plan.Id) return BadRequest();
            var result = await _mobilePlanService.UpdateAsync(plan);
            return result ? NoContent() : NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Create(MobilePlan plan)
        {
            
            var result = await _mobilePlanService.AddAsync(plan);
            return Ok(result);
        }
    }
}
