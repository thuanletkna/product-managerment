import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class LocalizationService {
  instant(key: string, ...interpolateParams: string[]): string {
    // Simple implementation - can be enhanced later
    return key.replace('::', '');
  }
}

