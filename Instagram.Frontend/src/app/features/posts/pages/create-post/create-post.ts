
import { Component, ChangeDetectorRef, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import {
  CreatePostService,
  CreatePostMedia
} from '../../../../core/services/create-post.service';

@Component({
  selector: 'app-create-post',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './create-post.html',
  styleUrl: './create-post.scss'
})
export class CreatePostPage {
  private postService = inject(CreatePostService);
  private router = inject(Router);
  private cdr = inject(ChangeDetectorRef);

  caption = '';

  mediaItems: CreatePostMedia[] = [
    {
      mediaUrl: '',
      mediaType: 'Image'
    }
  ];

  submitting = false;
  errorMessage = '';
  successMessage = '';

  addMedia(): void {
    this.mediaItems.push({
      mediaUrl: '',
      mediaType: 'Image'
    });
  }

  removeMedia(index: number): void {
    if (this.mediaItems.length === 1) {
      this.mediaItems[0] = {
        mediaUrl: '',
        mediaType: 'Image'
      };
      return;
    }

    this.mediaItems.splice(index, 1);
  }

  isVideo(media: CreatePostMedia): boolean {
    return media.mediaType === 'Video';
  }

  isValidUrl(url: string): boolean {
    try {
      const parsedUrl = new URL(url);
      return parsedUrl.protocol === 'http:' ||
        parsedUrl.protocol === 'https:';
    } catch {
      return false;
    }
  }

  publishPost(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (this.submitting) return;

    const media = this.mediaItems
      .map(item => ({
        mediaUrl: item.mediaUrl.trim(),
        mediaType: item.mediaType
      }))
      .filter(item => item.mediaUrl);

    if (media.length === 0) {
      this.errorMessage = 'Please add at least one media URL.';
      return;
    }

    const invalidMedia = media.find(
      item => !this.isValidUrl(item.mediaUrl)
    );

    if (invalidMedia) {
      this.errorMessage = 'Please enter valid HTTP or HTTPS media URLs.';
      return;
    }

    if (media.some(item => item.mediaUrl.length > 1000)) {
      this.errorMessage = 'Media URL cannot exceed 1000 characters.';
      return;
    }

    this.submitting = true;

    this.postService.createPost({
      caption: this.caption.trim() || null,
      media
    }).subscribe({
      next: () => {
        this.submitting = false;
        this.successMessage = 'Post published successfully!';
        this.cdr.markForCheck();

        setTimeout(() => {
          this.router.navigate(['/home']);
        }, 1000);
      },
      error: (error) => {
        this.submitting = false;
        this.errorMessage =
          error.error?.message || 'Unable to publish post.';
        this.cdr.markForCheck();
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/home']);
  }
}
