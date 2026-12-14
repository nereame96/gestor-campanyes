using Campaigns.Api.Entities;

namespace Campaigns.Api.DTOs
{
    public class CampaignDTO
    {
        public Guid Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public decimal PressupostTotal { get; set; }
        public decimal PressupostConsumit { get; set; }
        public DateTime DataInici { get; set; }
        public DateTime DataFi { get; set; }
        public CampaignStatus Estat { get; set; }

        public static CampaignDTO FromEntity(Campaign campaign)
        {
            return new CampaignDTO
            {
                Id = campaign.Id,
                Nom = campaign.Nom,
                PressupostTotal = campaign.PressupostTotal,
                PressupostConsumit = campaign.PressupostConsumit,
                DataInici = campaign.DataInici,
                DataFi = campaign.DataFi,
                Estat = campaign.Estat
            };
        }
    }
}
