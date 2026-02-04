import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { SidebarComponent } from '../../shared/sidebar/sidebar.component';
import { TaskService, TaskDto } from '../../services/task.service';
import { PaymentService } from '../../services/payment.service';
import { ReviewService } from '../../services/review.service';

@Component({
    selector: 'app-worker-dashboard',
    standalone: true,
    imports: [CommonModule, RouterLink, SidebarComponent],
    templateUrl: './worker-dashboard.component.html',
    styleUrl: './worker-dashboard.component.scss'
})
export class WorkerDashboardComponent implements OnInit {
    userName = '';
    stats = { completedTasks: 0, activeBids: 0, activeTasks: 0, pendingBids: 0, earnings: 0, avgRating: 0, rating: 0 };
    recentTasks: TaskDto[] = [];
    pendingJobs: TaskDto[] = [];
    isLoading = true;

    constructor(
        private cdr: ChangeDetectorRef,
        private taskService: TaskService,
        private paymentService: PaymentService,
        private reviewService: ReviewService
    ) { }

    ngOnInit(): void {
        this.userName = localStorage.getItem('userName') || 'Worker';
        this.loadDashboardData();
    }

    private loadDashboardData(): void {
        // Get assigned/completed tasks for stats
        this.taskService.getWorkerTasks(undefined, 1, 100).subscribe({
            next: (result) => {
                const tasks = result.items || [];
                this.recentTasks = tasks.slice(0, 5);
                this.stats.completedTasks = tasks.filter(t => t.status === 3).length; // Completed
                this.stats.activeTasks = tasks.filter(t => t.status === 1 || t.status === 2).length; // Assigned or InProgress

                // Load pending jobs (nearby tasks?) logic
                // For dashboard, showing some nearby tasks
                this.loadNearbyTasks();

                this.paymentService.getWorkerPaymentSummary().subscribe({
                    next: (summary) => {
                        this.stats.earnings = summary.totalEarnings;
                        this.cdr.detectChanges();
                    },
                    error: () => {
                        this.stats.earnings = 0;
                        this.cdr.detectChanges();
                    }
                });

                // Get active bids? Need a service method or mock
                this.stats.activeBids = 0;
                this.stats.pendingBids = 0; // Need logic or service

                this.isLoading = false;
                this.cdr.detectChanges();
            },
            error: (err) => {
                console.error('Error loading worker tasks:', err);
                this.isLoading = false;
                this.cdr.detectChanges();
            }
        });

        // Get rating
        const userId = Number(localStorage.getItem('userId') || 0);
        if (userId) {
            this.reviewService.getWorkerReviewSummary(userId).subscribe({
                next: (summary) => {
                    this.stats.avgRating = summary.averageRating;
                    this.stats.rating = summary.averageRating; // for template usage
                    this.cdr.detectChanges();
                }
            });
        }
    }

    private loadNearbyTasks(): void {
        // Hardcoded lat/long for now, or get from user profile
        this.taskService.getNearbyTasks(12.9716, 77.5946).subscribe({
            next: (result) => {
                this.pendingJobs = result.items ? result.items.slice(0, 3) : [];
                this.cdr.detectChanges();
            },
            error: (err) => console.error(err)
        });
    }

    getStatusClass(status: number): string {
        switch (status) {
            case 1: return 'status-assigned';
            case 2: return 'status-progress';
            case 3: return 'status-completed';
            default: return '';
        }
    }

    getStatusText(status: number): string {
        switch (status) {
            case 1: return 'Assigned';
            case 2: return 'In Progress';
            case 3: return 'Completed';
            case 4: return 'Cancelled';
            default: return 'Unknown';
        }
    }
}
