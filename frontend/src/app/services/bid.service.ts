import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from './task.service';

export interface BidDto {
    id: number;
    taskId: number;
    taskTitle: string;
    workerId: number;
    workerUserId: number;
    workerName: string;
    workerProfileImage?: string;
    workerRating: number;
    workerCompletedTasks: number;
    workerIsVerified: boolean;
    amount: number;
    proposal?: string;
    estimatedHours: number;
    status: number;
    statusName: string;
    createdAt: string;
}

export interface CreateBidDto {
    taskId: number;
    amount: number;
    proposal?: string;
    estimatedHours: number;
}

@Injectable({
    providedIn: 'root'
})
export class BidService {
    private readonly apiUrl = 'http://localhost:5184/api/bid';

    constructor(private http: HttpClient) { }

    getTaskBids(taskId: number, page = 1, pageSize = 10): Observable<PagedResult<BidDto>> {
        const params = new HttpParams()
            .set('page', page.toString())
            .set('pageSize', pageSize.toString());
        return this.http.get<ApiResponse<PagedResult<BidDto>>>(`${this.apiUrl}/task/${taskId}`, { params })
            .pipe(map(r => r.data));
    }

    getWorkerBids(page = 1, pageSize = 10): Observable<PagedResult<BidDto>> {
        const params = new HttpParams()
            .set('page', page.toString())
            .set('pageSize', pageSize.toString());
        return this.http.get<ApiResponse<PagedResult<BidDto>>>(`${this.apiUrl}/worker`, { params })
            .pipe(map(r => r.data));
    }

    createBid(dto: CreateBidDto): Observable<BidDto> {
        return this.http.post<ApiResponse<BidDto>>(this.apiUrl, dto)
            .pipe(map(r => r.data));
    }

    acceptBid(bidId: number): Observable<BidDto> {
        return this.http.post<ApiResponse<BidDto>>(`${this.apiUrl}/${bidId}/accept`, {})
            .pipe(map(r => r.data));
    }

    rejectBid(bidId: number): Observable<BidDto> {
        return this.http.post<ApiResponse<BidDto>>(`${this.apiUrl}/${bidId}/reject`, {})
            .pipe(map(r => r.data));
    }

    withdrawBid(bidId: number): Observable<void> {
        return this.http.delete<ApiResponse<void>>(`${this.apiUrl}/${bidId}`)
            .pipe(map(() => undefined));
    }
}
