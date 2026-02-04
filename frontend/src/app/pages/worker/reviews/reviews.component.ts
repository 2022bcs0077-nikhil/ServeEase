import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { SidebarComponent } from '../../../shared/sidebar/sidebar.component';
import { ReviewService, ReviewDto } from '../../../services/review.service';

@Component({
    selector: 'app-reviews',
    standalone: true,
    imports: [CommonModule, RouterLink, SidebarComponent],
    templateUrl: './reviews.component.html',
    styleUrl: './reviews.component.scss'
})
export class ReviewsComponent implements OnInit {
    reviews: ReviewDto[] = [];
    isLoading = true;
    averageRating = 0.0;
    totalReviews = 0;

    constructor(private cdr: ChangeDetectorRef, private reviewService: ReviewService) { }

    ngOnInit(): void {
        this.loadReviews();
    }

    private loadReviews(): void {
        const userId = Number(localStorage.getItem('userId') || 0);
        if (!userId) {
            this.isLoading = false;
            return;
        }

        this.reviewService.getWorkerReviews(userId).subscribe({
            next: (result) => {
                this.reviews = result.items || [];
                // Calculate simple average for display if summary endpoint not used here
                if (this.reviews.length > 0) {
                    const sum = this.reviews.reduce((acc, r) => acc + r.rating, 0);
                    this.averageRating = sum / this.reviews.length;
                    this.totalReviews = this.reviews.length;
                }
                this.isLoading = false;
                this.cdr.detectChanges();
            },
            error: (err) => {
                console.error('Error loading reviews:', err);
                this.isLoading = false;
                this.cdr.detectChanges();
            }
        });
    }

    getStars(rating: number): number[] {
        return Array(Math.round(rating)).fill(0);
    }
}
