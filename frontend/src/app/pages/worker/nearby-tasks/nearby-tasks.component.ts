import { Component, OnInit, ChangeDetectorRef, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { SidebarComponent } from '../../../shared/sidebar/sidebar.component';
import { TaskService, TaskDto } from '../../../services/task.service';
import { BidService, CreateBidDto } from '../../../services/bid.service';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';

@Component({
    selector: 'app-nearby-tasks',
    standalone: true,
    imports: [CommonModule, FormsModule, RouterLink, SidebarComponent],
    templateUrl: './nearby-tasks.component.html',
    styleUrl: './nearby-tasks.component.scss'
})
export class NearbyTasksComponent implements OnInit, OnDestroy {
    tasks: TaskDto[] = [];
    isLoading = true;
    showBidModal = false;
    selectedTask: TaskDto | null = null;
    refreshInterval = 30000; // Auto-refresh every 30 seconds
    private destroy$ = new Subject<void>();

    // Bid form
    bidAmount: number = 0;
    estimatedHours: number = 1;
    proposal: string = '';
    isSubmitting = false;

    constructor(
        private cdr: ChangeDetectorRef,
        private taskService: TaskService,
        private bidService: BidService
    ) { }

    ngOnInit(): void {
        this.loadNearbyTasks();
        // Auto-refresh tasks every 30 seconds to show newly posted tasks
        setInterval(() => {
            this.loadNearbyTasks();
        }, this.refreshInterval);
    }

    ngOnDestroy(): void {
        this.destroy$.next();
        this.destroy$.complete();
    }

    private loadNearbyTasks(): void {
        // First try to load tasks by zipcode (simpler method)
        this.loadTasksByZipcode();
        
        // Alternatively, you can use geolocation-based tasks:
        // this.loadTasksByLocation();
    }

    private loadTasksByZipcode(): void {
        // Load tasks from worker's zipcode - shows all open tasks in their area
        this.taskService.getWorkerTasks(undefined, 1, 10)
            .pipe(takeUntil(this.destroy$))
            .subscribe({
                next: (result) => {
                    this.tasks = result.items || [];
                    this.isLoading = false;
                    this.cdr.detectChanges();
                },
                error: (err) => {
                    console.error('Error loading tasks by zipcode:', err);
                    this.isLoading = false;
                    this.cdr.detectChanges();
                }
            });
    }

    private loadTasksByLocation(): void {
        // Fallback: Use geolocation-based nearby tasks
        const lat = 12.9716;
        const lng = 77.5946;

        this.taskService.getNearbyTasks(lat, lng, 15)
            .pipe(takeUntil(this.destroy$))
            .subscribe({
                next: (result) => {
                    this.tasks = result.items || [];
                    this.isLoading = false;
                    this.cdr.detectChanges();
                },
                error: (err) => {
                    console.error('Error loading nearby tasks:', err);
                    this.isLoading = false;
                    this.cdr.detectChanges();
                }
            });
    }

    openBidModal(task: TaskDto): void {
        this.selectedTask = task;
        this.bidAmount = task.estimatedBudget || 0;
        this.showBidModal = true;
    }

    closeBidModal(): void {
        this.showBidModal = false;
        this.selectedTask = null;
        this.proposal = '';
        this.estimatedHours = 1;
    }

    submitBid(): void {
        if (!this.selectedTask) return;

        this.isSubmitting = true;
        const bid: CreateBidDto = {
            taskId: this.selectedTask.id,
            amount: this.bidAmount,
            estimatedHours: this.estimatedHours,
            proposal: this.proposal
        };

        this.bidService.createBid(bid)
            .pipe(takeUntil(this.destroy$))
            .subscribe({
                next: () => {
                    this.isSubmitting = false;
                    this.closeBidModal();
                    this.loadNearbyTasks(); // Refresh to update bid counts or statuses
                    alert('✅ Bid placed successfully! Customer will review and select from available bids.');
                },
                error: (err) => {
                    console.error('Error placing bid:', err);
                    const errorMessage = err.error?.message || err.error?.data?.message || 'Failed to place bid. Please try again.';
                    this.isSubmitting = false;
                    alert(`❌ ${errorMessage}`);
                }
            });
    }
}
