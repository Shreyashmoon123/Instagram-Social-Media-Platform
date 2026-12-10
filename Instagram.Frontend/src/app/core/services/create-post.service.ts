
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface CreatePostMedia {
  mediaUrl: string;
  mediaType: 'Image' | 'Video';
}

export interface CreatePostRequest {
  caption: string | null;
  media: CreatePostMedia[];
}

@Injectable({
  providedIn: 'root'
})
export class CreatePostService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/Posts`;

  createPost(request: CreatePostRequest): Observable<unknown> {
    return this.http.post(this.apiUrl, request);
  }
}
