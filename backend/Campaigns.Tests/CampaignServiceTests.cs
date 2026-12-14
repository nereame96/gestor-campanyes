using Campaigns.Api.Data;
using Campaigns.Api.DTOs;
using Campaigns.Api.Entities;
using Campaigns.Api.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Campaigns.Tests
{
    public class CampaignServiceTests
    {
        private static AppDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task GetAllAsync_WithStatusFilter_ReturnsOnlyMatchingCampaigns()
        {
            using var context = CreateInMemoryContext();
            var service = new CampaignService(context);

            var c1 = await service.CreateAsync(new CreateCampaignDTO
            {
                Nom = "Campanya Esborrany",
                PressupostTotal = 500m,
                DataInici = DateTimeOffset.UtcNow.AddDays(-1),
                DataFi = DateTimeOffset.UtcNow.AddDays(10)
            });

            var c2 = await service.CreateAsync(new CreateCampaignDTO
            {
                Nom = "Campanya Activa",
                PressupostTotal = 800m,
                DataInici = DateTimeOffset.UtcNow.AddDays(-1),
                DataFi = DateTimeOffset.UtcNow.AddDays(10)
            });

            await service.UpdateStatusAsync(c2.Id, CampaignStatus.ACTIVA);

            var activeCampaigns = await service.GetAllAsync(CampaignStatus.ACTIVA);

            Assert.Single(activeCampaigns);
            Assert.Equal("Campanya Activa", activeCampaigns[0].Nom);
        }

        [Fact]
        public async Task UpdateStatusAsync_NonExistentId_ThrowsKeyNotFoundException()
        {
            using var context = CreateInMemoryContext();
            var service = new CampaignService(context);

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                service.UpdateStatusAsync(Guid.NewGuid(), CampaignStatus.ACTIVA));
        }

        [Fact]
        public async Task ConsumeAsync_ValidAmount_PersistsUpdatedBudget()
        {
            using var context = CreateInMemoryContext();
            var service = new CampaignService(context);

            var created = await service.CreateAsync(new CreateCampaignDTO
            {
                Nom = "Campanya Nadal",
                PressupostTotal = 200m,
                DataInici = DateTimeOffset.UtcNow.AddDays(-1),
                DataFi = DateTimeOffset.UtcNow.AddDays(10)
            });

            await service.UpdateStatusAsync(created.Id, CampaignStatus.ACTIVA);
            var updated = await service.ConsumeAsync(created.Id, 75m);

            Assert.Equal(75m, updated.PressupostConsumit);
            Assert.Equal(CampaignStatus.ACTIVA, updated.Estat);
        }
    }
}