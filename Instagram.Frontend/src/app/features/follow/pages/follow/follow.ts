
import { Component, OnInit, ChangeDetectorRef, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FollowService,
  FollowUser,
  FollowRequest
} from '../../../../core/services/follow.service';

@Component({
  selector: 'app-follow',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './follow.html',
  styleUrl: './follow.scss'
})
export class FollowPage implements OnInit {
  private followService = inject(FollowService);
  private cdr = inject(ChangeDetectorRef);

  activeTab: 'followers' | 'following' | 'requests' = 'followers';

  followers: FollowUser[] = [];
  following: FollowUser[] = [];
  requests: FollowRequest[] = [];

  loadingFollowers = false;
  loadingFollowing = false;
  loadingRequests = false;

  actionUserId = '';
  actionRequestId = '';

  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadFollowers();
    this.loadFollowing();
    this.loadRequests();
  }

  setTab(tab: 'followers' | 'following' | 'requests'): void {
    this.activeTab = tab;
    this.errorMessage = '';
    this.successMessage = '';
  }

  loadFollowers(): void {
    this.loadingFollowers = true;

    this.followService.getFollowers().subscribe({
      next: (users) => {
        this.followers = users || [];
        this.loadingFollowers = false;
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.loadingFollowers = false;
        this.errorMessage =
          error.error?.message || 'Unable to load followers.';
        this.cdr.markForCheck();
      }
    });
  }

  loadFollowing(): void {
    this.loadingFollowing = true;

    this.followService.getFollowing().subscribe({
      next: (users) => {
        this.following = users || [];
        this.loadingFollowing = false;
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.loadingFollowing = false;
        this.errorMessage =
          error.error?.message || 'Unable to load following.';
        this.cdr.markForCheck();
      }
    });
  }

  loadRequests(): void {
    this.loadingRequests = true;

    this.followService.getRequests().subscribe({
      next: (requests) => {
        this.requests = (requests || []).filter(
          request => request.status.toLowerCase() === 'pending'
        );
        this.loadingRequests = false;
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.loadingRequests = false;
        this.errorMessage =
          error.error?.message || 'Unable to load follow requests.';
        this.cdr.markForCheck();
      }
    });
  }

  toggleFollow(user: FollowUser): void {
    if (this.actionUserId) return;

    this.actionUserId = user.userId;
    this.errorMessage = '';
    this.successMessage = '';

    if (user.isFollowing) {
      this.followService.unfollowUser(user.userId).subscribe({
        next: () => {
          user.isFollowing = false;
          this.following = this.following.filter(
            item => item.userId !== user.userId
          );
          this.successMessage = `You unfollowed ${user.userName}.`;
          this.actionUserId = '';
          this.cdr.markForCheck();
        },
        error: (error) => {
          this.actionUserId = '';
          this.errorMessage =
            error.error?.message || 'Unable to unfollow user.';
          this.cdr.markForCheck();
        }
      });
    } else {
      this.followService.followUser(user.userId).subscribe({
        next: (response) => {
          const message = response.message || 'Follow request sent.';

          if (message.toLowerCase().includes('successfully followed')) {
            user.isFollowing = true;

            if (!this.following.some(
              item => item.userId === user.userId
            )) {
              this.following = [...this.following, {
                ...user,
                isFollowing: true
              }];
            }
          }

          this.successMessage = message;
          this.actionUserId = '';
          this.cdr.markForCheck();
        },
        error: (error) => {
          this.actionUserId = '';
          this.errorMessage =
            error.error?.message || 'Unable to follow user.';
          this.cdr.markForCheck();
        }
      });
    }
  }

  acceptRequest(request: FollowRequest): void {
    if (this.actionRequestId) return;

    this.actionRequestId = request.id;
    this.errorMessage = '';
    this.successMessage = '';

    this.followService.acceptRequest(request.id).subscribe({
      next: (response) => {
        this.requests = this.requests.filter(
          item => item.id !== request.id
        );
        this.successMessage =
          response.message || 'Follow request accepted.';
        this.actionRequestId = '';
        this.loadFollowers();
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.actionRequestId = '';
        this.errorMessage =
          error.error?.message || 'Unable to accept request.';
        this.cdr.markForCheck();
      }
    });
  }

  rejectRequest(request: FollowRequest): void {
    if (this.actionRequestId) return;

    this.actionRequestId = request.id;
    this.errorMessage = '';
    this.successMessage = '';

    this.followService.rejectRequest(request.id).subscribe({
      next: (response) => {
        this.requests = this.requests.filter(
          item => item.id !== request.id
        );
        this.successMessage =
          response.message || 'Follow request rejected.';
        this.actionRequestId = '';
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.actionRequestId = '';
        this.errorMessage =
          error.error?.message || 'Unable to reject request.';
        this.cdr.markForCheck();
      }
    });
  }

  getInitial(userName: string): string {
    return userName?.charAt(0).toUpperCase() || '?';
  }

  getRequestDate(date: string): string {
    return new Date(date).toLocaleDateString();
  }
}
