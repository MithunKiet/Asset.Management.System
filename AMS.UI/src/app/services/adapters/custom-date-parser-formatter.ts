import { Injectable } from '@angular/core';
import { NgbDateParserFormatter, NgbDateStruct } from '@ng-bootstrap/ng-bootstrap';

@Injectable()
export class CustomDateParserFormatter extends NgbDateParserFormatter {

  // Format displayed in the input field (yyyy-MM-dd)
  format(date: NgbDateStruct | null): string {
    return date ? `${date.year}-${this.pad(date.month)}-${this.pad(date.day)}` : '';
  }

  // Parses input text (yyyy-MM-dd) into NgbDateStruct
  parse(value: string): NgbDateStruct | null {
    if (!value) {
      return null;
    }
    const parts = value.split('-').map(Number);
    return parts.length === 3 ? { year: parts[0], month: parts[1], day: parts[2] } : null;
  }

  private pad(value: number): string {
    return value < 10 ? `0${value}` : `${value}`;
  }
}
