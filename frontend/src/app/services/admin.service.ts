import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from './task.service';

export interface DashboardStatsDto {
    totalUsers: number;
    totalCustomers: number;
    totalWorkers: number;
    activeWorkers: number;
    totalTasks: number;
    openTasks: number;
    completedTasks: number;
    pendingComplaints: number;
    totalRevenue: number;
    monthlyRevenue: number;
}

export interface UserManagementDto {
    id: number;
    fullName: string;
    email: string;
    phone: string;
    role: number;
    roleName: string;
    isActive: boolean;
    isEmailVerified: boolean;
    createdAt: string;
    taskCount?: number;
    complaintCount?: number;
}

export interface ServiceCategoryDto {
    id: number;
    name: string;
    description?: string;
    iconUrl?: string;
    isActive: boolean;
}

@Injectable({
    providedIn: 'root'
})
export class AdminService {
    private readonly apiUrl = 'http://localhost:5184/api/admin';

    constructor(private http: HttpClient) { }

    getDashboardStats(): Observable<DashboardStatsDto> {
        return this.http.get<ApiResponse<DashboardStatsDto>>(`${this.apiUrl}/dashboard`)
            .pipe(map(r => r.data));
    }

    getUsers(page = 1, pageSize = 10, search?: string, role?: string): Observable<PagedResult<UserManagementDto>> {
        let params = new HttpParams()
            .set('page', page.toString())
            .set('pageSize', pageSize.toString());
        if (search) params = params.set('search', search);
        if (role) params = params.set('role', role);
        return this.http.get<ApiResponse<PagedResult<UserManagementDto>>>(`${this.apiUrl}/users`, { params })
            .pipe(map(r => r.data));
    }

    verifyWorker(workerId: number): Observable<void> {
        return this.http.post<ApiResponse<void>>(`${this.apiUrl}/workers/${workerId}/verify`, {})
            .pipe(map(() => undefined));
    }

    suspendUser(userId: number, reason: string): Observable<void> {
        return this.http.post<ApiResponse<void>>(`${this.apiUrl}/users/suspend`, { userId, reason })
            .pipe(map(() => undefined));
    }

    activateUser(userId: number): Observable<void> {
        return this.http.post<ApiResponse<void>>(`${this.apiUrl}/users/${userId}/activate`, {})
            .pipe(map(() => undefined));
    }

    getServiceCategories(): Observable<ServiceCategoryDto[]> {
        return this.http.get<ApiResponse<ServiceCategoryDto[]>>(`${this.apiUrl}/categories`)
            .pipe(map(r => r.data));
    }
}
