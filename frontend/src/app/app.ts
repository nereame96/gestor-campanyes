import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CampaignService } from './services/campaign.service';
import { Campaign, CampaignStatus, CreateCampaign } from './models/campaign.model';

@Component({
  selector: 'app-root',
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  private readonly campaignService = inject(CampaignService);
  private readonly fb = inject(FormBuilder);

  campaigns = signal<Campaign[]>([]);
  errorMessage = signal('');
  selectedStatus = '';

  campaignForm: FormGroup = this.fb.group({
    nom: ['', [Validators.required, Validators.minLength(3)]],
    pressupostTotal: [100, [Validators.required, Validators.min(0.01)]],
    dataInici: ['', Validators.required],
    dataFi: ['', Validators.required]
  });

  consumeAmounts: { [id: string]: number } = {};

  ngOnInit(): void {
    this.loadCampaigns();
  }

  loadCampaigns(): void {
    this.errorMessage.set('');
    this.campaignService.getAll(this.selectedStatus).subscribe({
      next: (data) => this.campaigns.set(data),
      error: (err) => this.handleError(err)
    });
  }

  onCreate(): void {
    if (this.campaignForm.invalid) return;

    this.errorMessage.set('');
    const formValue = this.campaignForm.value;
    const payload: CreateCampaign = {
      nom: formValue.nom,
      pressupostTotal: formValue.pressupostTotal,
      dataInici: new Date(formValue.dataInici).toISOString(),
      dataFi: new Date(formValue.dataFi).toISOString()
    };

    this.campaignService.create(payload).subscribe({
      next: () => {
        this.campaignForm.reset({ nom: '', pressupostTotal: 100, dataInici: '', dataFi: '' });
        this.loadCampaigns();
      },
      error: (err) => this.handleError(err)
    });
  }

  onChangeStatus(id: string, estat: CampaignStatus): void {
    this.errorMessage.set('');
    this.campaignService.updateStatus(id, estat).subscribe({
      next: () => this.loadCampaigns(),
      error: (err) => this.handleError(err)
    });
  }

  onConsume(id: string): void {
    const amount = this.consumeAmounts[id];
    if (!amount || amount <= 0) return;

    this.errorMessage.set('');
    this.campaignService.consume(id, amount).subscribe({
      next: () => {
        this.consumeAmounts[id] = 0;
        this.loadCampaigns();
      },
      error: (err) => this.handleError(err)
    });
  }

  private handleError(err: any): void {
    this.errorMessage.set(err.error?.error || 'S\'ha produït un error en la petició.');
  }
}
