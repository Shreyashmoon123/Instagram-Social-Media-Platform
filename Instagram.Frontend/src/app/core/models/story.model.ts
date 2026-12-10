
export interface Story {
  id: string;
  userId: string;
  userName: string;
  fullName: string;
  profileImageUrl: string | null;
  mediaUrl: string;
  mediaType: string;
  createdAt: string;
  expiresAt: string;
  viewsCount: number;
  isViewedByCurrentUser: boolean;
}

export interface StoryGroup {
  userId: string;
  userName: string;
  fullName: string;
  profileImageUrl: string | null;
  stories: Story[];
  hasUnseenStory: boolean;
}
