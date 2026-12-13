import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DecimalPipe } from '@angular/common';
import { Api, Paged, Room } from '../../core/api';
import { AuthService } from '../../core/auth.service';

@Component({
  selector: 'app-rooms',
  imports: [FormsModule, DecimalPipe],
  template: `
    <h1>Rooms</h1>

    @if (auth.isStaff()) {
      <form class="card inline-form" (ngSubmit)="save()">
        <h2>{{ editing() ? 'Edit room ' + form.roomNumber : 'Add a room' }}</h2>
        <div class="ds-field"><label class="ds-label">Room number</label><input class="ds-input" type="number" name="roomNumber" [(ngModel)]="form.roomNumber" required></div>
        <div class="ds-field"><label class="ds-label">Price per night</label><input class="ds-input" type="number" name="price" [(ngModel)]="form.pricePerNight" required></div>
        <div class="ds-field"><label class="ds-label">Description</label><input class="ds-input" name="description" [(ngModel)]="form.description"></div>
        <div class="ds-btns">
          <button class="ds-btn ds-primary" [disabled]="busy()">{{ editing() ? 'Save changes' : 'Add room' }}</button>
          @if (editing()) { <button class="ds-btn" type="button" (click)="reset()">Cancel</button> }
        </div>
        @if (error()) { <p class="err" role="alert">{{ error() }}</p> }
      </form>
    }

    <section class="card">
      @if (loading()) {
        <p class="muted">Loading rooms...</p>
      } @else if (rooms().length === 0) {
        <p class="muted">No rooms yet.</p>
      } @else {
        <table>
          <thead><tr><th>Room</th><th>Type</th><th>Price / night</th><th>Facilities</th><th>Description</th>@if (auth.isStaff()) {<th></th>}</tr></thead>
          <tbody>
            @for (room of rooms(); track room.id) {
              <tr>
                <td><strong>{{ room.roomNumber }}</strong></td>
                <td>{{ room.roomTypeName }}</td>
                <td>{{ room.pricePerNight | number:'1.0-0' }}</td>
                <td class="muted">{{ room.facilities.length ? room.facilities.join(' · ') : '—' }}</td>
                <td class="muted">{{ room.description || '—' }}</td>
                @if (auth.isStaff()) {
                  <td class="row-actions">
                    <button class="ds-btn" type="button" (click)="edit(room)">Edit</button>
                    @if (auth.isAdmin()) { <button class="ds-btn danger-btn" type="button" (click)="remove(room)">Delete</button> }
                  </td>
                }
              </tr>
            }
          </tbody>
        </table>
      }
    </section>
  `,
})
export class RoomsPage {
  private api = inject(Api);
  readonly auth = inject(AuthService);

  readonly rooms = signal<Room[]>([]);
  readonly loading = signal(true);
  readonly busy = signal(false);
  readonly error = signal('');
  readonly editing = signal<Room | null>(null);

  form = { roomNumber: 0, pricePerNight: 0, description: '', roomTypeId: '' };

  constructor() { this.load(); }

  load() {
    this.loading.set(true);
    this.api.get<Paged<Room>>('/rooms', { pageSize: 100 }).subscribe({
      next: (page) => { this.rooms.set(page.items); this.loading.set(false); },
      error: () => { this.loading.set(false); this.error.set('Rooms could not be loaded.'); },
    });
  }

  edit(room: Room) {
    this.editing.set(room);
    this.form = { roomNumber: room.roomNumber, pricePerNight: room.pricePerNight, description: room.description ?? '', roomTypeId: room.roomTypeId };
  }

  reset() {
    this.editing.set(null);
    this.form = { roomNumber: 0, pricePerNight: 0, description: '', roomTypeId: '' };
    this.error.set('');
  }

  save() {
    if (!this.form.roomNumber || !this.form.pricePerNight) return;
    this.busy.set(true);
    this.error.set('');
    const current = this.editing();
    const body = {
      roomNumber: this.form.roomNumber,
      pricePerNight: this.form.pricePerNight,
      description: this.form.description || null,
      roomTypeId: this.form.roomTypeId || current?.roomTypeId || null,
    };
    const request = current ? this.api.put<void>(`/rooms/${current.id}`, body) : this.api.post<void>('/rooms', body);
    request.subscribe({
      next: () => { this.busy.set(false); this.reset(); this.load(); },
      error: (err) => { this.busy.set(false); this.error.set(this.message(err)); },
    });
  }

  remove(room: Room) {
    this.api.del<void>(`/rooms/${room.id}`).subscribe({
      next: () => this.load(),
      error: (err) => this.error.set(this.message(err)),
    });
  }

  private message(err: { status?: number; error?: { detail?: string } }) {
    if (err?.status === 409) return 'That room number is already taken.';
    return err?.error?.detail || 'The request failed.';
  }
}
