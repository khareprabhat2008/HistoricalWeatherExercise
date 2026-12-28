import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

export interface WeatherEntry {
  date: string;
  minTemp: number | null;
  maxTemp: number | null;
  precipitation: number | null;
  status: string;
  error: string | null;
}

export interface WeatherResponse {
  results: WeatherEntry[];
  errors: { input: string; message: string }[];
}

@Injectable({ providedIn: 'root' })
export class WeatherService {
  private http = inject(HttpClient);
  getWeather() { return this.http.get<WeatherResponse>('/api/weather'); }
}
