using System.ComponentModel.DataAnnotations;

namespace Campaigns.Api.DTOs
{
    public class ConsumeCampaignDTO
    {
        [Required]
        public decimal Import {  get; set; }
    }
}
