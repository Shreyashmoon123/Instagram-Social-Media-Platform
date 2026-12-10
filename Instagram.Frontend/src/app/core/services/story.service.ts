
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Story } from '../models/story.model';

export interface CreateStoryRequest {
  mediaUrl: string;
  mediaType: 'image' | 'video';
}

@Injectable({
  providedIn: 'root'
})
export class StoryService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/Stories`;

  getStoriesFeed(): Observable<Story[]> {
    return this.http.get<Story[]>(`${this.apiUrl}/feed`);
  }

  getUserStories(userId: string): Observable<Story[]> {
    return this.http.get<Story[]>(`${this.apiUrl}/user/${userId}`);
  }

  markStoryAsViewed(storyId: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${storyId}/view`, {});
  }

  createStory(request: CreateStoryRequest): Observable<Story> {
    return this.http.post<Story>(this.apiUrl, request);
  }
}
