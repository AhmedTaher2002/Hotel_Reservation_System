import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

export const API_BASE = '/api/v1';

@Injectable({ providedIn: 'root' })
export class Api {
  private http = inject(HttpClient);

  get<T>(path: string, params?: Record<string, string | number | boolean | undefined>) {
    let p = new HttpParams();
    for (const [k, v] of Object.entries(params ?? {})) {
      if (v !== undefined && v !== null && v !== '') p = p.set(k, String(v));
    }
    return this.http.get<T>(`${API_BASE}${path}`, { params: p });
  }
  post<T>(path: string, body: unknown = {}) { return this.http.post<T>(`${API_BASE}${path}`, body); }
  put<T>(path: string, body: unknown) { return this.http.put<T>(`${API_BASE}${path}`, body); }
  del<T>(path: string) { return this.http.delete<T>(`${API_BASE}${path}`); }
}

export interface Session { username: string; email: string; role?: string | null; token: string }
export interface Me { id: string; name: string; email: string; roles: string[] }
export interface Paged<T> { items: T[]; pageNumber: number; pageSize: number; hasMore: boolean }

export interface Room {
  id: string; roomNumber: number; pricePerNight: number; description?: string | null;
  roomTypeId: string; roomTypeName?: string | null; facilities: string[]; imageUrl?: string | null;
}
export interface Facility { id: string; name: string; description?: string | null; iconURL?: string | null; roomIds: string[] }
export interface Offer {
  id: string; title: string; startDate: string; endDate: string;
  discountPercentage: number; isActive: boolean; roomIds: string[]; roomNumbers: number[];
}
export interface Reservation {
  id: string; checkInDate: string; checkOutDate: string; roomNumbers: number[];
  status: string; totalPrice: number; guestName?: string | null;
}
export interface Feedback {
  id: string; rating: number; comment: string; createdAt?: string | null;
  staffResponse?: string | null; staffResponseAt?: string | null;
  userId: string; guestName?: string | null; roomId: string; roomNumber: number; reservationId: string;
}
