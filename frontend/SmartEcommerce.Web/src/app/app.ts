import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';

interface WeatherForecast {
  date: string;
  temperatureC: number;
  temperatureF: number;
  summary: string | null;
}

@Component({
  imports: [RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App implements OnInit {
  private readonly http = inject(HttpClient);

  protected readonly title = signal('SmartEcommerce');
  protected readonly forecasts = signal<WeatherForecast[]>([]);
  protected readonly loading = signal(true);
  protected readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.loadForecasts();
  }

  protected loadForecasts(): void {
    this.loading.set(true);
    this.error.set(null);
    this.http.get<WeatherForecast[]>('/api/weatherforecast').subscribe({
      next: (data) => {
        this.forecasts.set(data);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Không thể kết nối tới Backend API (/api/weatherforecast). Hãy đảm bảo Aspire AppHost đang chạy.');
        this.loading.set(false);
      },
    });
  }
}
