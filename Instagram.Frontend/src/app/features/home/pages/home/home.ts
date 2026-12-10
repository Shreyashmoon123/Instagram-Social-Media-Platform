
import {
  Component,
  OnInit,
  ChangeDetectorRef,
  inject
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { StoryList } from '../../../stories/components/story-list/story-list';
import { PostCard } from '../../../posts/components/post-card/post-card';
import { Suggestions } from '../../components/suggestions/suggestions';
import { FeedService } from '../../../../core/services/feed.service';
import { FeedPost } from '../../../../core/models/feed.model';
import { finalize } from 'rxjs';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, StoryList, PostCard, Suggestions],
  templateUrl: './home.html',
  styleUrl: './home.scss'
})
export class Home implements OnInit {
  private feedService = inject(FeedService);
  private cdr = inject(ChangeDetectorRef);

  posts: FeedPost[] = [];
  pageNumber = 1;
  pageSize = 10;
  hasNextPage = false;
  loading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadFeed();
  }

  loadFeed(): void {
    if (this.loading) {
      return;
    }

    this.loading = true;
    this.errorMessage = '';
    this.cdr.markForCheck();

    this.feedService.getFeed(this.pageNumber, this.pageSize)
      .pipe(
        finalize(() => {
          this.loading = false;
          this.cdr.markForCheck();
        })
      )
      .subscribe({
        next: (response) => {
          this.posts = [...this.posts, ...(response.posts ?? [])];
          this.pageNumber = response.pageNumber + 1;
          this.hasNextPage = response.hasNextPage;
          this.cdr.markForCheck();
        },
        error: (error) => {
          this.errorMessage =
            error.error?.message || 'Unable to load posts. Please try again.';
          this.cdr.markForCheck();
        }
      });
  }

  retry(): void {
    this.loadFeed();
  }
}
