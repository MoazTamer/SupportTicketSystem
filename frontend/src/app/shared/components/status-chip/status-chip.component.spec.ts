import { TestBed } from '@angular/core/testing';
import { StatusChipComponent } from './status-chip.component';

describe('StatusChipComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StatusChipComponent]
    }).compileComponents();
  });

  it('derives the correct CSS class for a status chip', () => {
    const fixture = TestBed.createComponent(StatusChipComponent);
    fixture.componentInstance.kind = 'status';
    fixture.componentInstance.value = 'InProgress';

    expect(fixture.componentInstance.cssClass).toBe('status-inprogress');
  });

  it('derives the correct CSS class for a priority chip', () => {
    const fixture = TestBed.createComponent(StatusChipComponent);
    fixture.componentInstance.kind = 'priority';
    fixture.componentInstance.value = 'Critical';

    expect(fixture.componentInstance.cssClass).toBe('priority-critical');
  });

  it('renders the readable (spaced) value text', () => {
    const fixture = TestBed.createComponent(StatusChipComponent);
    fixture.componentInstance.kind = 'status';
    fixture.componentInstance.value = 'InProgress';
    fixture.detectChanges();

    const text = (fixture.nativeElement as HTMLElement).textContent?.trim();
    expect(text).toBe('In Progress');
  });
});
