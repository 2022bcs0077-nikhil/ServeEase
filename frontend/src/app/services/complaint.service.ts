import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from './task.service';

export interface ComplaintDto {
    id: number;
    taskId: number;
    taskTitle: string;
    filedById: number;
    filedByName: string;
    againstId: number;
    againstName: string;
    subject: string;
    description: string;
    status: number;
    statusName: string;
    resolution?: string;
    resolvedById?: number;
    resolvedByName?: string;
    createdAt: string;
    resolvedAt?: string;
}

export interface CreateComplaintDto {
    taskId: number;
    againstId: number;
    subject: string;
    description: string;
}

export interface ResolveComplaintDto {
    complaintId: number;
    resolution: string;
}

@Injectable({
    providedIn: 'root'
})
export class ComplaintService {
    private readonly apiUrl = 'http://localhost:5184/api/complaint';

    constructor(private http: HttpClient) { }

    getMyComplaints(page = 1, pageSize = 10): Observable<PagedResult<ComplaintDto>> {
        const params = new HttpParams()
            .set('page', page.toString())
            .set('pageSize', pageSize.toString());
        return this.http.get<ApiResponse<PagedResult<ComplaintDto>>>(`${this.apiUrl}/my`, { params })
            .pipe(map(r => r.data));
    }

    getAllComplaints(status?: number, page = 1, pageSize = 10): Observable<PagedResult<ComplaintDto>> {
        let params = new HttpParams()
            .set('page', page.toString())
            .set('pageSize', pageSize.toString());
        if (status !== undefined) {
            params = params.set('status', status.toString());
        }
        return this.http.get<ApiResponse<PagedResult<ComplaintDto>>>(this.apiUrl, { params })
            .pipe(map(r => r.data));
    }

    createComplaint(dto: CreateComplaintDto): Observable<ComplaintDto> {
        return this.http.post<ApiResponse<ComplaintDto>>(this.apiUrl, dto)
            .pipe(map(r => r.data));
    }

    resolveComplaint(dto: ResolveComplaintDto): Observable<ComplaintDto> {
        return this.http.post<ApiResponse<ComplaintDto>>(`${this.apiUrl}/resolve`, dto)
            .pipe(map(r => r.data));
    }
}
