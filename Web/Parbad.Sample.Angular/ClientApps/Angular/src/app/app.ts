import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  imports: [RouterLink, RouterOutlet],
  template: `
    <main>
      <h1><a routerLink="/">Parbad Angular Sample</a></h1>
      <router-outlet />
    </main>
  `
})
export class App {
}
