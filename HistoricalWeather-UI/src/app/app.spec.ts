import { TestBed } from '@angular/core/testing';
import { RouterModule } from '@angular/router';
import { Subject } from 'rxjs';
import { beforeEach, describe, expect, it } from 'vitest';
import { App } from './app';
import { WeatherResponse, WeatherService } from './weather.service';

const weatherResponse: WeatherResponse = {
  results: [
    {
      date: '2021-02-27',
      minTemp: 10,
      maxTemp: 20,
      precipitation: 0,
      status: 'ok',
      error: null,
    },
    {
      date: '2022-06-02',
      minTemp: 21,
      maxTemp: 35,
      precipitation: 3,
      status: 'ok',
      error: null,
    },
    {
      date: '2020-07-13',
      minTemp: null,
      maxTemp: null,
      precipitation: null,
      status: 'error',
      error: 'Unable to retrieve weather data',
    },
  ],
  errors: [{ input: 'April 31, 2022', message: 'Invalid date or unsupported format' }],
};

describe('App', () => {
  let responseSubject: Subject<WeatherResponse>;

  beforeEach(async () => {
    responseSubject = new Subject<WeatherResponse>();

    await TestBed.configureTestingModule({
      imports: [RouterModule.forRoot([])],
      declarations: [App],
      providers: [
        {
          provide: WeatherService,
          useValue: { getWeather: () => responseSubject.asObservable() },
        },
      ],
    }).compileComponents();
  });

  it('shows loading until the response arrives, then renders results and invalid dates', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('[role="status"]')).toBeTruthy();

    responseSubject.next(weatherResponse);
    responseSubject.complete();
    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('h1')?.textContent).toContain('Dallas, Texas');
    expect(compiled.querySelectorAll('tbody tr')).toHaveLength(3);
    expect(compiled.textContent).toContain('April 31, 2022');
  });

  it('filters by minimum temperature and sorts results by a chosen field', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    responseSubject.next(weatherResponse);
    responseSubject.complete();
    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;
    const sortButton = Array.from(compiled.querySelectorAll('button')).find((button) =>
      button.textContent?.includes('Sort by max temp'),
    );
    sortButton?.click();
    fixture.detectChanges();

    const firstDate = compiled.querySelector('tbody tr td')?.textContent?.trim();
    expect(firstDate).toBe('2021-02-27');

    const minimumTemperature = compiled.querySelector<HTMLInputElement>('#minimum-temperature');
    expect(minimumTemperature).toBeTruthy();
    minimumTemperature!.value = '21';
    minimumTemperature!.dispatchEvent(new Event('input'));
    fixture.detectChanges();

    expect(compiled.querySelectorAll('tbody tr')).toHaveLength(1);
    expect(compiled.querySelector('tbody tr td')?.textContent?.trim()).toBe('2022-06-02');
  });

  it('shows a clear error if loading fails', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    responseSubject.error(new Error('request failed'));
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('[role="alert"]')?.textContent)
      .toContain('Could not load weather data');
  });
});
