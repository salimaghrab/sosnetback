using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;

namespace SOS_main.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SiteController : ControllerBase
    {
        private readonly ISiteDAO _siteService;

        public SiteController(ISiteDAO siteService)
        {
            _siteService = siteService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Site>>> GetAllSites()
        {
            try
            {
                var sites = await _siteService.GetAllSitesAsync();
                return Ok(sites);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Site>> GetSiteById(Guid id)
        {
            try
            {
                var site = await _siteService.GetSiteByIdAsync(id);
                if (site == null)
                    return NotFound($"Site with ID {id} not found");
                return Ok(site);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult> CreateSite([FromBody] Site site)
        {
            try
            {
                if (site == null)
                    return BadRequest("Site data is required");

                site.Id = Guid.NewGuid();
                await _siteService.AddSiteAsync(site);
                return CreatedAtAction(nameof(GetSiteById), new { id = site.Id }, site);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteSite(Guid id)
        {
            try
            {
                var exists = await _siteService.SiteExistsAsync(id);
                if (!exists)
                    return NotFound($"Site with ID {id} not found");

                var deleted = await _siteService.DeleteSiteAsync(id);
                if (!deleted)
                    return StatusCode(500, "Failed to delete site");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("search/client/{clientName}")]
        public async Task<ActionResult<List<Site>>> FindByClientName(string clientName)
        {
            try
            {
                var sites = await _siteService.FindByClientNameAsync(clientName);
                return Ok(sites);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("search/location/{location}")]
        public async Task<ActionResult<List<Site>>> FindByLocation(string location)
        {
            try
            {
                var sites = await _siteService.FindByLocationAsync(location);
                return Ok(sites);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("search/sitename/{siteName}")]
        public async Task<ActionResult<List<Site>>> FindBySiteName(string siteName)
        {
            try
            {
                var sites = await _siteService.FindBySiteNameAsync(siteName);
                return Ok(sites);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
