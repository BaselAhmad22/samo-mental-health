import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LangService } from '../../core/lang.service';
import { RevealDirective } from '../../shared/reveal.directive';

@Component({
  selector: 'app-home-page',
  standalone: true,
  imports: [RouterLink, RevealDirective],
  templateUrl: './home.page.html',
  styleUrl: './home.page.scss'
})
export class HomePage {
  readonly lang = inject(LangService);
}
