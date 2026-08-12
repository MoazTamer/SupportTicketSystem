import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AssignTicketRequest,
  Comment,
  CreateTicketRequest,
  PagedResult,
  TicketDetail,
  TicketListItem,
  TicketQuery,
  TimeEntry,
  UpdateTicketPriorityRequest,
  UpdateTicketStatusRequest
} from '../models';

@Injectable({ providedIn: 'root' })
export class TicketService {
  private readonly baseUrl = `${environment.apiBaseUrl}/tickets`;

  constructor(private http: HttpClient) {}

  search(query: TicketQuery): Observable<PagedResult<TicketListItem>> {
    let params = new HttpParams();
    if (query.searchTerm) params = params.set('searchTerm', query.searchTerm);
    if (query.status) params = params.set('status', query.status);
    if (query.priority) params = params.set('priority', query.priority);
    if (query.sortBy) params = params.set('sortBy', query.sortBy);
    if (query.sortDescending !== undefined) params = params.set('sortDescending', String(query.sortDescending));
    params = params.set('pageNumber', String(query.pageNumber ?? 1));
    params = params.set('pageSize', String(query.pageSize ?? 10));

    return this.http.get<PagedResult<TicketListItem>>(this.baseUrl, { params });
  }

  getById(id: number): Observable<TicketDetail> {
    return this.http.get<TicketDetail>(`${this.baseUrl}/${id}`);
  }

  create(request: CreateTicketRequest): Observable<TicketDetail> {
    return this.http.post<TicketDetail>(this.baseUrl, request);
  }

  updateStatus(id: number, request: UpdateTicketStatusRequest): Observable<TicketDetail> {
    return this.http.put<TicketDetail>(`${this.baseUrl}/${id}/status`, request);
  }

  updatePriority(id: number, request: UpdateTicketPriorityRequest): Observable<TicketDetail> {
    return this.http.put<TicketDetail>(`${this.baseUrl}/${id}/priority`, request);
  }

  assign(id: number, request: AssignTicketRequest): Observable<TicketDetail> {
    return this.http.put<TicketDetail>(`${this.baseUrl}/${id}/assign`, request);
  }

  addComment(ticketId: number, content: string): Observable<Comment> {
    return this.http.post<Comment>(`${this.baseUrl}/${ticketId}/comments`, { content });
  }

  addTimeEntry(ticketId: number, workDate: string, durationMinutes: number, description?: string): Observable<TimeEntry> {
    return this.http.post<TimeEntry>(`${this.baseUrl}/${ticketId}/time-entries`, {
      workDate,
      durationMinutes,
      description
    });
  }
}
