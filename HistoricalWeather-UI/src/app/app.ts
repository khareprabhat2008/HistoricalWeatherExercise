import { Component, computed, inject, signal } from '@angular/core';
import { WeatherResponse, WeatherService } from './weather.service';

type SortKey = 'date' | 'minTemp' | 'maxTemp';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  standalone: false,
  styleUrl: './weather-page.css',
})
export class App {
  private readonly weatherService = inject(WeatherService);

  protected readonly loading = signal(true);
  protected readonly data = signal<WeatherResponse | null>(null);
  protected readonly error = signal<string | null>(null);
  protected readonly sortKey = signal<SortKey>('date');
  protected readonly ascending = signal(true);
  protected readonly minFilter = signal<number | null>(null);

  protected readonly rows = computed(() => {
    const minimumTemperature = this.minFilter();
    const sortKey = this.sortKey();
    const direction = this.ascending() ? 1 : -1;

    return (this.data()?.results ?? [])
      .filter((row) =>
        minimumTemperature === null ||
        (row.minTemp !== null && row.minTemp >= minimumTemperature),
      )
      .sort((first, second) => {
        if (sortKey === 'date') {
          return first.date.localeCompare(second.date) * direction;
        }

        const firstValue = first[sortKey];
        const secondValue = second[sortKey];
        if (firstValue === secondValue) return 0;
        if (firstValue === null) return 1;
        if (secondValue === null) return -1;

        return (firstValue - secondValue) * direction;
      });
  });

  constructor() {
    this.weatherService.getWeather().subscribe({
      next: (response) => this.data.set(response),
      error: () => {
        this.error.set('Could not load weather data. Is the API running?');
        this.loading.set(false);
      },
      complete: () => this.loading.set(false),
    });
  }

  protected sortBy(key: SortKey): void {
    if (this.sortKey() === key) {
      this.ascending.update((ascending) => !ascending);
      return;
    }

    this.sortKey.set(key);
    this.ascending.set(true);
  }

  protected setMinimumTemperature(value: string): void {
    const minimum = value === '' ? null : Number(value);
    this.minFilter.set(minimum !== null && Number.isFinite(minimum) ? minimum : null);
  }
}
