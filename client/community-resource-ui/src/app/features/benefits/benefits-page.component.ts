import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BenefitApiService } from '../../core/services/benefit-api.service';
import { Benefit } from '../../core/models/benefit.model';

@Component({
  selector: 'app-benefits-page',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './benefits-page.component.html',
  styleUrl: './benefits-page.component.scss'
})
export class BenefitsPageComponent implements OnInit {
  private readonly benefitApi = inject(BenefitApiService);

  benefits: Benefit[] = [];
  loading = true;
  error: string | null = null;

  ngOnInit(): void {
    this.benefitApi.list().subscribe({
      next: (benefits) => {
        this.benefits = benefits;
        this.loading = false;
      },
      error: () => {
        this.error = 'Unable to load benefits. Please try again later.';
        this.loading = false;
      }
    });
  }
}
