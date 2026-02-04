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
        this.taskService.getWorkerTasks(undefined, 1, 100).subscribe({
            next: (result) => {
                // Find task that is Assigned (1) or InProgress (2)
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

    updateStatus(status: number): void {
        if (!this.activeTask) return;
        this.taskService.updateTaskStatus(this.activeTask.id, status).subscribe({
            next: (updated) => {
                this.activeTask = updated;
                this.cdr.detectChanges();
            },
            error: (err) => console.error('Error updating task status:', err)
        });
    }

    startTask(): void {
        this.updateStatus(2);
    }

    completeTask(): void {
        if (!this.activeTask) return;
        this.taskService.updateTaskStatus(this.activeTask.id, 3).subscribe({ // 3 = Completed
            next: (updated) => {
                this.activeTask = updated;
                this.cdr.detectChanges();
                // Maybe navigate to dashboard or show success message
            },
            error: (err) => console.error('Error completing task:', err)
        });
    }

    getStatusText(status: number): string {
        switch (status) {
            case 1: return 'Assigned (Pending Start)';
            case 2: return 'In Progress';
            default: return 'Unknown';
        }
    }
}
