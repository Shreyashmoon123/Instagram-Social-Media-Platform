
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { Observable, finalize, timeout, TimeoutError } from 'rxjs';
import {
  ExploreService,
  ExplorePost,
  SuggestedUser,
  DiscoveryPage
} from '../../../../core/services/explore.service';

type ExploreTab = 'posts' | 'users' | 'popular';

@Component({
  selector: 'app-explore',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './explore.html',
  styleUrl: './explore.scss'
})
export class ExplorePage implements OnInit {
  private exploreService = inject(ExploreService);
  private cdr = inject(ChangeDetectorRef);

  activeTab: ExploreTab = 'posts';

  posts: ExplorePost[] = [];
  suggestedUsers: SuggestedUser[] = [];

  pageNumber = 1;
  pageSize = 10;
  totalPages = 0;
  totalItems = 0;
  hasPreviousPage = false;
  hasNextPage = false;

  isLoading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadData();
  }

  setTab(tab: ExploreTab): void {
    if (this.activeTab === tab) {
      return;
    }

    this.activeTab = tab;
    this.pageNumber = 1;
    this.loadData();
  }

  loadData(): void {
    this.isLoading = true;
    this.posts = [];
    this.suggestedUsers = [];
    this.errorMessage = '';

    this.cdr.markForCheck();

    if (this.activeTab === 'posts') {
      this.loadRequest(
        this.exploreService.getPosts(this.pageNumber, this.pageSize),
        response => {
          this.posts = response.items;
          this.suggestedUsers = [];
        }
      );
      return;
    }

    if (this.activeTab === 'popular') {
      this.loadRequest(
        this.exploreService.getPopularPosts(this.pageNumber, this.pageSize),
        response => {
          this.posts = response.items;
          this.suggestedUsers = [];
        }
      );
      return;
    }

    this.loadRequest(
      this.exploreService.getSuggestedUsers(this.pageNumber, this.pageSize),
      response => {
        this.suggestedUsers = response.items;
        this.posts = [];
      }
    );
  }

  private loadRequest<T>(
    request: Observable<DiscoveryPage<T>>,
    onSuccess: (response: DiscoveryPage<T>) => void
  ): void {
    request.pipe(
      timeout({ first: 15000 }),
      finalize(() => {
        this.isLoading = false;
        this.cdr.markForCheck();
      })
    ).subscribe({
      next: response => {
        onSuccess(response);
        this.updatePagination(response);
        this.cdr.markForCheck();
      },
      error: (error: unknown) => {
        if (error instanceof TimeoutError) {
          this.errorMessage = 'Explore request timed out. Please try again.';
        } else if (error instanceof HttpErrorResponse && error.status === 401) {
          this.errorMessage = 'Session expired. Please login again.';
        } else if (error instanceof HttpErrorResponse && error.status === 0) {
          this.errorMessage = 'Unable to connect to the server. Please check whether the backend is running.';
        } else {
          this.errorMessage = 'Unable to load Explore data. Please try again.';
        }

        this.cdr.markForCheck();
      }
    });
  }

  private updatePagination<T>(response: DiscoveryPage<T>): void {
    this.totalPages = response.totalPages;
    this.totalItems = response.totalItems;
    this.hasPreviousPage = response.hasPreviousPage;
    this.hasNextPage = response.hasNextPage;
  }

  previousPage(): void {
    if (this.hasPreviousPage) {
      this.pageNumber--;
      this.loadData();
    }
  }

  nextPage(): void {
    if (this.hasNextPage) {
      this.pageNumber++;
      this.loadData();
    }
  }

  getMediaUrl(post: ExplorePost): string {
    const media = [...(post.media || [])].sort(
      (a, b) => a.position - b.position
    );

    return media[0]?.mediaUrl || '';
  }

  isVideo(post: ExplorePost): boolean {
    const media = [...(post.media || [])].sort(
      (a, b) => a.position - b.position
    );

    const type = media[0]?.mediaType;

    return typeof type === 'string' && type.toLowerCase() === 'video';
  }

  getInitial(userName: string): string {
    return userName?.charAt(0)?.toUpperCase() || 'U';
  }

  getUserName(user: SuggestedUser): string {
    return user.fullName || user.userName;
  }
}
