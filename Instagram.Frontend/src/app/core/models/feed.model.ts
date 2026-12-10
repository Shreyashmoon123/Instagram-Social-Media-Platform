export interface FeedMedia {
  id: string;
  mediaUrl: string;
  mediaType: string;
  position: number;
}

export interface FeedPost {
  id: string;
  userId: string;
  userName: string;
  profileImageUrl: string | null;
  caption: string;
  createdAt: string;
  likeCount: number;
  commentCount: number;
  isLikedByCurrentUser: boolean;
  media: FeedMedia[];
}

export interface FeedResponse {
  pageNumber: number;
  pageSize: number;
  totalPosts: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
  posts: FeedPost[];
}