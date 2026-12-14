import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface ConversationMember {
  userId: string;
  userName: string;
  fullName: string;
  profileImageUrl: string | null;
  joinedAt: string;
}

export interface ChatMessage {
  id: string;
  senderUserId: string;
  senderUserName: string;
  senderProfileImageUrl: string | null;
  content: string;
  createdAt: string;
  editedAt: string | null;
  isDeleted: boolean;
  isMine: boolean;
}

export interface Conversation {
  id: string;
  isGroup: boolean;
  groupName: string | null;
  createdAt: string;
  lastMessage: string | null;
  lastMessageAt: string | null;
  unreadCount: number;
  members: ConversationMember[];
}

export interface SearchUser {
  id: string;
  userName: string;
  fullName: string;
  profileImageUrl: string | null;
}

export interface CreateGroupRequest {
  groupName: string;
  memberUserIds: string[];
}

@Injectable({
  providedIn: 'root',
})
export class MessageService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/Messages`;
  private searchUrl = `${environment.apiUrl}/Search`;

  getConversations(): Observable<Conversation[]> {
    return this.http.get<Conversation[]>(`${this.apiUrl}/conversations`);
  }

  getMessages(conversationId: string): Observable<ChatMessage[]> {
    return this.http.get<ChatMessage[]>(`${this.apiUrl}/conversations/${conversationId}/messages`);
  }

  searchUsers(searchTerm: string): Observable<unknown> {
    const params = new HttpParams().set('query', searchTerm);

    return this.http.get<unknown>(`${this.searchUrl}/users`, { params });
  }

  createDirectConversation(userId: string): Observable<Conversation> {
    return this.http.post<Conversation>(`${this.apiUrl}/conversations/direct/${userId}`, {});
  }

  createGroup(request: CreateGroupRequest): Observable<Conversation> {
    return this.http.post<Conversation>(`${this.apiUrl}/conversations/group`, request);
  }

  sendMessage(conversationId: string, content: string): Observable<ChatMessage> {
    return this.http.post<ChatMessage>(`${this.apiUrl}/conversations/${conversationId}/messages`, {
      content,
    });
  }

  markAsRead(conversationId: string): Observable<unknown> {
    return this.http.put(`${this.apiUrl}/conversations/${conversationId}/read`, {});
  }

  editMessage(messageId: string, content: string): Observable<ChatMessage> {
    return this.http.put<ChatMessage>(`${this.apiUrl}/${messageId}`, { content });
  }

  deleteMessage(messageId: string): Observable<unknown> {
    return this.http.delete(`${this.apiUrl}/${messageId}`);
  }
}
