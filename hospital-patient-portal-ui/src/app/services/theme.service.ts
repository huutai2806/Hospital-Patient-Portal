import { Injectable, signal, effect } from '@angular/core';

const THEME_KEY = 'hpp_theme';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  private readonly darkMode = signal(this.loadTheme());

  readonly isDark = this.darkMode.asReadonly();

  constructor() {
    effect(() => {
      const isDark = this.darkMode();
      document.documentElement.classList.toggle('dark', isDark);
      localStorage.setItem(THEME_KEY, isDark ? 'dark' : 'light');
    });
  }

  toggle(): void {
    this.darkMode.update(v => !v);
  }

  private loadTheme(): boolean {
    const saved = localStorage.getItem(THEME_KEY);
    if (saved) return saved === 'dark';
    return window.matchMedia('(prefers-color-scheme: dark)').matches;
  }
}
