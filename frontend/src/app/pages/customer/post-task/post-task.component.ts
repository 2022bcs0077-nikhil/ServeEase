import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { SidebarComponent } from '../../../shared/sidebar/sidebar.component';
import { TaskService, CreateTaskDto } from '../../../services/task.service';
import { AdminService, ServiceCategoryDto } from '../../../services/admin.service';

@Component({
    selector: 'app-post-task',
    standalone: true,
    imports: [CommonModule, FormsModule, RouterLink, SidebarComponent],
    templateUrl: './post-task.component.html',
    styleUrl: './post-task.component.scss'
})
export class PostTaskComponent implements OnInit {
    categories: ServiceCategoryDto[] = [];
    task: CreateTaskDto = {
        title: '', description: '', category: 0, address: '', city: '', zipCode: '',
        latitude: 12.9716, longitude: 77.5946, estimatedBudget: undefined, preferredDate: undefined
    };
    isSubmitting = false;
    successMessage = '';
    errorMessage = '';

    constructor(
        private cdr: ChangeDetectorRef,
        private router: Router,
        private taskService: TaskService,
        private adminService: AdminService
    ) { }

    ngOnInit(): void {
        this.loadCategories();
    }

    private loadCategories(): void {
        this.adminService.getServiceCategories().subscribe({
            next: (categories) => {
                this.categories = categories.filter(c => c.isActive);
                this.cdr.detectChanges();
            },
            error: (err) => console.error('Error loading categories:', err)
        });
    }

    selectCategory(categoryId: number): void {
        this.task.category = categoryId;
    }

    onSubmit(): void {
        if (!this.task.title || !this.task.description || !this.task.category || !this.task.address 
            || !this.task.city || !this.task.zipCode) {
            this.errorMessage = 'Please fill all required fields (Title, Description, Category, Address, City, and Zip Code)';
            return;
        }

        this.isSubmitting = true;
        this.errorMessage = '';

        this.taskService.createTask(this.task).subscribe({
            next: () => {
                this.successMessage = 'Task posted successfully!';
                this.isSubmitting = false;
                this.cdr.detectChanges();
                setTimeout(() => this.router.navigate(['/customer/dashboard']), 1500);
            },
            error: (err) => {
                this.errorMessage = err.error?.message || 'Failed to post task. Please try again.';
                this.isSubmitting = false;
                this.cdr.detectChanges();
            }
        });
    }
}
