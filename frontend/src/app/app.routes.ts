import { Routes } from '@angular/router';
import { ShellComponent } from './layout/shell.component';
import { HomePage } from './pages/home/home.page';
import { ServicesPage } from './pages/services/services.page';
import { TeamPage } from './pages/team/team.page';
import { TherapistPage } from './pages/therapist/therapist.page';
import { BookPage } from './pages/book/book.page';
import { AboutPage } from './pages/about/about.page';

export const routes: Routes = [
  {
    path: '',
    component: ShellComponent,
    children: [
      { path: '', component: HomePage },
      { path: 'services', component: ServicesPage },
      { path: 'team', component: TeamPage },
      { path: 'team/:id', component: TherapistPage },
      { path: 'book', component: BookPage },
      { path: 'about', component: AboutPage }
    ]
  },
  { path: '**', redirectTo: '' }
];
