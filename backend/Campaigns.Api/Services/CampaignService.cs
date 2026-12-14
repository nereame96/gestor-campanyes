using Campaigns.Api.Data;
using Campaigns.Api.DTOs;
using Campaigns.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Campaigns.Api.Services
{
    public class CampaignService : ICampaignService
    {
        private readonly AppDbContext context;

        public CampaignService(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<CampaignDTO> CreateAsync(CreateCampaignDTO dto)
        {
            var campaign = new Campaign(
                dto.Nom,
                dto.PressupostTotal,
                dto.DataInici.UtcDateTime,
                dto.DataFi.UtcDateTime
            );

            context.Campaigns.Add(campaign);
            await context.SaveChangesAsync();

            return CampaignDTO.FromEntity(campaign);
        }

        public async Task<List<CampaignDTO>> GetAllAsync(CampaignStatus? estat)
        {
            var query = context.Campaigns.AsQueryable();

            if (estat.HasValue)
            {
                query = query.Where(c => c.Estat == estat.Value);
            }

            var campaigns = await query.ToListAsync();
            return campaigns.Select(CampaignDTO.FromEntity).ToList();
        }

        public async Task<CampaignDTO> UpdateStatusAsync(Guid id, CampaignStatus estat)
        {
            var campaign = await context.Campaigns.FindAsync(id)
                ?? throw new KeyNotFoundException("No s'ha trobat la campanya.");

            switch (estat)
            {
                case CampaignStatus.ACTIVA:
                    campaign.Activate(DateTime.UtcNow);
                    break;
                case CampaignStatus.PAUSADA:
                    campaign.Pause();
                    break;
                default:
                    throw new ArgumentException("Només es pot canviar manualment a ACTIVA o PAUSADA.");
            }

            await context.SaveChangesAsync();
            return CampaignDTO.FromEntity(campaign);
        }

        public async Task<CampaignDTO> ConsumeAsync(Guid id, decimal import)
        {
            var campaign = await context.Campaigns.FindAsync(id)
                ?? throw new KeyNotFoundException("No s'ha trobat la campanya.");

            campaign.Consume(import, DateTime.UtcNow);

            await context.SaveChangesAsync();
            return CampaignDTO.FromEntity(campaign);
        }
    }
}