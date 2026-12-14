using Campaigns.Api.Entities;
using System.ComponentModel.DataAnnotations;

namespace Campaigns.Api.DTOs
{
    public class UpdateCampaignStatusDTO
    {
        [Required]
        public CampaignStatus Estat { get; set; }
    }
}
