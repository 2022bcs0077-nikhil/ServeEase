import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { SidebarComponent } from '../../../shared/sidebar/sidebar.component';
import { TaskService, TaskDto } from '../../../services/task.service';

@Component({
    selector: 'app-tasks', // admin tasks
    standalone: true,
    imports: [CommonModule, RouterLink, SidebarComponent],
    templateUrl: './tasks.component.html',
    styleUrl: './tasks.component.scss'
})
export class TasksComponent implements OnInit {
    tasks: TaskDto[] = [];
    isLoading = true;

    constructor(private cdr: ChangeDetectorRef, private taskService: TaskService) { }

    ngOnInit(): void {
        this.loadTasks();
    }

    private loadTasks(): void {
        // Search with no filters to get all tasks
        this.taskService.searchTasks(undefined, undefined, 1, 50).subscribe({
            next: (result) => {
                this.tasks = result.items || [];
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
