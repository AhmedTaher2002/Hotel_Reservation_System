import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Api, Feedback, Paged } from '../../core/api';

@Component({
  selector: 'app-feedback',
  imports: [FormsModule],
  template: `
    <h1>Guest reviews</h1>

    <section class="card">
      @if (loading()) {
        <p class="muted">Loading reviews...</p>
      } @else if (reviews().length === 0) {
        <p class="muted">No reviews yet.</p>
      } @else {
        <div class="review-list">
          @for (review of reviews(); track review.id) {
            <article class="review">
              <header>
                <strong>{{ review.guestName }}</strong>
                <span class="stars" [attr.aria-label]="review.rating + ' out of 5'">{{ '★'.repeat(review.rating) }}{{ '☆'.repeat(5 - review.rating) }}</span>
                <span class="muted">Room {{ review.roomNumber }}</span>
              </header>
              <p>{{ review.comment }}</p>
              @if (review.staffResponse) {
                <div class="reply"><strong>Front desk:</strong> {{ review.staffResponse }}</div>
              }
              <form class="reply-form" (ngSubmit)="respond(review)">
                <input class="ds-input" name="reply{{ review.id }}" [(ngModel)]="drafts[review.id]" placeholder="Write a reply...">
                <button class="ds-btn ds-primary" [disabled]="!drafts[review.id]">Send reply</button>
              </form>
            </article>
          }
        </div>
      }
    </section>
  `,
})
export class FeedbackPage {
  private api = inject(Api);

  readonly reviews = signal<Feedback[]>([]);
  readonly loading = signal(true);
  drafts: Record<string, string> = {};

  constructor() { this.load(); }

  load() {
    this.loading.set(true);
    this.api.get<Paged<Feedback>>('/feedbacks', { pageSize: 50 }).subscribe({
      next: (page) => { this.reviews.set(page.items); this.loading.set(false); },
      error: () => this.loading.set(false),
    });
  }

  respond(review: Feedback) {
    const text = (this.drafts[review.id] || '').trim();
    if (!text) return;
    this.api.post<void>(`/feedbacks/${review.id}/response`, { staffResponse: text }).subscribe({
      next: () => { this.drafts[review.id] = ''; this.load(); },
    });
  }
}
