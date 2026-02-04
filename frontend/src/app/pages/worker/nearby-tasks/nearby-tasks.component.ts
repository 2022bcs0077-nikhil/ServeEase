import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { SidebarComponent } from '../../../shared/sidebar/sidebar.component';
import { TaskService, TaskDto } from '../../../services/task.service';
import { BidService, CreateBidDto } from '../../../services/bid.service';

@Component({
    selector: 'app-nearby-tasks',
    standalone: true,
    imports: [CommonModule, FormsModule, RouterLink, SidebarComponent],
    templateUrl: './nearby-tasks.component.html',
    styleUrl: './nearby-tasks.component.scss'
})
export class NearbyTasksComponent implements OnInit {
    tasks: TaskDto[] = [];
    isLoading = true;
    showBidModal = false;
    selectedTask: TaskDto | null = null;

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
    }

    private loadNearbyTasks(): void {
        // Hardcoded for demo - usually get from geolocation API
        const lat = 12.9716;
        const lng = 77.5946;

        this.taskService.getNearbyTasks(lat, lng, 15).subscribe({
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

        this.bidService.createBid(bid).subscribe({
            next: () => {
                this.isSubmitting = false;
                this.closeBidModal();
                this.loadNearbyTasks(); // Refresh to update bid counts or statuses
                alert('Bid placed successfully!');
            },
            error: (err) => {
                console.error('Error placing bid:', err);
                this.isSubmitting = false;
                alert('Failed to place bid. Please try again.');
            }
        });
    }
}
