import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { SavedPost, SavedPostService } from '../../../../core/services/saved-post-service';

@Component({
  selector: 'app-saved-posts',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './saved-posts.html',
  styleUrl: './saved-posts.scss',
})
export class SavedPostsPage implements OnInit {
  private savedPostService = inject(SavedPostService);

  savedPosts: SavedPost[] = [];
  isLoading = false;
  errorMessage = '';
  removingPostId = '';

  ngOnInit(): void {
    this.loadSavedPosts();
  }

  loadSavedPosts(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.savedPostService.getSavedPosts().subscribe({
      next: (response: SavedPost[]) => {
        this.savedPosts = Array.isArray(response) ? response : [];
        this.isLoading = false;
      },
      error: (error: HttpErrorResponse) => {
        console.error('Saved posts API error:', error);
        this.errorMessage = 'Unable to load saved posts.';
        this.isLoading = false;
      },
    });
  }

  unsavePost(post: SavedPost): void {
    if (this.removingPostId) {
      return;
    }

    this.removingPostId = post.postId;

    this.savedPostService.unsavePost(post.postId).subscribe({
      next: () => {
        this.savedPosts = this.savedPosts.filter((item) => item.postId !== post.postId);
        this.removingPostId = '';
      },
      error: (error: HttpErrorResponse) => {
        console.error('Unsave post error:', error);
        this.errorMessage = 'Unable to remove saved post.';
        this.removingPostId = '';
      },
    });
  }

  getPostImage(post: SavedPost): string {
    const media = [...(post.media || [])].sort((a, b) => a.position - b.position);

    return media[0]?.mediaUrl || 'https://placehold.co/600x600?text=No+Image';
  }

  getMediaCount(post: SavedPost): number {
    return post.media?.length || 0;
  }
}
