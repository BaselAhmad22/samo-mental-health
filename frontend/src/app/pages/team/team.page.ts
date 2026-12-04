import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { ApiService, TherapistItem } from '../../core/api.service';
import { LangService } from '../../core/lang.service';
import { RevealDirective } from '../../shared/reveal.directive';

@Component({
  selector: 'app-team-page',
  standalone: true,
  imports: [RouterLink, RevealDirective],
  templateUrl: './team.page.html',
  styleUrl: './team.page.scss'
})
export class TeamPage implements OnInit {
  readonly lang = inject(LangService);
  private readonly api = inject(ApiService);
  therapists = signal<TherapistItem[]>([]);
  loading = signal(true);

  ngOnInit(): void {
    firstValueFrom(this.api.getTherapists())
      .then(items => this.therapists.set(items))
      .finally(() => this.loading.set(false));
  }

  nameOf(t: TherapistItem): string {
    return this.lang.lang() === 'ar' ? t.name_ar : t.name_en;
  }

  titleOf(t: TherapistItem): string {
    return this.lang.lang() === 'ar' ? t.title_ar : t.title_en;
  }

  specialtyOf(t: TherapistItem): string {
    return this.lang.lang() === 'ar' ? t.specialty_ar : t.specialty_en;
  }

  bioOf(t: TherapistItem): string {
    return this.lang.lang() === 'ar' ? t.bio_ar : t.bio_en;
  }
}
