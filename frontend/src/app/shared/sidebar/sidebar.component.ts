import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive, Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

interface NavItem {
    label: string;
    route: string;
    icon: string;
}

@Component({
    selector: 'app-sidebar',
    standalone: true,
    imports: [CommonModule, RouterLink, RouterLinkActive],
    templateUrl: './sidebar.component.html',
    styleUrl: './sidebar.component.scss'
})
export class SidebarComponent implements OnInit {
    userName: string = '';
    userRole: string = '';
    navItems: NavItem[] = [];

    constructor(
        private authService: AuthService,
        private router: Router,
        private cdr: ChangeDetectorRef
    ) { }

    ngOnInit(): void {
        this.userName = this.authService.getUserName() || 'User';
        this.userRole = this.authService.getRole() || '';
        this.setNavItems();
        this.cdr.detectChanges();
    }

    private setNavItems(): void {
        switch (this.userRole) {
            case 'Customer':
                this.navItems = [
                    { label: 'Dashboard', route: '/customer/dashboard', icon: '📊' },
                    { label: 'Post Task', route: '/customer/post-task', icon: '➕' },
                    { label: 'View Bids', route: '/customer/bids', icon: '📋' },
                    { label: 'Active Task', route: '/customer/active-task', icon: '⚡' },
                    { label: 'Payments', route: '/customer/payments', icon: '💳' },
                    { label: 'Complaints', route: '/customer/complaints', icon: '📝' }
                ];
                break;
            case 'Worker':
                this.navItems = [
                    { label: 'Dashboard', route: '/worker/dashboard', icon: '📊' },
                    { label: 'Nearby Tasks', route: '/worker/nearby-tasks', icon: '📍' },
                    { label: 'My Bids', route: '/worker/bids', icon: '🎯' },
                    { label: 'Active Task', route: '/worker/active-task', icon: '⚡' },
                    { label: 'Reviews', route: '/worker/reviews', icon: '⭐' }
                ];
                break;
            case 'Admin':
                this.navItems = [
                    { label: 'Dashboard', route: '/admin/dashboard', icon: '📊' },
                    { label: 'Workers', route: '/admin/workers', icon: '👷' },
                    { label: 'Tasks', route: '/admin/tasks', icon: '📋' },
                    { label: 'Complaints', route: '/admin/complaints', icon: '⚠️' }
                ];
                break;
        }
    }

    logout(): void {
        this.authService.logout();
    }

    getRoleBadgeClass(): string {
        switch (this.userRole) {
            case 'Admin': return 'badge-admin';
            case 'Worker': return 'badge-worker';
            default: return 'badge-customer';
        }
    }
}
