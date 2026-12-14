import { Component, Input, OnInit } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FeedPost } from '../../../../core/models/feed.model';
import { SavedPostService } from '../../../../core/services/saved-post-service';

@Component({
  selector: 'app-post-card',
  standalone: true,
  imports: [CommonModule, DatePipe],
  templateUrl: './post-card.html',
  styleUrl: './post-card.scss',
})
export class PostCard implements OnInit {
  @Input({ required: true }) post!: FeedPost;

  isSaved = false;
  isSaving = false;
  saveError = '';

  constructor(private savedPostService: SavedPostService) {}

  ngOnInit(): void {
    this.checkSavedStatus();
  }

  get primaryMediaUrl(): string | null {
    const media = [...(this.post.media ?? [])].sort((a, b) => a.position - b.position);

    return media.length > 0 ? media[0].mediaUrl : null;
  }

  checkSavedStatus(): void {
    this.savedPostService.checkSavedPost(this.post.id).subscribe({
      next: (response: boolean) => {
        this.isSaved = response;
      },
      error: () => {
        this.isSaved = false;
      },
    });
  }

  toggleSave(): void {
    if (this.isSaving) {
      return;
    }

    this.isSaving = true;
    this.saveError = '';

    const request = this.isSaved
      ? this.savedPostService.unsavePost(this.post.id)
      : this.savedPostService.savePost(this.post.id);

    request.subscribe({
      next: () => {
        this.isSaved = !this.isSaved;
        this.isSaving = false;
      },
      error: (error) => {
        this.isSaving = false;
        this.saveError = error?.error?.message || 'Unable to update saved post.';
      },
    });
  }
}
