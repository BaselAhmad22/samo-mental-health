import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LangService } from '../../core/lang.service';
import { RevealDirective } from '../../shared/reveal.directive';

@Component({
  selector: 'app-about-page',
  standalone: true,
  imports: [RouterLink, RevealDirective],
  templateUrl: './about.page.html',
  styleUrl: './about.page.scss'
})
export class AboutPage {
  readonly lang = inject(LangService);
}
