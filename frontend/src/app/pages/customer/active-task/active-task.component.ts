import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { SidebarComponent } from '../../../shared/sidebar/sidebar.component';
import { TaskService, TaskDto } from '../../../services/task.service';

@Component({
    selector: 'app-active-task',
    standalone: true,
    imports: [CommonModule, RouterLink, SidebarComponent],
    templateUrl: './active-task.component.html',
    styleUrl: './active-task.component.scss'
})
export class ActiveTaskComponent implements OnInit {
    activeTask: TaskDto | null = null;
    isLoading = true;

    constructor(private cdr: ChangeDetectorRef, private taskService: TaskService) { }

    ngOnInit(): void {
        this.loadActiveTask();
    }

    private loadActiveTask(): void {
        // Get tasks with status Assigned (1) or InProgress (2)
        this.taskService.getCustomerTasks(undefined, 1, 10).subscribe({
            next: (result) => {
                const tasks = result.items || [];
                this.activeTask = tasks.find(t => t.status === 1 || t.status === 2) || null;
                this.isLoading = false;
                this.cdr.detectChanges();
            },
            error: (err) => {
                console.error('Error loading active task:', err);
                this.isLoading = false;
                this.cdr.detectChanges();
            }
        });
    }

    getStatusText(status: number): string {
        switch (status) {
            case 1: return 'Assigned';
            case 2: return 'In Progress';
            default: return 'Unknown';
        }
    }

    completeTask(): void {
        if (!this.activeTask) return;

        // Assuming status 3 is Completed. Update if enum differs.
        this.taskService.updateTaskStatus(this.activeTask.id, 3).subscribe({
            next: () => {
                // Navigate to payments or refresh
                this.loadActiveTask();
            },
            error: (err) => console.error('Error completing task:', err)
        });
    }
}
