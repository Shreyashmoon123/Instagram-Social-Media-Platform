
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface ProfileResponse {
  userId: string;
  userName: string;
  email: string;
  fullName: string;
  bio: string | null;
  profileImageUrl: string | null;
  website: string | null;
  createdAt: string;
}


export interface UpdateProfileRequest {
  fullName: string;
  bio: string | null;
  website: string | null;
}


export interface UpdateProfilePhotoRequest {
  profileImageUrl: string;
}

@Injectable({
  providedIn: 'root'
})
export class ProfileService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/Profile`;

  getMyProfile(): Observable<ProfileResponse> {
    return this.http.get<ProfileResponse>(`${this.apiUrl}/me`);
  }

  updateProfile(request: UpdateProfileRequest): Observable<ProfileResponse> {
    return this.http.put<ProfileResponse>(`${this.apiUrl}/me`, request);
  }

  updateProfilePhoto(
    request: UpdateProfilePhotoRequest
  ): Observable<ProfileResponse> {
    return this.http.put<ProfileResponse>(
      `${this.apiUrl}/me/photo`,
      request
    );
  }
}
