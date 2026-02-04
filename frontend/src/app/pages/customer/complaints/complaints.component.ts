import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { SidebarComponent } from '../../../shared/sidebar/sidebar.component';
import { ComplaintService, ComplaintDto, CreateComplaintDto } from '../../../services/complaint.service';
import { TaskService, TaskDto } from '../../../services/task.service';

@Component({
    selector: 'app-complaints',
    standalone: true,
    imports: [CommonModule, FormsModule, RouterLink, SidebarComponent],
    templateUrl: './complaints.component.html',
    styleUrl: './complaints.component.scss'
})
export class ComplaintsComponent implements OnInit {
    complaints: ComplaintDto[] = [];
    completedTasks: TaskDto[] = [];
    isLoading = true;
    showForm = false;
    newComplaint: CreateComplaintDto = { taskId: 0, againstId: 0, subject: '', description: '' };

    constructor(
        private cdr: ChangeDetectorRef,
        private complaintService: ComplaintService,
        private taskService: TaskService
    ) { }

    ngOnInit(): void {
        this.loadData();
    }

    private loadData(): void {
        this.complaintService.getMyComplaints().subscribe({
            next: (result) => {
                this.complaints = result.items || [];
                this.isLoading = false;
                this.cdr.detectChanges();
            },
            error: (err) => {
                console.error('Error loading complaints:', err);
                this.isLoading = false;
                this.cdr.detectChanges();
            }
        });

        // Load completed tasks for filing new complaints
        this.taskService.getCustomerTasks(3, 1, 20).subscribe({ // status 3 = Completed
            next: (result) => {
                this.completedTasks = result.items || [];
                this.cdr.detectChanges();
            }
        });
    }

    onTaskChange(): void {
        const task = this.completedTasks.find(t => t.id === this.newComplaint.taskId);
        if (task && task.assignedWorkerId) {
            this.newComplaint.againstId = task.assignedWorkerId;
        }
    }

    submitComplaint(): void {
        if (!this.newComplaint.taskId || !this.newComplaint.subject || !this.newComplaint.description) return;

        this.complaintService.createComplaint(this.newComplaint).subscribe({
            next: () => {
                this.showForm = false;
                this.newComplaint = { taskId: 0, againstId: 0, subject: '', description: '' };
                this.loadData();
            },
            error: (err) => console.error('Error submitting complaint:', err)
        });
    }

    getStatusClass(status: number): string {
        return status === 1 ? 'status-resolved' : 'status-open';
    }

    getStatusText(status: number): string {
        return status === 1 ? 'Resolved' : 'Open';
    }
}
