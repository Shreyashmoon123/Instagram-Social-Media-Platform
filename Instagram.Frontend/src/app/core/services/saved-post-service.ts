import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface SavedPostMedia {
  id: string;
  mediaUrl: string;
  mediaType: string;
  position: number;
}

export interface SavedPost {
  postId: string;
  userId: string;
  userName: string;
  caption: string;
  createdAt: string;
  savedAt: string;
  media: SavedPostMedia[];
}

@Injectable({
  providedIn: 'root',
})
export class SavedPostService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/SavedPosts`;

  getSavedPosts(): Observable<SavedPost[]> {
    return this.http.get<SavedPost[]>(this.apiUrl);
  }

  savePost(postId: string): Observable<unknown> {
    return this.http.post(`${this.apiUrl}/${postId}`, {});
  }

  unsavePost(postId: string): Observable<unknown> {
    return this.http.delete(`${this.apiUrl}/${postId}`);
  }

  checkSavedPost(postId: string): Observable<boolean> {
    return this.http.get<boolean>(`${this.apiUrl}/check/${postId}`);
  }
}
