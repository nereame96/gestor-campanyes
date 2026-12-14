using Campaigns.Api.DTOs;
using Campaigns.Api.Entities;
using Campaigns.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Campaigns.Api.Controllers
{
    [ApiController]
    [Route("campaigns")]
    public class CampaignsController : ControllerBase
    {
        private readonly ICampaignService campaignService;

        public CampaignsController(ICampaignService campaignService)
        {
            this.campaignService = campaignService;
        }

        [HttpPost]
        public async Task<ActionResult<CampaignDTO>> Create([FromBody] CreateCampaignDTO dto)
        {
            try
            {
                var created = await campaignService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<CampaignDTO>>> GetAll([FromQuery] CampaignStatus? estat)
        {
            var campaigns = await campaignService.GetAllAsync(estat);
            return Ok(campaigns);
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<ActionResult<CampaignDTO>> UpdateStatus(Guid id, [FromBody] UpdateCampaignStatusDTO dto)
        {
            try
            {
                var updated = await campaignService.UpdateStatusAsync(id, dto.Estat);
                return Ok(updated);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
        }

        [HttpPost("{id:guid}/consume")]
        public async Task<ActionResult<CampaignDTO>> Consume(Guid id, [FromBody] ConsumeCampaignDTO dto)
        {
            try
            {
                var updated = await campaignService.ConsumeAsync(id, dto.Import);
                return Ok(updated);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
        }
    }
}