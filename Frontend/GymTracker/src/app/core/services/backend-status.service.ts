import { Injectable, signal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class BackendStatusService {
  private activeRequests = 0;
  private wakeTimer: ReturnType<typeof setTimeout> | null = null;

  readonly wakingUp = signal(false);

  requestStarted(): void {
    this.activeRequests++;
    if (this.wakeTimer) {
      return;
    }

    this.wakeTimer = setTimeout(() => {
      if (this.activeRequests > 0) {
        this.wakingUp.set(true);
      }
    }, 2500);
  }

  requestFinished(): void {
    this.activeRequests = Math.max(0, this.activeRequests - 1);
    if (this.activeRequests === 0) {
      this.clearTimer();
      this.wakingUp.set(false);
    }
  }

  private clearTimer(): void {
    if (this.wakeTimer) {
      clearTimeout(this.wakeTimer);
      this.wakeTimer = null;
    }
  }
}