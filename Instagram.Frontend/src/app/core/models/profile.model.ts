
export interface Profile {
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
