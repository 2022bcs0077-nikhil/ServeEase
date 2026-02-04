import { Routes } from '@angular/router';
import { authGuard } from './guards/auth.guard';

export const routes: Routes = [
    // Public routes
    {
        path: '',
        loadComponent: () => import('./pages/landing/landing.component').then(m => m.LandingComponent)
    },
    {
        path: 'login',
        loadComponent: () => import('./pages/login/login.component').then(m => m.LoginComponent)
    },

    // Customer routes
    {
        path: 'customer/dashboard',
        loadComponent: () => import('./pages/customer-dashboard/customer-dashboard.component').then(m => m.CustomerDashboardComponent),
        canActivate: [authGuard]
    },
    {
        path: 'customer/post-task',
        loadComponent: () => import('./pages/customer/post-task/post-task.component').then(m => m.PostTaskComponent),
        canActivate: [authGuard]
    },
    {
        path: 'customer/bids',
        loadComponent: () => import('./pages/customer/bids/bids.component').then(m => m.BidsComponent),
        canActivate: [authGuard]
    },
    {
        path: 'customer/active-task',
        loadComponent: () => import('./pages/customer/active-task/active-task.component').then(m => m.ActiveTaskComponent),
        canActivate: [authGuard]
    },
    {
        path: 'customer/payments',
        loadComponent: () => import('./pages/customer/payments/payments.component').then(m => m.PaymentsComponent),
        canActivate: [authGuard]
    },
    {
        path: 'customer/complaints',
        loadComponent: () => import('./pages/customer/complaints/complaints.component').then(m => m.ComplaintsComponent),
        canActivate: [authGuard]
    },

    // Worker routes
    {
        path: 'worker/dashboard',
        loadComponent: () => import('./pages/worker-dashboard/worker-dashboard.component').then(m => m.WorkerDashboardComponent),
        canActivate: [authGuard]
    },
    {
        path: 'worker/nearby-tasks',
        loadComponent: () => import('./pages/worker/nearby-tasks/nearby-tasks.component').then(m => m.NearbyTasksComponent),
        canActivate: [authGuard]
    },
    {
        path: 'worker/bids',
        loadComponent: () => import('./pages/worker/bids/bids.component').then(m => m.BidsComponent),
        canActivate: [authGuard]
    },
    {
        path: 'worker/active-task',
        loadComponent: () => import('./pages/worker/active-task/active-task.component').then(m => m.ActiveTaskComponent),
        canActivate: [authGuard]
    },
    {
        path: 'worker/reviews',
        loadComponent: () => import('./pages/worker/reviews/reviews.component').then(m => m.ReviewsComponent),
        canActivate: [authGuard]
    },

    // Admin routes
    {
        path: 'admin/dashboard',
        loadComponent: () => import('./pages/admin-dashboard/admin-dashboard.component').then(m => m.AdminDashboardComponent),
        canActivate: [authGuard]
    },
    {
        path: 'admin/workers',
        loadComponent: () => import('./pages/admin/workers/workers.component').then(m => m.WorkersComponent),
        canActivate: [authGuard]
    },
    {
        path: 'admin/tasks',
        loadComponent: () => import('./pages/admin/tasks/tasks.component').then(m => m.TasksComponent),
        canActivate: [authGuard]
    },
    {
        path: 'admin/complaints',
        loadComponent: () => import('./pages/admin/complaints/complaints.component').then(m => m.ComplaintsComponent),
        canActivate: [authGuard]
    },

    // Wildcard - must be last
    {
        path: '**',
        redirectTo: ''
    }
];
