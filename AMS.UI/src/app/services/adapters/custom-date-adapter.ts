import { Injectable } from '@angular/core';
import { NgbDateAdapter, NgbDateStruct } from '@ng-bootstrap/ng-bootstrap';

@Injectable()
export class CustomDateAdapter extends NgbDateAdapter<string> {

  // Converts from string (dd/MM/yyyy) to NgbDateStruct
  fromModel(value: string | null): NgbDateStruct | null {
    if (!value) {
      return null;
    }
    const parts = value.split('/').map(Number); // Split by "/"
    return { day: parts[0], month: parts[1], year: parts[2] };
  }

  // Converts from NgbDateStruct to string (dd/MM/yyyy)
  toModel(date: NgbDateStruct | null): string | null {
    return date ? `${this.pad(date.day)}/${this.pad(date.month)}/${date.year}` : null;
  }

  private pad(value: number): string {
    return value < 10 ? `0${value}` : `${value}`;
  }
}
