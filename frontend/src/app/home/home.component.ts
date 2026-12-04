import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { LangService } from '../core/lang.service';
import { ApiService, ServiceItem, TherapistItem } from '../core/api.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss'
})
export class HomeComponent implements OnInit {
  readonly lang = inject(LangService);
  private readonly api = inject(ApiService);

  services = signal<ServiceItem[]>([]);
  therapists = signal<TherapistItem[]>([]);
  slots = signal<string[]>([]);
  loading = signal(true);
  submitting = signal(false);
  success = signal<{ reference: string; message: string } | null>(null);
  error = signal('');
  revealed = signal(false);

  form = {
    full_name: '',
    phone: '',
    email: '',
    service_id: 0,
    therapist_id: 0,
    appointment_date: '',
    start_time: '',
    notes: ''
  };

  minDate = computed(() => {
    const d = new Date();
    return d.toISOString().slice(0, 10);
  });

  ngOnInit(): void {
    requestAnimationFrame(() => this.revealed.set(true));

    Promise.all([
      firstValueFrom(this.api.getServices()),
      firstValueFrom(this.api.getTherapists())
    ])
      .then(([services, therapists]) => {
        this.services.set(services ?? []);
        this.therapists.set(therapists ?? []);
        if (services?.length) this.form.service_id = services[0].id;
        const tomorrow = new Date();
        tomorrow.setDate(tomorrow.getDate() + 1);
        this.form.appointment_date = tomorrow.toISOString().slice(0, 10);
        this.loadSlots();
      })
      .catch(() => this.error.set(this.lang.t('errorGeneric')))
      .finally(() => this.loading.set(false));
  }

  loadSlots(): void {
    if (!this.form.appointment_date) return;
    const tid = this.form.therapist_id || null;
    this.api.getSlots(this.form.appointment_date, tid).subscribe({
      next: res => {
        this.slots.set(res.slots);
        if (!res.slots.includes(this.form.start_time)) this.form.start_time = '';
      },
      error: () => this.slots.set([])
    });
  }

  nameOf(item: { name_ar: string; name_en: string }): string {
    return this.lang.lang() === 'ar' ? item.name_ar : item.name_en;
  }

  titleOf(item: TherapistItem): string {
    return this.lang.lang() === 'ar' ? item.title_ar : item.title_en;
  }

  bioOf(item: TherapistItem): string {
    return this.lang.lang() === 'ar' ? item.bio_ar : item.bio_en;
  }

  specialtyOf(item: TherapistItem): string {
    return this.lang.lang() === 'ar' ? item.specialty_ar : item.specialty_en;
  }

  descOf(item: ServiceItem): string {
    return this.lang.lang() === 'ar' ? item.description_ar : item.description_en;
  }

  scrollTo(id: string): void {
    document.getElementById(id)?.scrollIntoView({ behavior: 'smooth', block: 'start' });
  }

  submit(): void {
    this.error.set('');
    this.success.set(null);
    this.submitting.set(true);

    this.api
      .createAppointment({
        service_id: Number(this.form.service_id),
        therapist_id: this.form.therapist_id ? Number(this.form.therapist_id) : null,
        full_name: this.form.full_name,
        phone: this.form.phone,
        email: this.form.email || undefined,
        appointment_date: this.form.appointment_date,
        start_time: this.form.start_time,
        notes: this.form.notes || undefined,
        preferred_language: this.lang.lang()
      })
      .subscribe({
        next: res => {
          const reference = String(res['booking_reference'] ?? '');
          const message =
            this.lang.lang() === 'ar'
              ? String(res['message_ar'] ?? '')
              : String(res['message_en'] ?? '');
          this.success.set({ reference, message });
          this.submitting.set(false);
          this.form.notes = '';
          this.loadSlots();
        },
        error: err => {
          const msg = err?.error?.message || this.lang.t('errorGeneric');
          this.error.set(msg);
          this.submitting.set(false);
        }
      });
  }
}
