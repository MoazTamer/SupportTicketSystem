import { Pipe, PipeTransform } from '@angular/core';

@Pipe({ name: 'readableEnum', standalone: true })
export class ReadableEnumPipe implements PipeTransform {
  transform(value: string | null | undefined): string {
    if (!value) return '';
    return value.replace(/([a-z])([A-Z])/g, '$1 $2');
  }
}
