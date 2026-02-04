import { Component, ChangeDetectorRef } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';

@Component({
    selector: 'app-login',
    standalone: true,
    imports: [RouterLink, FormsModule],
    templateUrl: './login.component.html',
    styleUrl: './login.component.scss'
})
export class LoginComponent {
    isLoginMode = true;

    // Login fields
    email = '';
    password = '';

    // Register fields
    firstName = '';
    lastName = '';
    phone = '';
    confirmPassword = '';
    userType = 1; // 1 = Customer, 2 = Worker (matching backend enum)

    isLoading = false;
    errorMessage = '';

    constructor(
        private authService: AuthService,
        private router: Router,
        private cdr: ChangeDetectorRef
    ) { }

    toggleMode(): void {
        this.isLoginMode = !this.isLoginMode;
        this.errorMessage = '';
        this.cdr.detectChanges();
    }

    onSubmit(): void {
        if (this.isLoading) return;

        this.isLoading = true;
        this.errorMessage = '';
        this.cdr.detectChanges();

        if (this.isLoginMode) {
            this.authService.login(this.email, this.password).subscribe({
                next: (response) => {
                    this.isLoading = false;
                    if (!response.success) {
                        this.errorMessage = response.message || 'Login failed.';
                    }
                    this.cdr.detectChanges();
                },
                error: (error) => {
                    this.isLoading = false;
                    this.errorMessage = error.error?.message || 'Login failed. Please check your credentials.';
                    this.cdr.detectChanges();
                }
            });
        } else {
            this.authService.register(
                this.firstName,
                this.lastName,
                this.email,
                this.password,
                this.confirmPassword,
                this.phone,
                this.userType
            ).subscribe({
                next: (response) => {
                    this.isLoading = false;
                    if (!response.success) {
                        this.errorMessage = response.message || 'Registration failed.';
                    }
                    this.cdr.detectChanges();
                },
                error: (error) => {
                    this.isLoading = false;
                    if (error.error?.errors) {
                        const errors = Object.values(error.error.errors).flat();
                        this.errorMessage = (errors as string[]).join(' ');
                    } else {
                        this.errorMessage = error.error?.message || 'Registration failed. Please try again.';
                    }
                    this.cdr.detectChanges();
                }
            });
        }
    }
}
