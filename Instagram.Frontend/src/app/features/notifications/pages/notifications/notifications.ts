
import { Component, OnInit, ChangeDetectorRef, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  NotificationService,
  AppNotification
} from '../../../../core/services/notification.service';

@Component({
  selector: 'app-notifications',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './notifications.html',
  styleUrl: './notifications.scss'
})
export class NotificationsPage implements OnInit {
  private notificationService = inject(NotificationService);
  private cdr = inject(ChangeDetectorRef);

  notifications: AppNotification[] = [];
  activeTab: 'all' | 'unread' = 'all';

  unreadCount = 0;
  loading = false;
  actionId = '';
  markingAll = false;

  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadNotifications();
    this.loadUnreadCount();
  }

  get displayedNotifications(): AppNotification[] {
    if (this.activeTab === 'unread') {
      return this.notifications.filter(item => !item.isRead);
    }

    return this.notifications;
  }

  setTab(tab: 'all' | 'unread'): void {
  this.activeTab = tab;
  this.errorMessage = '';
  this.successMessage = '';
  this.loadNotifications();
}

  loadNotifications(): void {
    this.loading = true;
    this.errorMessage = '';

    const request = this.activeTab === 'unread'
      ? this.notificationService.getUnreadNotifications()
      : this.notificationService.getNotifications();

    request.subscribe({
      next: (notifications) => {
        this.notifications = notifications || [];
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.loading = false;
        this.errorMessage =
          error.error?.message || 'Unable to load notifications.';
        this.cdr.markForCheck();
      }
    });
  }

  loadUnreadCount(): void {
    this.notificationService.getUnreadCount().subscribe({
      next: (response) => {
        this.unreadCount = response.unreadCount || 0;
        this.cdr.markForCheck();
      },
      error: () => {
        this.cdr.markForCheck();
      }
    });
  }

  markAsRead(notification: AppNotification): void {
    if (notification.isRead || this.actionId) return;

    this.actionId = notification.id;
    this.errorMessage = '';
    this.successMessage = '';

    this.notificationService.markAsRead(notification.id).subscribe({
      next: () => {
        notification.isRead = true;
        this.unreadCount = Math.max(0, this.unreadCount - 1);
        this.successMessage = 'Notification marked as read.';
        this.actionId = '';
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.actionId = '';
        this.errorMessage =
          error.error?.message || 'Unable to mark notification as read.';
        this.cdr.markForCheck();
      }
    });
  }

  markAllAsRead(): void {
    if (this.markingAll || this.unreadCount === 0) return;

    this.markingAll = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.notificationService.markAllAsRead().subscribe({
      next: () => {
        this.notifications = this.notifications.map(item => ({
          ...item,
          isRead: true
        }));

        this.unreadCount = 0;
        this.markingAll = false;
        this.successMessage = 'All notifications marked as read.';
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.markingAll = false;
        this.errorMessage =
          error.error?.message || 'Unable to mark all as read.';
        this.cdr.markForCheck();
      }
    });
  }

  deleteNotification(notification: AppNotification): void {
    if (this.actionId) return;

    this.actionId = notification.id;
    this.errorMessage = '';
    this.successMessage = '';

    this.notificationService.deleteNotification(notification.id).subscribe({
      next: () => {
        this.notifications = this.notifications.filter(
          item => item.id !== notification.id
        );

        if (!notification.isRead) {
          this.unreadCount = Math.max(0, this.unreadCount - 1);
        }

        this.actionId = '';
        this.successMessage = 'Notification deleted successfully.';
        this.cdr.markForCheck();
      },
      error: (error) => {
        this.actionId = '';
        this.errorMessage =
          error.error?.message || 'Unable to delete notification.';
        this.cdr.markForCheck();
      }
    });
  }

  getNotificationMessage(notification: AppNotification): string {
    const type = String(notification.type)
      .replace(/([a-z])([A-Z])/g, '$1 $2')
      .replace(/[_-]/g, ' ')
      .toLowerCase();

    const messages: Record<string, string> = {
      like: 'liked your post.',
      comment: 'commented on your post.',
      follow: 'started following you.',
      followrequest: 'sent you a follow request.',
      follow_request: 'sent you a follow request.',
      followaccepted: 'accepted your follow request.',
      follow_accepted: 'accepted your follow request.',
      mention: 'mentioned you.',
      reply: 'replied to your comment.'
    };

    return messages[type] || `sent you a ${type} notification.`;
  }

  getNotificationDate(date: string): string {
    return new Date(date).toLocaleString();
  }

  getInitial(userName: string): string {
    return userName?.charAt(0).toUpperCase() || '?';
  }
}
