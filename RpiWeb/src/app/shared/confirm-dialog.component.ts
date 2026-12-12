import { Component, input, output } from '@angular/core';

@Component({
  selector: 'app-confirm-dialog',
  template: `
    <div class="backdrop" (click)="cancelled.emit()">
      <div class="dialog" role="alertdialog" aria-modal="true" (click)="$event.stopPropagation()">
        <h2>{{ title() }}</h2>
        <p>{{ message() }}</p>
        <div class="actions">
          <button type="button" class="btn btn-ghost" (click)="cancelled.emit()">{{ cancelText() }}</button>
          <button type="button" class="btn danger" (click)="confirmed.emit()">{{ confirmText() }}</button>
        </div>
      </div>
    </div>
  `,
  styles: `
    .backdrop {
      position: fixed;
      inset: 0;
      z-index: 20;
      display: grid;
      place-items: center;
      padding: 16px;
      background: rgba(0, 0, 0, 0.45);
    }
    .dialog {
      width: min(420px, 100%);
      padding: 24px;
      border-radius: 6px;
      background: var(--card-bg);
      box-shadow: 0 12px 40px var(--shadow);
    }
    h2 {
      font-size: 20px;
      font-weight: 500;
      margin-bottom: 8px;
    }
    p {
      color: var(--text-muted);
      line-height: 1.45;
    }
    .actions {
      display: flex;
      justify-content: flex-end;
      gap: 8px;
      margin-top: 24px;
    }
    .danger {
      height: 40px;
      padding: 0 22px;
      background: var(--danger);
      color: #fff;
    }
  `
})
export class ConfirmDialogComponent {
  readonly title = input.required<string>();
  readonly message = input.required<string>();
  readonly confirmText = input('Confirm');
  readonly cancelText = input('Cancel');

  readonly confirmed = output();
  readonly cancelled = output();
}
