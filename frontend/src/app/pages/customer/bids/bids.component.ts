import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { SidebarComponent } from '../../../shared/sidebar/sidebar.component';
import { TaskService, TaskDto } from '../../../services/task.service';
import { BidService, BidDto } from '../../../services/bid.service';

@Component({
    selector: 'app-bids',
    standalone: true,
    imports: [CommonModule, RouterLink, SidebarComponent],
    templateUrl: './bids.component.html',
    styleUrl: './bids.component.scss'
})
export class BidsComponent implements OnInit {
    tasksWithBids: { task: TaskDto; bids: BidDto[] }[] = [];
    isLoading = true;

    constructor(
        private cdr: ChangeDetectorRef,
        private taskService: TaskService,
        private bidService: BidService
    ) { }

    ngOnInit(): void {
        this.loadTasksWithBids();
    }

    private loadTasksWithBids(): void {
        this.taskService.getCustomerTasks(0, 1, 20).subscribe({ // status 0 = Open
            next: (result) => {
                const openTasks = (result.items || []).filter(t => t.bidCount > 0);
                if (openTasks.length === 0) {
                    this.isLoading = false;
                    this.cdr.detectChanges();
                    return;
                }

                let loadedCount = 0;
                openTasks.forEach(task => {
                    this.bidService.getTaskBids(task.id).subscribe({
                        next: (bidsResult) => {
                            this.tasksWithBids.push({ task, bids: bidsResult.items || [] });
                            loadedCount++;
                            if (loadedCount === openTasks.length) {
                                this.isLoading = false;
                                this.cdr.detectChanges();
                            }
                        },
                        error: () => {
                            loadedCount++;
                            if (loadedCount === openTasks.length) {
                                this.isLoading = false;
                                this.cdr.detectChanges();
                            }
                        }
                    });
                });
            },
            error: (err) => {
                console.error('Error loading tasks:', err);
                this.isLoading = false;
                this.cdr.detectChanges();
            }
        });
    }

    acceptBid(bidId: number): void {
        this.bidService.acceptBid(bidId).subscribe({
            next: () => {
                this.loadTasksWithBids();
            },
            error: (err) => console.error('Error accepting bid:', err)
        });
    }
}
