
import { Component, OnInit, ChangeDetectorRef, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { StoryService } from '../../../../core/services/story.service';
import { AuthService } from '../../../../core/services/auth.service';
import { Story, StoryGroup } from '../../../../core/models/story.model';

@Component({
  selector: 'app-story-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './story-list.html',
  styleUrl: './story-list.scss'
})
export class StoryList implements OnInit {
  private storyService = inject(StoryService);
  private authService = inject(AuthService);
  private cdr = inject(ChangeDetectorRef);

  storyGroups: StoryGroup[] = [];
  loading = false;
  errorMessage = '';

  activeStoryIndex = -1;
  allStories: Story[] = [];

  showCreateStory = false;
  mediaUrl = '';
  mediaType: 'image' | 'video' = 'image';
  creatingStory = false;
  createError = '';
  createSuccess = '';

  ngOnInit(): void {
    this.loadStories();
  }

  get activeStory(): Story | null {
    return this.activeStoryIndex >= 0
      ? this.allStories[this.activeStoryIndex] ?? null
      : null;
  }

  loadStories(): void {
    this.loading = true;
    this.errorMessage = '';

    this.storyService.getStoriesFeed().subscribe({
      next: (stories) => {
        this.groupStories(stories ?? []);
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.loading = false;
        this.errorMessage =
          error.error?.message || 'Unable to load stories.';
        this.cdr.markForCheck();
      }
    });
  }

  private groupStories(stories: Story[]): void {
    const groups = new Map<string, StoryGroup>();

    for (const story of stories) {
      if (!groups.has(story.userId)) {
        groups.set(story.userId, {
          userId: story.userId,
          userName: story.userName,
          fullName: story.fullName,
          profileImageUrl: story.profileImageUrl,
          stories: [],
          hasUnseenStory: false
        });
      }

      const group = groups.get(story.userId)!;
      group.stories.push(story);

      if (!story.isViewedByCurrentUser) {
        group.hasUnseenStory = true;
      }
    }

    this.storyGroups = Array.from(groups.values());
    this.allStories = this.storyGroups.flatMap(group => group.stories);
  }

  openStory(group: StoryGroup): void {
    const firstStory = group.stories[0];

    this.activeStoryIndex = this.allStories.findIndex(
      story => story.id === firstStory.id
    );

    this.markCurrentStoryViewed();
  }

  nextStory(): void {
    if (this.activeStoryIndex < this.allStories.length - 1) {
      this.activeStoryIndex++;
      this.markCurrentStoryViewed();
    } else {
      this.closeStory();
    }
  }

  previousStory(): void {
    if (this.activeStoryIndex > 0) {
      this.activeStoryIndex--;
      this.markCurrentStoryViewed();
    }
  }

  closeStory(): void {
    this.activeStoryIndex = -1;
  }

  private markCurrentStoryViewed(): void {
    const story = this.activeStory;

    if (!story || story.isViewedByCurrentUser) {
      return;
    }

    const currentUser = this.authService.getUser();

    if (currentUser?.userId === story.userId) {
      return;
    }

    this.storyService.markStoryAsViewed(story.id).subscribe({
      next: () => {
        story.isViewedByCurrentUser = true;
        this.updateGroupStatus(story.userId);
        this.cdr.markForCheck();
      }
    });
  }

  private updateGroupStatus(userId: string): void {
    const group = this.storyGroups.find(item => item.userId === userId);

    if (group) {
      group.hasUnseenStory = group.stories.some(
        story => !story.isViewedByCurrentUser
      );
    }
  }

  openCreateStory(): void {
    this.showCreateStory = true;
    this.createError = '';
    this.createSuccess = '';
  }

  closeCreateStory(): void {
    if (this.creatingStory) {
      return;
    }

    this.showCreateStory = false;
    this.mediaUrl = '';
    this.mediaType = 'image';
    this.createError = '';
  }

  publishStory(): void {
    const url = this.mediaUrl.trim();

    if (!url) {
      this.createError = 'Please enter an image or video URL.';
      return;
    }

    try {
      const parsedUrl = new URL(url);

      if (parsedUrl.protocol !== 'http:' && parsedUrl.protocol !== 'https:') {
        this.createError = 'Please enter a valid HTTP or HTTPS URL.';
        return;
      }
    } catch {
      this.createError = 'Please enter a valid URL.';
      return;
    }

    this.creatingStory = true;
    this.createError = '';

    this.storyService.createStory({
      mediaUrl: url,
      mediaType: this.mediaType
    }).subscribe({
      next: () => {
        this.creatingStory = false;
        this.showCreateStory = false;
        this.mediaUrl = '';
        this.mediaType = 'image';
        this.createSuccess = 'Story published successfully.';
        this.loadStories();
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.creatingStory = false;
        this.createError =
          error.error?.message || 'Unable to publish story.';
        this.cdr.markForCheck();
      }
    });
  }

  getInitial(userName: string): string {
    return userName?.charAt(0).toUpperCase() || '?';
  }
}
