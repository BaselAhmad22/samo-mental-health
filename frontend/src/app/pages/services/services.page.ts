import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { ApiService, ServiceItem } from '../../core/api.service';
import { LangService } from '../../core/lang.service';
import { RevealDirective } from '../../shared/reveal.directive';

@Component({
  selector: 'app-services-page',
  standalone: true,
  imports: [CommonModule, RouterLink, RevealDirective],
  templateUrl: './services.page.html',
  styleUrl: './services.page.scss'
})
export class ServicesPage implements OnInit {
  readonly lang = inject(LangService);
  private readonly api = inject(ApiService);
  services = signal<ServiceItem[]>([]);
  loading = signal(true);

  ngOnInit(): void {
    firstValueFrom(this.api.getServices())
      .then(items => this.services.set(items))
      .finally(() => this.loading.set(false));
  }

  nameOf(s: ServiceItem): string {
    return this.lang.lang() === 'ar' ? s.name_ar : s.name_en;
  }

  descOf(s: ServiceItem): string {
    return this.lang.lang() === 'ar' ? s.description_ar : s.description_en;
  }
}
