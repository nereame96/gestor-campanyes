using System.ComponentModel.DataAnnotations;

namespace Campaigns.Api.DTOs
{
    public class CreateCampaignDTO
    {
        [Required]
        [MinLength(3)]
        public required string Nom {  get; set; }

        [Required]
        public decimal PressupostTotal { get; set; }

        [Required]
        public DateTimeOffset DataInici {  get; set; }

        [Required]
        public DateTimeOffset DataFi {  get; set; }

    }
}
