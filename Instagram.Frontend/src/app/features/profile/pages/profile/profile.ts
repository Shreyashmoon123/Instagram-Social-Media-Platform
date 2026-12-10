
import { Component, OnInit, ChangeDetectorRef, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ProfileService } from '../../../../core/services/profile.service';
import { Profile } from '../../../../core/models/profile.model';
import { MyPostsService, MyPost, MyPostMedia } from '../../../../core/services/my-posts.service';
import { RouterLink } from '@angular/router';
@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './profile.html',
  styleUrl: './profile.scss'
})
export class ProfilePage implements OnInit {
  private profileService = inject(ProfileService);
  private myPostsService = inject(MyPostsService);
  private cdr = inject(ChangeDetectorRef);

  profile: Profile | null = null;
  posts: MyPost[] = [];

  loading = false;
  postsLoading = false;
  saving = false;
  updatingPhoto = false;

  editMode = false;
  photoEditMode = false;

  errorMessage = '';
  successMessage = '';
  postsErrorMessage = '';

  fullName = '';
  bio = '';
  website = '';
  profileImageUrl = '';

  ngOnInit(): void {
    this.loadProfile();
    this.loadMyPosts();
  }

  loadProfile(): void {
    this.loading = true;
    this.errorMessage = '';

    this.profileService.getMyProfile().subscribe({
      next: (profile) => {
        this.profile = profile;
        this.setFormValues(profile);
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.loading = false;
        this.errorMessage = error.error?.message || 'Unable to load profile.';
        this.cdr.markForCheck();
      }
    });
  }

  loadMyPosts(): void {
    this.postsLoading = true;
    this.postsErrorMessage = '';

    this.myPostsService.getMyPosts().subscribe({
      next: (posts) => {
        this.posts = [...(posts || [])].sort(
          (a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime()
        );
        this.postsLoading = false;
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.postsLoading = false;
        this.postsErrorMessage =
          error.error?.message || 'Unable to load your posts.';
        this.cdr.markForCheck();
      }
    });
  }

  getCoverMedia(post: MyPost): MyPostMedia | null {
    if (!post.media?.length) {
      return null;
    }

    return [...post.media].sort((a, b) => a.position - b.position)[0];
  }

  isVideo(media: MyPostMedia | null): boolean {
    return media?.mediaType?.toLowerCase().includes('video') || false;
  }

  private setFormValues(profile: Profile): void {
    this.fullName = profile.fullName || '';
    this.bio = profile.bio || '';
    this.website = profile.website || '';
    this.profileImageUrl = profile.profileImageUrl || '';
  }

  startEditing(): void {
    if (!this.profile) return;

    this.setFormValues(this.profile);
    this.editMode = true;
    this.photoEditMode = false;
    this.errorMessage = '';
    this.successMessage = '';
  }

  cancelEditing(): void {
    if (this.profile) this.setFormValues(this.profile);

    this.editMode = false;
    this.errorMessage = '';
  }

  startPhotoEditing(): void {
    if (!this.profile) return;

    this.profileImageUrl = this.profile.profileImageUrl || '';
    this.photoEditMode = true;
    this.editMode = false;
    this.errorMessage = '';
    this.successMessage = '';
  }

  cancelPhotoEditing(): void {
    this.profileImageUrl = this.profile?.profileImageUrl || '';
    this.photoEditMode = false;
    this.errorMessage = '';
  }

  saveProfile(): void {
    if (!this.fullName.trim()) {
      this.errorMessage = 'Full name is required.';
      return;
    }

    this.saving = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.profileService.updateProfile({
      fullName: this.fullName.trim(),
      bio: this.bio.trim() || null,
      website: this.website.trim() || null
    }).subscribe({
      next: (profile) => {
        this.profile = profile;
        this.setFormValues(profile);
        this.editMode = false;
        this.saving = false;
        this.successMessage = 'Profile updated successfully.';
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.saving = false;
        this.errorMessage = error.error?.message || 'Unable to update profile.';
        this.cdr.markForCheck();
      }
    });
  }

  updatePhoto(): void {
    const url = this.profileImageUrl.trim();

    if (!url) {
      this.errorMessage = 'Please enter a profile image URL.';
      return;
    }

    try {
      const parsedUrl = new URL(url);

      if (parsedUrl.protocol !== 'http:' && parsedUrl.protocol !== 'https:') {
        this.errorMessage = 'Please enter a valid HTTP or HTTPS URL.';
        return;
      }
    } catch {
      this.errorMessage = 'Please enter a valid image URL.';
      return;
    }

    this.updatingPhoto = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.profileService.updateProfilePhoto({
      profileImageUrl: url
    }).subscribe({
      next: (profile) => {
        this.profile = profile;
        this.profileImageUrl = profile.profileImageUrl || '';
        this.photoEditMode = false;
        this.updatingPhoto = false;
        this.successMessage = 'Profile photo updated successfully.';
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.updatingPhoto = false;
        this.errorMessage = error.error?.message || 'Unable to update profile photo.';
        this.cdr.markForCheck();
      }
    });
  }

  getInitial(): string {
    return this.profile?.userName?.charAt(0).toUpperCase() || '?';
  }
}
