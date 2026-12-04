import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { ApiService, ServiceItem, TherapistItem } from '../../core/api.service';
import { LangService } from '../../core/lang.service';

@Component({
  selector: 'app-book-page',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './book.page.html',
  styleUrl: './book.page.scss'
})
export class BookPage implements OnInit {
  readonly lang = inject(LangService);
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);

  services = signal<ServiceItem[]>([]);
  therapists = signal<TherapistItem[]>([]);
  slots = signal<string[]>([]);
  loading = signal(true);
  submitting = signal(false);
  success = signal<{ reference: string; message: string } | null>(null);
  error = signal('');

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

  minDate = computed(() => new Date().toISOString().slice(0, 10));

  ngOnInit(): void {
    const qp = this.route.snapshot.queryParamMap;
    const serviceId = Number(qp.get('service') || 0);
    const therapistId = Number(qp.get('therapist') || 0);

    Promise.all([
      firstValueFrom(this.api.getServices()),
      firstValueFrom(this.api.getTherapists())
    ])
      .then(([services, therapists]) => {
        this.services.set(services);
        this.therapists.set(therapists);
        this.form.service_id = serviceId || services[0]?.id || 0;
        this.form.therapist_id = therapistId || 0;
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
    this.api.getSlots(this.form.appointment_date, this.form.therapist_id || null).subscribe({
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
          this.success.set({
            reference: String(res['booking_reference'] ?? ''),
            message:
              this.lang.lang() === 'ar'
                ? String(res['message_ar'] ?? '')
                : String(res['message_en'] ?? '')
          });
          this.submitting.set(false);
          this.loadSlots();
        },
        error: err => {
          this.error.set(err?.error?.message || this.lang.t('errorGeneric'));
          this.submitting.set(false);
        }
      });
  }
}
