
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface AppNotification {
  id: string;
  actorUserId: string | null;
  actorUserName: string;
  actorProfileImageUrl: string | null;
  type: string | number;
  postId: string | null;
  commentId: string | null;
  isRead: boolean;
  createdAt: string;
}

export interface UnreadCountResponse {
  unreadCount: number;
}

export interface NotificationActionResponse {
  message: string;
}

@Injectable({
  providedIn: 'root'
})
export class NotificationService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/Notifications`;

  getNotifications(): Observable<AppNotification[]> {
    return this.http.get<AppNotification[]>(this.apiUrl);
  }

  getUnreadNotifications(): Observable<AppNotification[]> {
    return this.http.get<AppNotification[]>(`${this.apiUrl}/unread`);
  }

  getUnreadCount(): Observable<UnreadCountResponse> {
    return this.http.get<UnreadCountResponse>(
      `${this.apiUrl}/unread-count`
    );
  }

  markAsRead(id: string): Observable<NotificationActionResponse> {
    return this.http.put<NotificationActionResponse>(
      `${this.apiUrl}/${id}/read`,
      null
    );
  }

  markAllAsRead(): Observable<NotificationActionResponse> {
    return this.http.put<NotificationActionResponse>(
      `${this.apiUrl}/read-all`,
      null
    );
  }

  deleteNotification(id: string): Observable<NotificationActionResponse> {
    return this.http.delete<NotificationActionResponse>(
      `${this.apiUrl}/${id}`
    );
  }
}
