using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;

namespace SOS_main.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandsController : ControllerBase
    {
        private readonly IBrandDAO _brandDAO;

        public BrandsController(IBrandDAO brandDAO)
        {
            _brandDAO = brandDAO;
        }

        [HttpGet]
        public async Task<ActionResult<List<Brand>>> GetAllBrands()
        {
            try
            {
                var brands = await _brandDAO.GetAllBrandsAsync();
                return Ok(brands);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Brand>> GetBrandById(Guid id)
        {
            try
            {
                var brand = await _brandDAO.GetBrandByIdAsync(id);
                if (brand == null)
                {
                    return NotFound($"Brand with ID {id} not found");
                }
                return Ok(brand);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<Brand>> AddBrand([FromBody] Brand brand)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var addedBrand = await _brandDAO.AddBrandAsync(brand);
                return CreatedAtAction(nameof(GetBrandById), new { id = addedBrand.Id }, addedBrand);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
