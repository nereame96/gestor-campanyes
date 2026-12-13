using Campaigns.Api.Entities;
using Xunit;

namespace Campaigns.Tests
{
    public class CampaignTests
    {
        private static readonly DateTime Start = new(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc);
        private static readonly DateTime End = new(2026, 8, 31, 0, 0, 0, DateTimeKind.Utc);
        private static readonly DateTime Now = new(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc);

        [Fact]
        public void Constructor_ValidData_CreatesDraftCampaign()
        {
            var campaign = new Campaign("Campanya Estiu", 1500m, Start, End);

            Assert.NotEqual(Guid.Empty, campaign.Id);
            Assert.Equal(CampaignStatus.ESBORRANY, campaign.Estat);
            Assert.Equal(0m, campaign.PressupostConsumit);
        }

        [Theory]
        [InlineData(0, 30)]
        [InlineData(-10, 30)]
        [InlineData(100, 0)]
        [InlineData(100, -1)]
        public void Constructor_InvalidData_Throws(int budget, int durationDays)
        {
            Assert.Throws<ArgumentException>(() =>
                new Campaign("Campanya Estiu", budget, Start, Start.AddDays(durationDays)));
        }

        [Fact]
        public void Consume_ReachingTotalBudget_FinishesCampaign()
        {
            var campaign = new Campaign("Campanya Estiu", 100m, Start, End);
            campaign.Activate(Now);

            campaign.Consume(60m, Now);
            Assert.Equal(CampaignStatus.ACTIVA, campaign.Estat);

            campaign.Consume(40m, Now);
            Assert.Equal(100m, campaign.PressupostConsumit);
            Assert.Equal(CampaignStatus.FINALITZADA, campaign.Estat);
        }
    }
}
