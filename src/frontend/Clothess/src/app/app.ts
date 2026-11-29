import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  imports: [RouterOutlet],
  selector: 'app-root',
  styleUrl: './styles/main.scss',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('Clothess');
}
