import { Component, Input } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FeedPost } from '../../../../core/models/feed.model';

@Component({
  selector: 'app-post-card',
  standalone: true,
  imports: [CommonModule, DatePipe],
  templateUrl: './post-card.html',
  styleUrl: './post-card.scss'
})
export class PostCard {
  @Input({ required: true }) post!: FeedPost;

  get primaryMediaUrl(): string | null {
    const media = [...(this.post.media ?? [])]
      .sort((a, b) => a.position - b.position);

    return media.length > 0 ? media[0].mediaUrl : null;
  }
}