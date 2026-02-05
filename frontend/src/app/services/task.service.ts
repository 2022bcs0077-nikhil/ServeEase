import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';

export interface ApiResponse<T> {
    success: boolean;
    message: string;
    data: T;
    errors?: string[];
}

export interface TaskDto {
    id: number;
    title: string;
    description: string;
    category: number;
    categoryName: string;
    status: number;
    statusName: string;
    customerId: number;
    customerName: string;
    customerPhone?: string;
    assignedWorkerId?: number;
    assignedWorkerName?: string;
    workerRating?: number;
    address: string;
    city: string;
    zipCode: string;
    latitude: number;
    longitude: number;
    estimatedBudget?: number;
    finalPrice?: number;
    preferredDate?: string;
    preferredTimeSlot?: string;
    createdAt: string;
    assignedAt?: string;
    startedAt?: string;
    completedAt?: string;
    bidCount: number;
    lowestBid?: number;
}

export interface CreateTaskDto {
    title: string;
    description: string;
    category: number;
    address: string;
    city: string;
    zipCode: string;
    latitude: number;
    longitude: number;
    estimatedBudget?: number;
    preferredDate?: string;
    preferredTimeSlot?: string;
}

export interface PagedResult<T> {
    items: T[];
    totalCount: number;
    page: number;
    pageSize: number;
    totalPages: number;
}

@Injectable({
    providedIn: 'root'
})
export class TaskService {
    private readonly apiUrl = 'http://localhost:5184/api/task';

    constructor(private http: HttpClient) { }

    getCustomerTasks(status?: number, page = 1, pageSize = 10): Observable<PagedResult<TaskDto>> {
        let params = new HttpParams()
            .set('page', page.toString())
            .set('pageSize', pageSize.toString());
        if (status !== undefined) {
            params = params.set('status', status.toString());
        }
        return this.http.get<ApiResponse<PagedResult<TaskDto>>>(`${this.apiUrl}/customer`, { params })
            .pipe(map(r => r.data));
    }

    getWorkerTasks(status?: number, page = 1, pageSize = 10): Observable<PagedResult<TaskDto>> {
        let params = new HttpParams()
            .set('page', page.toString())
            .set('pageSize', pageSize.toString());
        if (status !== undefined) {
            params = params.set('status', status.toString());
        }
        return this.http.get<ApiResponse<PagedResult<TaskDto>>>(`${this.apiUrl}/worker`, { params })
            .pipe(map(r => r.data));
    }

    getAssignedTasks(status?: number, page = 1, pageSize = 10): Observable<PagedResult<TaskDto>> {
        let params = new HttpParams()
            .set('page', page.toString())
            .set('pageSize', pageSize.toString());
        if (status !== undefined) {
            params = params.set('status', status.toString());
        }
        return this.http.get<ApiResponse<PagedResult<TaskDto>>>(`${this.apiUrl}/worker/assigned`, { params })
            .pipe(map(r => r.data));
    }

    getTaskById(id: number): Observable<TaskDto> {
        return this.http.get<ApiResponse<TaskDto>>(`${this.apiUrl}/${id}`)
            .pipe(map(r => r.data));
    }

    createTask(dto: CreateTaskDto): Observable<TaskDto> {
        return this.http.post<ApiResponse<TaskDto>>(this.apiUrl, dto)
            .pipe(map(r => r.data));
    }

    getNearbyTasks(latitude: number, longitude: number, radiusKm = 10, page = 1, pageSize = 10): Observable<PagedResult<TaskDto>> {
        const params = new HttpParams()
            .set('latitude', latitude.toString())
            .set('longitude', longitude.toString())
            .set('radiusKm', radiusKm.toString())
            .set('page', page.toString())
            .set('pageSize', pageSize.toString());
        return this.http.get<ApiResponse<PagedResult<TaskDto>>>(`${this.apiUrl}/nearby`, { params })
            .pipe(map(r => r.data));
    }

    searchTasks(category?: number, city?: string, page = 1, pageSize = 10): Observable<PagedResult<TaskDto>> {
        let params = new HttpParams()
            .set('page', page.toString())
            .set('pageSize', pageSize.toString());
        if (category !== undefined) params = params.set('category', category.toString());
        if (city) params = params.set('city', city);
        return this.http.get<ApiResponse<PagedResult<TaskDto>>>(`${this.apiUrl}/search`, { params })
            .pipe(map(r => r.data));
    }

    updateTaskStatus(id: number, status: number, notes?: string): Observable<TaskDto> {
        return this.http.put<ApiResponse<TaskDto>>(`${this.apiUrl}/${id}/status`, { status, notes })
            .pipe(map(r => r.data));
    }
}
