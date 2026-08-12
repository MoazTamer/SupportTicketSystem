import { Component, ElementRef, OnInit, ViewChild, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { DashboardService } from '../../core/services/dashboard.service';
import { DashboardSummary } from '../../core/models';
import { ReadableEnumPipe } from '../../shared/pipes/readable-enum.pipe';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatIconModule, MatProgressSpinnerModule, ReadableEnumPipe],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  private dashboardService = inject(DashboardService);

  @ViewChild('trendCanvas') trendCanvas?: ElementRef<HTMLCanvasElement>;

  loading = true;
  summary: DashboardSummary | null = null;

  ngOnInit(): void {
    this.dashboardService.getSummary().subscribe({
      next: (summary) => {
        this.summary = summary;
        this.loading = false;
        setTimeout(() => this.drawTrendChart(), 0);
      },
      error: () => (this.loading = false)
    });
  }

  get statusEntries(): { status: string; count: number }[] {
    if (!this.summary) return [];
    return Object.entries(this.summary.countsByStatus).map(([status, count]) => ({ status, count }));
  }

  private drawTrendChart(): void {
    const canvas = this.trendCanvas?.nativeElement;
    if (!canvas || !this.summary) return;

    const ctx = canvas.getContext('2d');
    if (!ctx) return;

    const data = this.summary.ticketsCreatedTrend;
    const width = canvas.width;
    const height = canvas.height;
    const padding = 28;

    ctx.clearRect(0, 0, width, height);

    const maxCount = Math.max(1, ...data.map((d) => d.count));
    const barWidth = (width - padding * 2) / data.length;

    ctx.strokeStyle = '#e0e0e0';
    ctx.beginPath();
    ctx.moveTo(padding, height - padding);
    ctx.lineTo(width - 8, height - padding);
    ctx.stroke();

    data.forEach((point, i) => {
      const barHeight = ((height - padding * 2) * point.count) / maxCount;
      const x = padding + i * barWidth + barWidth * 0.15;
      const y = height - padding - barHeight;

      ctx.fillStyle = '#3f51b5';
      ctx.fillRect(x, y, barWidth * 0.7, barHeight);

      if (i % 2 === 0 || data.length <= 7) {
        ctx.fillStyle = '#757575';
        ctx.font = '10px Roboto, sans-serif';
        ctx.textAlign = 'center';
        const label = point.date.slice(5); // MM-DD
        ctx.fillText(label, x + barWidth * 0.35, height - padding + 14);
      }
    });
  }
}
