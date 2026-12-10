import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { FeedResponse } from '../models/feed.model';

@Injectable({
  providedIn: 'root'
})
export class FeedService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/HomeFeed`;

  getFeed(pageNumber: number = 1, pageSize: number = 10): Observable<FeedResponse> {
    const params = new HttpParams()
      .set('pageNumber', pageNumber)
      .set('pageSize', pageSize);

    return this.http.get<FeedResponse>(this.apiUrl, { params });
  }
}