import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';

export interface ServiceItem {
  id: number;
  name_ar: string;
  name_en: string;
  description_ar: string;
  description_en: string;
  icon_key: string;
  duration_minutes: number;
  price: number;
}

export interface TherapistItem {
  id: number;
  name_ar: string;
  name_en: string;
  title_ar: string;
  title_en: string;
  bio_ar: string;
  bio_en: string;
  specialty_ar: string;
  specialty_en: string;
  avatar_color: string;
  initials: string;
  years_experience: number;
}

export interface BookingPayload {
  service_id: number;
  therapist_id?: number | null;
  full_name: string;
  phone: string;
  email?: string;
  appointment_date: string;
  start_time: string;
  notes?: string;
  preferred_language: string;
}

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly base = environment.apiBaseUrl;

  getServices() {
    return this.http.get<ServiceItem[]>(`${this.base}/api/services`);
  }

  getTherapists() {
    return this.http.get<TherapistItem[]>(`${this.base}/api/therapists`);
  }

  getSlots(date: string, therapistId?: number | null) {
    const q = therapistId ? `&therapist_id=${therapistId}` : '';
    return this.http.get<{ date: string; slots: string[] }>(
      `${this.base}/api/appointments/slots?date=${date}${q}`
    );
  }

  createAppointment(payload: BookingPayload) {
    return this.http.post<Record<string, unknown>>(`${this.base}/api/appointments`, payload);
  }
}
