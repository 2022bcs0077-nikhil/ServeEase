import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { SidebarComponent } from '../../shared/sidebar/sidebar.component';
import { AdminService, DashboardStatsDto } from '../../services/admin.service';

@Component({
    selector: 'app-admin-dashboard',
    standalone: true,
    imports: [CommonModule, RouterLink, SidebarComponent],
    templateUrl: './admin-dashboard.component.html',
    styleUrl: './admin-dashboard.component.scss'
})
export class AdminDashboardComponent implements OnInit {
    stats: DashboardStatsDto | null = null;
    recentUsers: any[] = []; // Using any to simplify or UserManagementDto if imported
    isLoading = true;

    constructor(private cdr: ChangeDetectorRef, private adminService: AdminService) { }

    ngOnInit(): void {
        this.loadStats();
        this.loadRecentUsers();
    }

    private loadStats(): void {
        this.adminService.getDashboardStats().subscribe({
            next: (data) => {
                this.stats = data;
                this.cdr.detectChanges();
            },
            error: (err) => console.error('Error loading admin stats:', err)
        });
    }

    private loadRecentUsers(): void {
        this.adminService.getUsers(1, 5).subscribe({
            next: (result) => {
                this.recentUsers = result.items || [];
                this.isLoading = false;
                this.cdr.detectChanges();
            },
            error: (err) => {
                console.error('Error loading users:', err);
                this.isLoading = false;
                this.cdr.detectChanges();
            }
        });
    }

    getRoleClass(role: number): string {
        switch (role) {
            case 0: return 'role-admin';
            case 1: return 'role-customer';
            case 2: return 'role-worker';
            default: return '';
        }
    }

    getStatusClass(isActive: boolean): string {
        return isActive ? 'status-active' : 'status-inactive';
    }
}
