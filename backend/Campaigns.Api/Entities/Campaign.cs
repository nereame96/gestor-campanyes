namespace Campaigns.Api.Entities;

public class Campaign
{
    public Guid Id { get; private set; }
    public string Nom { get; private set; } = string.Empty;
    public decimal PressupostTotal { get; private set; }
    public decimal PressupostConsumit { get; private set; }
    public DateTime DataInici { get; private set; }
    public DateTime DataFi { get; private set; }
    public CampaignStatus Estat { get; private set; }

    private Campaign() { }

    public Campaign(string nom, decimal pressupostTotal, DateTime dataInici, DateTime dataFi)
    {
        if (string.IsNullOrWhiteSpace(nom) || nom.Trim().Length < 3)
            throw new ArgumentException("El nom ha de tenir mínim 3 caràcters.", nameof(nom));
        if (pressupostTotal <= 0)
            throw new ArgumentException("El pressupost ha de ser més gran que 0.", nameof(pressupostTotal));
        if (dataFi <= dataInici)
            throw new ArgumentException("La data de fi ha de ser posterior a la d'inici.", nameof(dataFi));

        Id = Guid.NewGuid();
        Nom = nom.Trim();
        PressupostTotal = pressupostTotal;
        DataInici = dataInici;
        DataFi = dataFi;
        Estat = CampaignStatus.ESBORRANY;
    }

    public void Activate(DateTime now)
    {
        EnsureNotFinished();
        if (now > DataFi)
            throw new InvalidOperationException("La campanya ha caducat.");
        if (PressupostConsumit >= PressupostTotal)
            throw new InvalidOperationException("El pressupost està esgotat.");

        Estat = CampaignStatus.ACTIVA;
    }

    public void Pause()
    {
        EnsureNotFinished();
        if (Estat != CampaignStatus.ACTIVA)
            throw new InvalidOperationException("Només es pot pausar una campanya activa.");

        Estat = CampaignStatus.PAUSADA;
    }

    public void Consume(decimal import, DateTime now)
    {
        if (import <= 0)
            throw new ArgumentException("L'import ha de ser més gran que 0.", nameof(import));
        if (Estat != CampaignStatus.ACTIVA)
            throw new InvalidOperationException("La campanya no està activa.");
        if (now < DataInici || now > DataFi)
            throw new InvalidOperationException("La campanya està fora del període de vigència.");
        if (import > PressupostTotal - PressupostConsumit)
            throw new InvalidOperationException("El consum supera el pressupost.");

        PressupostConsumit += import;

        if (PressupostConsumit == PressupostTotal)
            Estat = CampaignStatus.FINALITZADA;
    }

    private void EnsureNotFinished()
    {
        if (Estat == CampaignStatus.FINALITZADA)
            throw new InvalidOperationException("Una campanya finalitzada no pot canviar d'estat.");
    }
}