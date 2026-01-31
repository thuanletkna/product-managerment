import { Pipe, PipeTransform } from '@angular/core';
import { LocalizationService } from '../services/localization.service';

@Pipe({
  name: 'abpLocalization',
  standalone: true,
})
export class LocalizationPipe implements PipeTransform {
  constructor(private localizationService: LocalizationService) {}

  transform(value: string, ...args: string[]): string {
    if (!value) return '';
    return this.localizationService.instant(value, ...args);
  }
}

