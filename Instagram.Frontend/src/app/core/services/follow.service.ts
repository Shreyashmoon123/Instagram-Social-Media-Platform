
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface FollowUser {
  userId: string;
  userName: string;
  fullName: string;
  profileImageUrl: string | null;
  isFollowing: boolean;
}

export interface FollowRequest {
  id: string;
  requesterUserId: string;
  requesterUserName: string;
  createdAt: string;
  status: string;
}

export interface FollowActionResponse {
  message: string;
}

@Injectable({
  providedIn: 'root'
})
export class FollowService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/Follow`;

  followUser(userId: string): Observable<FollowActionResponse> {
    return this.http.post<FollowActionResponse>(
      `${this.apiUrl}/${userId}`,
      null
    );
  }

  unfollowUser(userId: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${userId}`);
  }

  getFollowers(): Observable<FollowUser[]> {
    return this.http.get<FollowUser[]>(`${this.apiUrl}/followers`);
  }

  getFollowing(): Observable<FollowUser[]> {
    return this.http.get<FollowUser[]>(`${this.apiUrl}/following`);
  }

  getRequests(): Observable<FollowRequest[]> {
    return this.http.get<FollowRequest[]>(`${this.apiUrl}/requests`);
  }

  acceptRequest(requestId: string): Observable<FollowActionResponse> {
    return this.http.put<FollowActionResponse>(
      `${this.apiUrl}/requests/${requestId}/accept`,
      null
    );
  }

  rejectRequest(requestId: string): Observable<FollowActionResponse> {
    return this.http.put<FollowActionResponse>(
      `${this.apiUrl}/requests/${requestId}/reject`,
      null
    );
  }
}
