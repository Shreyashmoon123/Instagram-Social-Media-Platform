import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Profile, UpdateProfileRequest, UpdateProfilePhotoRequest } from '../models/profile.model';

@Injectable({
  providedIn: 'root',
})
export class ProfileService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/Profile`;

  getMyProfile(): Observable<Profile> {
    return this.http.get<Profile>(`${this.apiUrl}/me`);
  }

  updateProfile(request: UpdateProfileRequest): Observable<Profile> {
    return this.http.put<Profile>(`${this.apiUrl}/me`, request);
  }

  updateProfilePhoto(request: UpdateProfilePhotoRequest): Observable<Profile> {
    return this.http.put<Profile>(`${this.apiUrl}/me/photo`, request);
  }
}
