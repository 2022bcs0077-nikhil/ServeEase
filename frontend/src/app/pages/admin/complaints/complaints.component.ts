import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { SidebarComponent } from '../../../shared/sidebar/sidebar.component';
import { ComplaintService, ComplaintDto } from '../../../services/complaint.service';

@Component({
    selector: 'app-complaints', // admin complaints
    standalone: true,
    imports: [CommonModule, FormsModule, RouterLink, SidebarComponent],
    templateUrl: './complaints.component.html',
    styleUrl: './complaints.component.scss'
})
export class ComplaintsComponent implements OnInit {
    complaints: ComplaintDto[] = [];
    isLoading = true;
    selectedComplaint: ComplaintDto | null = null;
    resolutionText: string = '';
    showModal = false;

    // Alias for template usage
    get responseText(): string { return this.resolutionText; }
    set responseText(val: string) { this.resolutionText = val; }

    constructor(private cdr: ChangeDetectorRef, private complaintService: ComplaintService) { }

    ngOnInit(): void {
        this.loadComplaints();
    }

    private loadComplaints(): void {
        this.complaintService.getAllComplaints().subscribe({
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
    }

    viewComplaint(complaint: ComplaintDto): void {
        this.selectedComplaint = complaint;
        this.resolutionText = '';
        this.showModal = true;
    }

    // Alias for template usage
    openComplaint(complaint: ComplaintDto): void {
        this.viewComplaint(complaint);
    }

    closeModal(): void {
        this.showModal = false;
        this.selectedComplaint = null;
    }

    // Alias for template usage
    closeComplaint(): void {
        this.closeModal();
    }

    resolveComplaint(): void {
        if (!this.selectedComplaint || !this.resolutionText) return;

        this.complaintService.resolveComplaint({
            complaintId: this.selectedComplaint.id,
            resolution: this.resolutionText
        }).subscribe({
            next: () => {
                this.closeModal();
                this.loadComplaints();
            },
            error: (err) => console.error('Error resolving complaint:', err)
        });
    }

    getStatusClass(status: number): string {
        return status === 1 ? 'status-resolved' : 'status-open';
    }

    getStatusText(status: number): string {
        return status === 1 ? 'Resolved' : 'Open';
    }
}
