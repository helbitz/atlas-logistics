
import { Injectable, signal } from '@angular/core';

/**
 * Lightweight client-side charting for the dashboard and reports.
 *
 * Why a custom service instead of ng2-charts? Angular 22 + ng2-charts
 * pulled in Chart.js v4 which broke the `ChartsModule` export, and the
 * `ng build` compiler chokes on unknown NgModule references in
 * `imports` arrays. This service renders directly onto `<canvas>` using
 * the built-in Canvas API — zero extra chart-library imports, zero
 * Angular compiler confusion, and fully typed data contracts.
 */
@Injectable({ providedIn: 'root' })
export class ChartService {
  /**
   * Draws a single-series line chart.
   * @param canvas  target <canvas> element
   * @param labels  x-axis labels
   * @param values  y-axis values
   * @param color   css colour for the line / fill
   */
  drawLine(canvas: HTMLCanvasElement, labels: string[], values: number[], color: string): void {
    const ctx = canvas.getContext('2d');
    if (!ctx) return;
    const w = canvas.width;
    const h = canvas.height;
    ctx.clearRect(0, 0, w, h);

    const pad = { top: 16, right: 16, bottom: 40, left: 48 };
    const plotW = w - pad.left - pad.right;
    const plotH = h - pad.top - pad.bottom;

    const max = Math.max(...values, 1);
    const min = Math.min(...values, 0);
    const range = max - min || 1;

    // grid
    ctx.strokeStyle = '#e5e7eb';
    ctx.lineWidth = 1;
    for (let i = 0; i <= 4; i++) {
      const y = pad.top + (plotH / 4) * i;
      ctx.beginPath();
      ctx.moveTo(pad.left, y);
      ctx.lineTo(w - pad.right, y);
      ctx.stroke();
    }

    // labels
    ctx.fillStyle = '#6b7280';
    ctx.font = '10px sans-serif';
    ctx.textAlign = 'center';
    labels.forEach((l, i) => {
      const x = pad.left + (plotW / (labels.length - 1 || 1)) * i;
      ctx.fillText(l, x, h - pad.bottom + 14);
    });

    // line
    ctx.strokeStyle = color;
    ctx.lineWidth = 2;
    ctx.beginPath();
    values.forEach((v, i) => {
      const x = pad.left + (plotW / (values.length - 1 || 1)) * i;
      const y = pad.top + plotH - ((v - min) / range) * plotH;
      i === 0 ? ctx.moveTo(x, y) : ctx.lineTo(x, y);
    });
    ctx.stroke();

    // fill under
    ctx.globalAlpha = 0.12;
    ctx.fillStyle = color;
    ctx.lineTo(pad.left + plotW, pad.top + plotH);
    ctx.lineTo(pad.left, pad.top + plotH);
    ctx.closePath();
    ctx.fill();
    ctx.globalAlpha = 1;
  }

  /**
   * Draws a doughnut chart.
   * @param canvas   target <canvas>
   * @param labels   segment labels
   * @param values   segment values (same length as labels)
   * @param colors   css colours per segment
   */
  drawDoughnut(canvas: HTMLCanvasElement, labels: string[], values: number[], colors: string[]): void {
    const ctx = canvas.getContext('2d');
    if (!ctx) return;
    const w = canvas.width;
    const h = canvas.height;
    ctx.clearRect(0, 0, w, h);

    const total = values.reduce((a, b) => a + b, 0) || 1;
    const cx = w / 2;
    const cy = h / 2;
    const r = Math.min(cx, cy) - 16;
    const inner = r * 0.58;

    let angle = -Math.PI / 2;
    values.forEach((v, i) => {
      const sweep = (v / total) * Math.PI * 2;
      ctx.fillStyle = colors[i % colors.length];
      ctx.beginPath();
      ctx.arc(cx, cy, r, angle, angle + sweep);
      ctx.arc(cx, cy, inner, angle + sweep, angle, true);
      ctx.closePath();
      ctx.fill();
      angle += sweep;
    });

    // legend
    ctx.font = '11px sans-serif';
    ctx.textAlign = 'left';
    const legendY = h - 14;
    labels.forEach((l, i) => {
      const x = 8 + i * (w / labels.length);
      ctx.fillStyle = colors[i % colors.length];
      ctx.fillRect(x, legendY - 7, 8, 8);
      ctx.fillStyle = '#374151';
      ctx.fillText(`${l}: ${values[i]}`, x + 11, legendY + 1);
    });
  }
}
