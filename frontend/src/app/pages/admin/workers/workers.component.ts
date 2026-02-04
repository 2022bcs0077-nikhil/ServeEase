import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { SidebarComponent } from '../../../shared/sidebar/sidebar.component';
import { AdminService, UserManagementDto } from '../../../services/admin.service';

@Component({
    selector: 'app-workers',
    standalone: true,
    imports: [CommonModule, RouterLink, SidebarComponent],
    templateUrl: './workers.component.html',
    styleUrl: './workers.component.scss'
})
export class WorkersComponent implements OnInit {
    workers: UserManagementDto[] = [];
    isLoading = true;

    constructor(private cdr: ChangeDetectorRef, private adminService: AdminService) { }

    ngOnInit(): void {
        this.loadWorkers();
    }

    private loadWorkers(): void {
        this.adminService.getUsers(1, 20, undefined, 'Worker').subscribe({
            next: (result) => {
                this.workers = result.items || [];
                this.isLoading = false;
                this.cdr.detectChanges();
            },
            error: (err) => {
                console.error('Error loading workers:', err);
                this.isLoading = false;
                this.cdr.detectChanges();
            }
        });
    }

    verifyWorker(workerId: number): void {
        if (confirm('Verify this worker?')) {
            this.adminService.verifyWorker(workerId).subscribe({
                next: () => {
                    this.loadWorkers();
                },
                error: (err) => console.error('Error verifying worker:', err)
            });
        }
    }

    // Alias for template usage
    approveWorker(workerId: number): void {
        // Since 'approve' might mean 'verify' or 'activate', let's stick to 'activate' for now
        // as seen in the template logic change (isActive check).
        // If the intent was verification, call verifyWorker. If activation, call activateUser
        // Re-reading logic: previously it was "Pending" -> "Approve". 
        // In UserManagementDto we have `isActive`. 
        // If `isActive` is false, we probably want to activate it.
        this.adminService.activateUser(workerId).subscribe({
            next: () => this.loadWorkers(),
            error: (err) => console.error('Error activating user:', err)
        });
    }

    suspendWorker(workerId: number): void {
        const reason = prompt('Enter reason for suspension:');
        if (reason) {
            this.adminService.suspendUser(workerId, reason).subscribe({
                next: () => {
                    this.loadWorkers();
                },
                error: (err) => console.error('Error suspending worker:', err)
            });
        }
    }

    getStatusClass(isActive: boolean): string {
        return isActive ? 'status-active' : 'status-inactive';
    }
}
