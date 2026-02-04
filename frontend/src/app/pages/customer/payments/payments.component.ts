import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { SidebarComponent } from '../../../shared/sidebar/sidebar.component';
import { PaymentService, PaymentDto } from '../../../services/payment.service';

@Component({
    selector: 'app-payments',
    standalone: true,
    imports: [CommonModule, RouterLink, SidebarComponent],
    templateUrl: './payments.component.html',
    styleUrl: './payments.component.scss'
})
export class PaymentsComponent implements OnInit {
    payments: PaymentDto[] = [];
    isLoading = true;

    constructor(private cdr: ChangeDetectorRef, private paymentService: PaymentService) { }

    ngOnInit(): void {
        this.loadPayments();
    }

    private loadPayments(): void {
        this.paymentService.getCustomerPayments().subscribe({
            next: (result) => {
                this.payments = result.items || [];
                this.isLoading = false;
                this.cdr.detectChanges();
            },
            error: (err) => {
                console.error('Error loading payments:', err);
                this.isLoading = false;
                this.cdr.detectChanges();
            }
        });
    }

    getStatusClass(status: number): string {
        switch (status) {
            case 2: return 'status-completed';
            case 1: return 'status-processing';
            default: return 'status-pending';
        }
    }

    getStatusText(status: number): string {
        switch (status) {
            case 0: return 'Pending';
            case 1: return 'Processing';
            case 2: return 'Completed';
            case 3: return 'Failed';
            case 4: return 'Refunded';
            default: return 'Unknown';
        }
    }
}
