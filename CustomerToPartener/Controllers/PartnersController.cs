using CustomerToPartener.Dto;
using CustomerToPartener.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerToPartener.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PartnersController : ControllerBase
    {
        private readonly IPartnerService _service;
        public PartnersController(IPartnerService service) => _service = service;


        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var p = await _service.GetByIdAsync(id);
            if (p == null) return NotFound();
            return Ok(p);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCustomerDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCustomerDto dto)
        {
            var ok = await _service.UpdateAsync(id, dto);
            if (!ok) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _service.DeleteAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }



        [HttpPost("{id:int}/move-to-partner")]
        public async Task<IActionResult> MoveToPartner(int id)
        {
            try
            {
                var partner = await _service.MoveToPartnerAsync(id);

                if (partner == null)
                    return NotFound(new { message = "Customer not found" });

                return CreatedAtAction(
                    actionName: nameof(PartnersController.GetById),
                    controllerName: "Partners",
                    routeValues: new { id = partner.Id },
                    value: partner
                );

            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while transferring the customer.",
                    detail = ex.Message
                });
            }
        }

    }
}
