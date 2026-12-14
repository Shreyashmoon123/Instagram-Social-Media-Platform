import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
  Subject,
  catchError,
  debounceTime,
  distinctUntilChanged,
  finalize,
  of,
  switchMap,
  takeUntil,
} from 'rxjs';
import {
  ChatMessage,
  Conversation,
  MessageService,
  SearchUser,
} from '../../../../core/services/message.service';

@Component({
  selector: 'app-messages',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './messages.html',
  styleUrl: './messages.scss',
})
export class MessagesPage implements OnInit, OnDestroy {
  private messageService = inject(MessageService);
  private searchSubject = new Subject<string>();
  private destroySubject = new Subject<void>();

  conversations: Conversation[] = [];
  messages: ChatMessage[] = [];
  searchResults: SearchUser[] = [];
  selectedConversation: Conversation | null = null;

  isLoading = false;
  isMessagesLoading = false;
  isSending = false;
  isSearchingUsers = false;
  isCreatingChat = false;

  errorMessage = '';
  messageText = '';
  searchText = '';
  userSearchText = '';

  showNewChat = false;
  showGroupForm = false;
  groupName = '';
  groupMemberIds = '';

  ngOnInit(): void {
    this.loadConversations();
    this.setupUserSearch();
  }

  ngOnDestroy(): void {
    this.destroySubject.next();
    this.destroySubject.complete();
    this.searchSubject.complete();
  }

  private setupUserSearch(): void {
    this.searchSubject
      .pipe(
        debounceTime(350),
        distinctUntilChanged(),
        switchMap((searchTerm) => {
          if (searchTerm.length < 2) {
            this.searchResults = [];
            this.isSearchingUsers = false;
            return of(null);
          }

          this.isSearchingUsers = true;
          this.errorMessage = '';

          return this.messageService.searchUsers(searchTerm).pipe(
            catchError((error) => {
              console.error('User search error:', error);
              this.errorMessage = error.error?.message || 'Unable to search users.';
              return of(null);
            }),
            finalize(() => (this.isSearchingUsers = false)),
          );
        }),
        takeUntil(this.destroySubject),
      )
      .subscribe((result) => {
        if (result !== null) {
          this.searchResults = this.normalizeSearchResults(result);
        }
      });
  }

  onUserSearchChange(value: string): void {
    this.userSearchText = value;
    this.searchSubject.next(value.trim());
  }

  private normalizeSearchResults(response: unknown): SearchUser[] {
    const data = response as Record<string, unknown> | unknown[];

    if (Array.isArray(data)) {
      return data
        .map((item) => this.mapSearchUser(item))
        .filter((user): user is SearchUser => user !== null);
    }

    if (!data || typeof data !== 'object') {
      return [];
    }

    const object = data as Record<string, unknown>;

    for (const key of ['users', 'items', 'results', 'data']) {
      if (Array.isArray(object[key])) {
        return (object[key] as unknown[])
          .map((item) => this.mapSearchUser(item))
          .filter((user): user is SearchUser => user !== null);
      }
    }

    return [];
  }

  private mapSearchUser(value: unknown): SearchUser | null {
    if (!value || typeof value !== 'object') {
      return null;
    }

    const user = value as Record<string, unknown>;

    const id = String(user['userId'] ?? user['id'] ?? '');
    const userName = String(user['userName'] ?? user['username'] ?? 'Instagram User');

    if (!this.isValidGuid(id)) {
      return null;
    }

    return {
      id,
      userName,
      fullName: String(user['fullName'] ?? user['name'] ?? userName),
      profileImageUrl: user['profileImageUrl'] ? String(user['profileImageUrl']) : null,
    };
  }

  loadConversations(): void {
    this.messageService.getConversations().subscribe({
      next: (result) => {
        this.conversations = Array.isArray(result) ? result : [];

        if (this.conversations.length === 0) {
          this.selectedConversation = null;
          this.messages = [];
          return;
        }

        const latestConversation = [...this.conversations].sort(
          (a, b) =>
            new Date(b.lastMessageAt || 0).getTime() - new Date(a.lastMessageAt || 0).getTime(),
        )[0];

        this.finishOpeningConversation(latestConversation);
      },
      error: (error) => {
        console.error('Conversations API error:', error);
        this.errorMessage = 'Unable to load conversations.';
      },
    });
  }

  get filteredConversations(): Conversation[] {
    const search = this.searchText.trim().toLowerCase();

    if (!search) {
      return this.conversations;
    }

    return this.conversations.filter((conversation) =>
      this.getConversationName(conversation).toLowerCase().includes(search),
    );
  }

  startDirectChat(user: SearchUser): void {
    if (!this.isValidGuid(user.id) || this.isCreatingChat) {
      return;
    }

    this.isCreatingChat = true;
    this.errorMessage = '';

    this.messageService
      .createDirectConversation(user.id)
      .pipe(finalize(() => (this.isCreatingChat = false)))
      .subscribe({
        next: (response) => {
          const result = response as unknown as Record<string, unknown>;
          const conversationId = String(
            result?.['id'] ?? result?.['conversationId'] ?? result?.['conversationID'] ?? '',
          );

          if (this.isValidGuid(conversationId)) {
            this.openConversationById(conversationId, user);
            return;
          }

          this.findConversationAfterCreation(user);
        },
        error: (error) => {
          console.error('Create direct chat error:', error);
          this.errorMessage = error.error?.message || 'Could not start conversation.';
        },
      });
  }

  private findConversationAfterCreation(user: SearchUser): void {
    this.messageService.getConversations().subscribe({
      next: (result) => {
        this.conversations = Array.isArray(result) ? result : [];

        const conversation = this.conversations.find((item) =>
          item.members?.some((member) => member.userId === user.id),
        );

        if (conversation) {
          this.finishOpeningConversation(conversation);
        } else {
          this.errorMessage = 'Conversation created, but it could not be found in your chat list.';
        }
      },
      error: (error) => {
        console.error('Reload conversations error:', error);
        this.errorMessage = 'Conversation created, but chats could not be loaded.';
      },
    });
  }

  private openConversationById(id: string, user: SearchUser): void {
    const existing = this.conversations.find((item) => item.id === id);

    if (existing) {
      this.finishOpeningConversation(existing);
      return;
    }

    this.messageService.getConversations().subscribe({
      next: (result) => {
        this.conversations = Array.isArray(result) ? result : [];

        const conversation = this.conversations.find(
          (item) => item.id === id || item.members?.some((member) => member.userId === user.id),
        );

        if (conversation) {
          this.finishOpeningConversation(conversation);
        } else {
          this.errorMessage = 'Conversation created, but it was not found in your chat list.';
        }
      },
      error: (error) => {
        console.error('Load conversations error:', error);
        this.errorMessage = 'Could not load the created conversation.';
      },
    });
  }

  private finishOpeningConversation(conversation: Conversation): void {
    this.selectedConversation = conversation;
    this.messages = [];
    this.showNewChat = false;
    this.showGroupForm = false;
    this.userSearchText = '';
    this.searchResults = [];
    this.searchSubject.next('');

    this.loadMessages(conversation.id);

    this.messageService.markAsRead(conversation.id).subscribe({
      next: () => (conversation.unreadCount = 0),
      error: (error) => console.error('Mark as read error:', error),
    });
  }

  selectConversation(conversation: Conversation): void {
    this.finishOpeningConversation(conversation);
  }

  loadMessages(conversationId: string): void {
    this.isMessagesLoading = true;

    this.messageService
      .getMessages(conversationId)
      .pipe(finalize(() => (this.isMessagesLoading = false)))
      .subscribe({
        next: (result) => {
          this.messages = Array.isArray(result) ? result : [];
        },
        error: (error) => {
          this.messages = [];
          console.error('Messages API error:', error);
          this.errorMessage = error.error?.message || 'Unable to load messages.';
        },
      });
  }

  sendMessage(): void {
    const content = this.messageText.trim();
    const conversation = this.selectedConversation;

    if (!content || !conversation || this.isSending) {
      return;
    }

    this.isSending = true;
    this.errorMessage = '';

    this.messageService
      .sendMessage(conversation.id, content)
      .pipe(finalize(() => (this.isSending = false)))
      .subscribe({
        next: (response) => {
          this.messages = [...this.messages, response];
          this.messageText = '';

          conversation.lastMessage = response.content;
          conversation.lastMessageAt = response.createdAt;

          this.conversations = [...this.conversations];
        },
        error: (error) => {
          console.error('Send message error:', error);
          this.errorMessage = error.error?.message || 'Message could not be sent.';
        },
      });
  }

  createGroup(): void {
    const name = this.groupName.trim();
    const memberUserIds = this.groupMemberIds
      .split(',')
      .map((id) => id.trim())
      .filter(Boolean);

    if (!name || !memberUserIds.length || memberUserIds.some((id) => !this.isValidGuid(id))) {
      this.errorMessage = 'Enter a group name and valid member GUIDs.';
      return;
    }

    this.messageService.createGroup({ groupName: name, memberUserIds }).subscribe({
      next: (conversation) => {
        this.groupName = '';
        this.groupMemberIds = '';
        this.showGroupForm = false;
        this.showNewChat = false;

        if (conversation?.id) {
          this.finishOpeningConversation(conversation);
        }

        this.loadConversations();
      },
      error: (error) => {
        console.error('Create group error:', error);
        this.errorMessage = error.error?.message || 'Could not create group.';
      },
    });
  }

  editMessage(message: ChatMessage): void {
    if (!message.isMine || message.isDeleted) {
      return;
    }

    const content = prompt('Edit message:', message.content);

    if (!content?.trim() || content.trim() === message.content) {
      return;
    }

    this.messageService.editMessage(message.id, content.trim()).subscribe({
      next: () => {
        if (this.selectedConversation) {
          this.loadMessages(this.selectedConversation.id);
        }
      },
      error: (error) => {
        console.error('Edit message error:', error);
        this.errorMessage = error.error?.message || 'Could not edit message.';
      },
    });
  }

  deleteMessage(message: ChatMessage): void {
    if (!message.isMine || !confirm('Delete this message?')) {
      return;
    }

    this.messageService.deleteMessage(message.id).subscribe({
      next: () => {
        if (this.selectedConversation) {
          this.loadMessages(this.selectedConversation.id);
        }
      },
      error: (error) => {
        console.error('Delete message error:', error);
        this.errorMessage = error.error?.message || 'Could not delete message.';
      },
    });
  }

  getConversationName(conversation: Conversation): string {
    if (conversation.isGroup) {
      return conversation.groupName || 'Group Chat';
    }

    const member = conversation.members?.[0];
    return member?.fullName || member?.userName || 'Instagram User';
  }

  getConversationImage(conversation: Conversation): string {
    const member = conversation.members?.[0];

    return (
      member?.profileImageUrl || 'https://ui-avatars.com/api/?name=User&background=e9ecef&color=333'
    );
  }

  getUserImage(user: SearchUser): string {
    return (
      user.profileImageUrl ||
      `https://ui-avatars.com/api/?name=${encodeURIComponent(user.userName)}&background=e9ecef&color=333`
    );
  }

  getMessageTime(date: string | null): string {
    if (!date) {
      return '';
    }

    return new Date(date).toLocaleTimeString([], {
      hour: '2-digit',
      minute: '2-digit',
    });
  }

  private isValidGuid(value: string): boolean {
    return /^[0-9a-f]{8}-[0-9a-f]{4}-[1-8][0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$/i.test(value);
  }
}
