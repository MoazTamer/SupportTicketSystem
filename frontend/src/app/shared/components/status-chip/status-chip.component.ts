import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReadableEnumPipe } from '../../pipes/readable-enum.pipe';

@Component({
  selector: 'app-status-chip',
  standalone: true,
  imports: [CommonModule, ReadableEnumPipe],
  template: `<span class="chip" [ngClass]="cssClass">{{ value | readableEnum }}</span>`,
  styles: [`
    .chip {
      display: inline-block;
      padding: 2px 10px;
      border-radius: 12px;
      font-size: 12px;
      font-weight: 600;
      letter-spacing: 0.02em;
      white-space: nowrap;
    }
    .status-open { background: #e3f2fd; color: #0d47a1; }
    .status-inprogress { background: #fff8e1; color: #8d6e00; }
    .status-resolved { background: #e8f5e9; color: #1b5e20; }
    .status-closed { background: #eceff1; color: #37474f; }

    .priority-low { background: #e8f5e9; color: #1b5e20; }
    .priority-medium { background: #e3f2fd; color: #0d47a1; }
    .priority-high { background: #fff3e0; color: #e65100; }
    .priority-critical { background: #ffebee; color: #b71c1c; }
  `]
})
export class StatusChipComponent {
  @Input() value = '';
  @Input() kind: 'status' | 'priority' = 'status';

  get cssClass(): string {
    return `${this.kind}-${this.value.toLowerCase()}`;
  }
}
