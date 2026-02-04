import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from './task.service';

export interface ReviewDto {
    id: number;
    taskId: number;
    taskTitle: string;
    reviewerId: number;
    reviewerName: string;
    revieweeId: number;
    revieweeName: string;
    rating: number;
    comment?: string;
    isWorkerReview: boolean;
    createdAt: string;
}

export interface CreateReviewDto {
    taskId: number;
    revieweeId: number;
    rating: number;
    comment?: string;
}

export interface ReviewSummary {
    averageRating: number;
    totalReviews: number;
    ratingBreakdown: { [key: number]: number };
}

@Injectable({
    providedIn: 'root'
})
export class ReviewService {
    private readonly apiUrl = 'http://localhost:5184/api/review';

    constructor(private http: HttpClient) { }

    getWorkerReviews(workerUserId: number, page = 1, pageSize = 10): Observable<PagedResult<ReviewDto>> {
        const params = new HttpParams()
            .set('page', page.toString())
            .set('pageSize', pageSize.toString());
        return this.http.get<ApiResponse<PagedResult<ReviewDto>>>(`${this.apiUrl}/worker/${workerUserId}`, { params })
            .pipe(map(r => r.data));
    }

    getWorkerReviewSummary(workerUserId: number): Observable<ReviewSummary> {
        return this.http.get<ApiResponse<ReviewSummary>>(`${this.apiUrl}/worker/${workerUserId}/summary`)
            .pipe(map(r => r.data));
    }

    createReview(dto: CreateReviewDto): Observable<ReviewDto> {
        return this.http.post<ApiResponse<ReviewDto>>(this.apiUrl, dto)
            .pipe(map(r => r.data));
    }
}
