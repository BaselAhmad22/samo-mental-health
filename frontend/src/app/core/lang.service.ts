import { Injectable, signal, computed, effect } from '@angular/core';
import { DICT, DictKey, Lang } from './i18n';

@Injectable({ providedIn: 'root' })
export class LangService {
  readonly lang = signal<Lang>(this.readInitial());
  readonly dir = computed(() => (this.lang() === 'ar' ? 'rtl' : 'ltr'));

  constructor() {
    effect(() => {
      const lang = this.lang();
      const dir = lang === 'ar' ? 'rtl' : 'ltr';
      document.documentElement.lang = lang;
      document.documentElement.dir = dir;
      localStorage.setItem('samo_lang', lang);
    });
  }

  t(key: DictKey): string {
    return DICT[key][this.lang()];
  }

  toggle(): void {
    this.lang.update(l => (l === 'ar' ? 'en' : 'ar'));
  }

  set(lang: Lang): void {
    this.lang.set(lang);
  }

  private readInitial(): Lang {
    const saved = localStorage.getItem('samo_lang');
    if (saved === 'ar' || saved === 'en') return saved;
    return 'ar';
  }
}
