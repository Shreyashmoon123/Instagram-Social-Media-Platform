import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface ExploreMedia {
  id: string;
  mediaUrl: string;
  mediaType: string | number;
  position: number;
}

export interface ExplorePost {
  id: string;
  userId: string;
  userName: string;
  profileImageUrl: string | null;
  caption: string;
  createdAt: string;
  likeCount: number;
  commentCount: number;
  isLikedByCurrentUser: boolean;
  media: ExploreMedia[];
}

export interface SuggestedUser {
  userId: string;
  userName: string;
  fullName: string | null;
  bio: string | null;
  profileImageUrl: string | null;
  isFollowing: boolean;
}

export interface DiscoveryPage<T> {
  pageNumber: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
  items: T[];
}

@Injectable({
  providedIn: 'root'
})
export class ExploreService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/Explore`;

  getPosts(pageNumber = 1, pageSize = 10): Observable<DiscoveryPage<ExplorePost>> {
    const params = new HttpParams()
      .set('pageNumber', pageNumber)
      .set('pageSize', pageSize);

    return this.http.get<DiscoveryPage<ExplorePost>>(`${this.apiUrl}/posts`, { params });
  }

  getSuggestedUsers(pageNumber = 1, pageSize = 10): Observable<DiscoveryPage<SuggestedUser>> {
    const params = new HttpParams()
      .set('pageNumber', pageNumber)
      .set('pageSize', pageSize);

    return this.http.get<DiscoveryPage<SuggestedUser>>(`${this.apiUrl}/suggested-users`, { params });
  }

  getPopularPosts(pageNumber = 1, pageSize = 10): Observable<DiscoveryPage<ExplorePost>> {
    const params = new HttpParams()
      .set('pageNumber', pageNumber)
      .set('pageSize', pageSize);

    return this.http.get<DiscoveryPage<ExplorePost>>(`${this.apiUrl}/popular-posts`, { params });
  }
}