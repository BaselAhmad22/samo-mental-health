import { Component, inject } from '@angular/core';
import { LangService } from '../../core/lang.service';
import { WHATSAPP_NUMBER, whatsappUrl } from '../../core/whatsapp';
import { DICT } from '../../core/i18n';

@Component({
  selector: 'app-book-page',
  standalone: true,
  imports: [],
  templateUrl: './book.page.html',
  styleUrl: './book.page.scss'
})
export class BookPage {
  readonly lang = inject(LangService);
  readonly phoneDisplay = '+60 17-970 9386';
  readonly phoneRaw = WHATSAPP_NUMBER;

  get whatsappHref(): string {
    return whatsappUrl(DICT.bookWhatsappMessage.ar, DICT.bookWhatsappMessage.en, this.lang.lang());
  }
}
