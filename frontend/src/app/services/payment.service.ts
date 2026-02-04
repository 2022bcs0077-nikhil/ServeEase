import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { ApiResponse, PagedResult } from './task.service';

export interface PaymentDto {
    id: number;
    taskId: number;
    taskTitle: string;
    customerId: number;
    customerName: string;
    workerId: number;
    workerName: string;
    amount: number;
    platformFee: number;
    workerAmount: number;
    status: number;
    statusName: string;
    paymentMethod?: string;
    transactionId?: string;
    createdAt: string;
    completedAt?: string;
}

export interface CreatePaymentDto {
    taskId: number;
    amount: number;
    paymentMethod: string;
}

@Injectable({
    providedIn: 'root'
})
export class PaymentService {
    private readonly apiUrl = 'http://localhost:5184/api/payment';

    constructor(private http: HttpClient) { }

    getCustomerPayments(page = 1, pageSize = 10): Observable<PagedResult<PaymentDto>> {
        const params = new HttpParams()
            .set('page', page.toString())
            .set('pageSize', pageSize.toString());
        return this.http.get<ApiResponse<PagedResult<PaymentDto>>>(`${this.apiUrl}/customer`, { params })
            .pipe(map(r => r.data));
    }

    getWorkerPayments(page = 1, pageSize = 10): Observable<PagedResult<PaymentDto>> {
        const params = new HttpParams()
            .set('page', page.toString())
            .set('pageSize', pageSize.toString());
        return this.http.get<ApiResponse<PagedResult<PaymentDto>>>(`${this.apiUrl}/worker`, { params })
            .pipe(map(r => r.data));
    }

    createPayment(dto: CreatePaymentDto): Observable<PaymentDto> {
        return this.http.post<ApiResponse<PaymentDto>>(this.apiUrl, dto)
            .pipe(map(r => r.data));
    }

    getWorkerPaymentSummary(): Observable<{ totalEarnings: number; pendingAmount: number; completedPayments: number }> {
        return this.http.get<ApiResponse<any>>(`${this.apiUrl}/worker/summary`)
            .pipe(map(r => r.data));
    }
}
