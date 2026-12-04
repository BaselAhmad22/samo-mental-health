import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { ApiService, TherapistDetail } from '../../core/api.service';
import { LangService } from '../../core/lang.service';

@Component({
  selector: 'app-therapist-page',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './therapist.page.html',
  styleUrl: './therapist.page.scss'
})
export class TherapistPage implements OnInit {
  readonly lang = inject(LangService);
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);

  therapist = signal<TherapistDetail | null>(null);
  loading = signal(true);
  missing = signal(false);

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id) {
      this.missing.set(true);
      this.loading.set(false);
      return;
    }

    firstValueFrom(this.api.getTherapist(id))
      .then(item => this.therapist.set(item))
      .catch(() => this.missing.set(true))
      .finally(() => this.loading.set(false));
  }

  pick(ar: string, en: string): string {
    return this.lang.lang() === 'ar' ? ar : en;
  }
}
