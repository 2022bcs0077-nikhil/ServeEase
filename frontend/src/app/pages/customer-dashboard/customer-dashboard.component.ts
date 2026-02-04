import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { SidebarComponent } from '../../shared/sidebar/sidebar.component';
import { TaskService, TaskDto } from '../../services/task.service';

@Component({
    selector: 'app-customer-dashboard',
    standalone: true,
    imports: [CommonModule, RouterLink, SidebarComponent],
    templateUrl: './customer-dashboard.component.html',
    styleUrl: './customer-dashboard.component.scss'
})
export class CustomerDashboardComponent implements OnInit {
    userName = '';
    stats = { activeTasks: 0, completedTasks: 0, pendingBids: 0, totalSpent: 0 };
    recentTasks: TaskDto[] = [];
    isLoading = true;

    constructor(private cdr: ChangeDetectorRef, private taskService: TaskService) { }

    ngOnInit(): void {
        this.userName = localStorage.getItem('userName') || 'Customer';
        this.loadDashboardData();
    }

    private loadDashboardData(): void {
        this.taskService.getCustomerTasks(undefined, 1, 10).subscribe({
            next: (result) => {
                const tasks = result.items || [];
                this.recentTasks = tasks.slice(0, 5);
                this.stats.activeTasks = tasks.filter(t => t.status === 1 || t.status === 2).length; // Assigned or InProgress
                this.stats.completedTasks = tasks.filter(t => t.status === 3).length; // Completed
                this.stats.pendingBids = tasks.filter(t => t.status === 0 && t.bidCount > 0).length; // Open with bids
                this.stats.totalSpent = tasks.reduce((sum, t) => sum + (t.finalPrice || 0), 0);
                this.isLoading = false;
                this.cdr.detectChanges();
            },
            error: (err) => {
                console.error('Error loading tasks:', err);
                this.isLoading = false;
                this.cdr.detectChanges();
            }
        });
    }

    getStatusClass(status: number): string {
        switch (status) {
            case 0: return 'status-open';
            case 1: return 'status-assigned';
            case 2: return 'status-progress';
            case 3: return 'status-completed';
            default: return '';
        }
    }

    getStatusText(status: number): string {
        switch (status) {
            case 0: return 'Open';
            case 1: return 'Assigned';
            case 2: return 'In Progress';
            case 3: return 'Completed';
            case 4: return 'Cancelled';
            default: return 'Unknown';
        }
    }
}
