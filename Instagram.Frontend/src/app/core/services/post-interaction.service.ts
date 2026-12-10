
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface PostDetailMedia {
  id: string;
  mediaUrl: string;
  mediaType: string;
  position: number;
}

export interface PostDetail {
  id: string;
  userId: string;
  userName: string;
  caption: string | null;
  createdAt: string;
  media: PostDetailMedia[];
}

export interface LikeResponse {
  postId: string;
  likeCount: number;
  isLikedByCurrentUser: boolean;
}

export interface PostComment {
  id: string;
  postId: string;
  userId: string;
  userName: string;
  content: string;
  createdAt: string;
}

@Injectable({
  providedIn: 'root'
})
export class PostInteractionService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/Posts`;

  getPost(postId: string): Observable<PostDetail> {
    return this.http.get<PostDetail>(`${this.apiUrl}/${postId}`);
  }

  getLikes(postId: string): Observable<LikeResponse> {
    return this.http.get<LikeResponse>(`${this.apiUrl}/${postId}/likes`);
  }

  likePost(postId: string): Observable<LikeResponse> {
    return this.http.post<LikeResponse>(
      `${this.apiUrl}/${postId}/like`,
      {}
    );
  }

  unlikePost(postId: string): Observable<LikeResponse> {
    return this.http.delete<LikeResponse>(
      `${this.apiUrl}/${postId}/like`
    );
  }

  getComments(postId: string): Observable<PostComment[]> {
    return this.http.get<PostComment[]>(
      `${this.apiUrl}/${postId}/comments`
    );
  }

  addComment(postId: string, content: string): Observable<PostComment> {
    return this.http.post<PostComment>(
      `${this.apiUrl}/${postId}/comments`,
      { content }
    );
  }
}
