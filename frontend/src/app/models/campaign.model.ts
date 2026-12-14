
export type CampaignStatus = 'ESBORRANY' | 'ACTIVA' | 'PAUSADA' | 'FINALITZADA';


export interface Campaign {
  id: string;
  nom: string;
  pressupostTotal: number;
  pressupostConsumit: number;
  dataInici: string;
  dataFi: string;
  estat: CampaignStatus;
}

export interface CreateCampaign {
  nom: string;
  pressupostTotal: number;
  dataInici: string;
  dataFi: string;
}
