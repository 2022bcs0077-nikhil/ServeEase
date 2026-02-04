import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';

export interface LoginRequest {
    Email: string;
    Password: string;
}

export interface RegisterRequest {
    FirstName: string;
    LastName: string;
    Email: string;
    Password: string;
    ConfirmPassword: string;
    Phone: string;
    Address?: string;
    City?: string;
    ZipCode?: string;
    Latitude?: number;
    Longitude?: number;
    Role: number; // 1 = Customer, 2 = Worker, 3 = Admin
}

export interface AuthData {
    userId: number;
    email: string;
    fullName: string;
    role: number | string; // Can be number or string from backend
    token: string;
    refreshToken: string;
    tokenExpiry: string;
    workerProfileId?: number;
}

// Wrapper response from backend
export interface ApiResponse<T> {
    success: boolean;
    message: string;
    data: T;
    errors?: string[];
}

@Injectable({
    providedIn: 'root'
})
export class AuthService {
    private readonly API_URL = 'http://localhost:5184/api/auth';
    private readonly TOKEN_KEY = 'auth_token';
    private readonly ROLE_KEY = 'user_role';
    private readonly USER_ID_KEY = 'user_id';
    private readonly USER_NAME_KEY = 'user_name';

    constructor(
        private http: HttpClient,
        private router: Router
    ) { }

    login(email: string, password: string): Observable<ApiResponse<AuthData>> {
        const body: LoginRequest = { Email: email, Password: password };
        return this.http.post<ApiResponse<AuthData>>(`${this.API_URL}/login`, body).pipe(
            tap(response => {
                console.log('Login response:', response); // Debug log
                if (response.success && response.data) {
                    this.storeAuthData(response.data);
                    this.redirectBasedOnRole(response.data.role);
                }
            })
        );
    }

    register(
        firstName: string,
        lastName: string,
        email: string,
        password: string,
        confirmPassword: string,
        phone: string,
        role: number
    ): Observable<ApiResponse<AuthData>> {
        const body: RegisterRequest = {
            FirstName: firstName,
            LastName: lastName,
            Email: email,
            Password: password,
            ConfirmPassword: confirmPassword,
            Phone: phone,
            Role: role
        };
        return this.http.post<ApiResponse<AuthData>>(`${this.API_URL}/register`, body).pipe(
            tap(response => {
                console.log('Register response:', response); // Debug log
                if (response.success && response.data) {
                    this.storeAuthData(response.data);
                    this.redirectBasedOnRole(response.data.role);
                }
            })
        );
    }

    private storeAuthData(data: AuthData): void {
        localStorage.setItem(this.TOKEN_KEY, data.token);
        localStorage.setItem(this.ROLE_KEY, this.getRoleName(data.role));
        localStorage.setItem(this.USER_ID_KEY, data.userId.toString());
        localStorage.setItem(this.USER_NAME_KEY, data.fullName);
    }

    private getRoleName(role: number | string): string {
        // Handle both number and string roles
        if (typeof role === 'string') {
            return role; // Already a string like "Customer", "Worker", "Admin"
        }
        switch (role) {
            case 1: return 'Customer';
            case 2: return 'Worker';
            case 3: return 'Admin';
            default: return 'Customer';
        }
    }

    private redirectBasedOnRole(role: number | string): void {
        console.log('Redirecting based on role:', role, typeof role); // Debug log

        // Normalize role to string for comparison
        const roleStr = typeof role === 'string' ? role.toLowerCase() : '';
        const roleNum = typeof role === 'number' ? role : parseInt(role as string, 10);

        // Check string role names (case insensitive)
        if (roleStr === 'customer' || roleNum === 1) {
            this.router.navigate(['/customer/dashboard']);
        } else if (roleStr === 'worker' || roleNum === 2) {
            this.router.navigate(['/worker/dashboard']);
        } else if (roleStr === 'admin' || roleNum === 3) {
            this.router.navigate(['/admin/dashboard']);
        } else {
            console.log('Unknown role, redirecting to home');
            this.router.navigate(['/']);
        }
    }

    logout(): void {
        localStorage.removeItem(this.TOKEN_KEY);
        localStorage.removeItem(this.ROLE_KEY);
        localStorage.removeItem(this.USER_ID_KEY);
        localStorage.removeItem(this.USER_NAME_KEY);
        this.router.navigate(['/login']);
    }

    getToken(): string | null {
        return localStorage.getItem(this.TOKEN_KEY);
    }

    getRole(): string | null {
        return localStorage.getItem(this.ROLE_KEY);
    }

    getUserId(): number | null {
        const id = localStorage.getItem(this.USER_ID_KEY);
        return id ? parseInt(id, 10) : null;
    }

    getUserName(): string | null {
        return localStorage.getItem(this.USER_NAME_KEY);
    }

    isLoggedIn(): boolean {
        return !!this.getToken();
    }
}
