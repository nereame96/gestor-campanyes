using Campaigns.Api.DTOs;
using Campaigns.Api.Entities;

namespace Campaigns.Api.Services
{
    public interface ICampaignService
    {
        Task<CampaignDTO> CreateAsync(CreateCampaignDTO dto);
        Task<List<CampaignDTO>> GetAllAsync(CampaignStatus? estat);
        Task<CampaignDTO> UpdateStatusAsync(Guid id, CampaignStatus estat);
        Task<CampaignDTO> ConsumeAsync(Guid id, decimal import);
    }
}