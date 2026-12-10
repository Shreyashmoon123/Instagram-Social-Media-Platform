
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface MyPostMedia {
  id: string;
  mediaUrl: string;
  mediaType: string;
  position: number;
}

export interface MyPost {
  id: string;
  userId: string;
  userName: string;
  caption: string;
  createdAt: string;
  media: MyPostMedia[];
}

@Injectable({
  providedIn: 'root'
})
export class MyPostsService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/Posts`;

  getMyPosts(): Observable<MyPost[]> {
    return this.http.get<MyPost[]>(`${this.apiUrl}/my-posts`);
  }
}
