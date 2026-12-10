
import { Component, OnInit, ChangeDetectorRef, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import {
  PostInteractionService,
  PostDetail,
  PostDetailMedia,
  LikeResponse,
  PostComment
} from '../../../../core/services/post-interaction.service';

@Component({
  selector: 'app-post-detail',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './post-detail.html',
  styleUrl: './post-detail.scss'
})
export class PostDetailPage implements OnInit {
  private route = inject(ActivatedRoute);
  private postService = inject(PostInteractionService);
  private cdr = inject(ChangeDetectorRef);

  post: PostDetail | null = null;
  comments: PostComment[] = [];

  likeCount = 0;
  isLiked = false;
  commentText = '';

  loading = false;
  commentsLoading = false;
  liking = false;
  submittingComment = false;

  errorMessage = '';
  commentError = '';
  successMessage = '';

  ngOnInit(): void {
    const postId = this.route.snapshot.paramMap.get('id');

    if (!postId) {
      this.errorMessage = 'Invalid post.';
      return;
    }

    this.loadPost(postId);
    this.loadLikes(postId);
    this.loadComments(postId);
  }

  loadPost(postId: string): void {
    this.loading = true;
    this.errorMessage = '';

    this.postService.getPost(postId).subscribe({
      next: (post) => {
        this.post = {
          ...post,
          media: [...(post.media || [])].sort(
            (a, b) => a.position - b.position
          )
        };
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.loading = false;
        this.errorMessage =
          error.error?.message || 'Unable to load post.';
        this.cdr.markForCheck();
      }
    });
  }

  loadLikes(postId: string): void {
    this.postService.getLikes(postId).subscribe({
      next: (response: LikeResponse) => {
        this.updateLikeState(response);
        this.cdr.markForCheck();
      },
      error: () => {
        this.cdr.markForCheck();
      }
    });
  }

  toggleLike(): void {
    if (!this.post || this.liking) return;

    this.liking = true;
    this.errorMessage = '';

    const request = this.isLiked
      ? this.postService.unlikePost(this.post.id)
      : this.postService.likePost(this.post.id);

    request.subscribe({
      next: (response) => {
        this.updateLikeState(response);
        this.liking = false;
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.liking = false;
        this.errorMessage =
          error.error?.message || 'Unable to update like.';
        this.cdr.markForCheck();
      }
    });
  }

  private updateLikeState(response: LikeResponse): void {
    this.likeCount = response.likeCount;
    this.isLiked = response.isLikedByCurrentUser;
  }

  loadComments(postId: string): void {
    this.commentsLoading = true;
    this.commentError = '';

    this.postService.getComments(postId).subscribe({
      next: (comments) => {
        this.comments = [...(comments || [])].sort(
          (a, b) =>
            new Date(a.createdAt).getTime() -
            new Date(b.createdAt).getTime()
        );
        this.commentsLoading = false;
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.commentsLoading = false;
        this.commentError =
          error.error?.message || 'Unable to load comments.';
        this.cdr.markForCheck();
      }
    });
  }

  addComment(): void {
    if (!this.post || this.submittingComment) return;

    const content = this.commentText.trim();

    if (!content) {
      this.commentError = 'Please enter a comment.';
      return;
    }

    this.submittingComment = true;
    this.commentError = '';
    this.successMessage = '';

    this.postService.addComment(this.post.id, content).subscribe({
      next: (comment) => {
        this.comments = [...this.comments, comment];
        this.commentText = '';
        this.submittingComment = false;
        this.successMessage = 'Comment added.';
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.submittingComment = false;
        this.commentError =
          error.error?.message || 'Unable to add comment.';
        this.cdr.markForCheck();
      }
    });
  }

  isVideo(media: PostDetailMedia): boolean {
    return media.mediaType?.toLowerCase().includes('video') || false;
  }

  getPostDate(date: string): string {
    return new Date(date).toLocaleString();
  }
}
