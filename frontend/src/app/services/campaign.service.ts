import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Campaign, CampaignStatus, CreateCampaign } from '../models/campaign.model';

@Injectable({ providedIn: 'root' })
export class CampaignService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'https://localhost:7043/campaigns';

  getAll(estat?: string): Observable<Campaign[]> {
    let params = new HttpParams();
    if (estat) {
      params = params.set('estat', estat);
    }
    return this.http.get<Campaign[]>(this.apiUrl, { params });
  }

  create(dto: CreateCampaign): Observable<Campaign> {
    return this.http.post<Campaign>(this.apiUrl, dto);
  }

  updateStatus(id: string, estat: CampaignStatus): Observable<Campaign> {
    return this.http.patch<Campaign>(`${this.apiUrl}/${id}/status`, { estat });
  }

  consume(id: string, amount: number): Observable<Campaign> {
    return this.http.post<Campaign>(`${this.apiUrl}/${id}/consume`, { import: amount });
  }
}
