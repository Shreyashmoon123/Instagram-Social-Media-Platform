import { Routes } from '@angular/router';
import { Login } from './features/auth/pages/login/login';
import { Register } from './features/auth/pages/register/register';
import { Home } from './features/home/pages/home/home';
import { ProfilePage } from './features/profile/pages/profile/profile';
import { authGuard } from './core/guards/auth.guard';
import { PostDetailPage } from './features/posts/pages/post-detail/post-detail';
import { CreatePostPage } from './features/posts/pages/create-post/create-post';
import { FollowPage } from './features/follow/pages/follow/follow';
import { NotificationsPage } from './features/notifications/pages/notifications/notifications';
import { ExplorePage } from './features/explore/pages/explore/explore';
import { MessagesPage } from './features/messages/pages/messages/messages';
import { SavedPostsPage } from './features/saved-posts/pages/saved-posts/saved-posts';
export const routes: Routes = [
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full',
  },
  {
    path: 'login',
    component: Login,
  },
  {
    path: 'register',
    component: Register,
  },
  {
    path: 'home',
    component: Home,
    canActivate: [authGuard],
  },
  { path: 'notifications', component: NotificationsPage, canActivate: [authGuard] },
  {
    path: 'profile',
    component: ProfilePage,
    canActivate: [authGuard],
  },
  { path: 'post/:id', component: PostDetailPage, canActivate: [authGuard] },
  { path: 'create', component: CreatePostPage, canActivate: [authGuard] },
  { path: 'follow', component: FollowPage, canActivate: [authGuard] },
  { path: 'explore', component: ExplorePage, canActivate: [authGuard] },
  {
    path: 'messages',
    component: MessagesPage,
    canActivate: [authGuard],
  },
  {
    path: 'saved',
    component: SavedPostsPage,
    canActivate: [authGuard],
  },
  {
    path: '**',
    redirectTo: 'login',
  },
];
