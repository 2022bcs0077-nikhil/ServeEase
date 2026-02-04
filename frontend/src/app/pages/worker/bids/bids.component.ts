import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { SidebarComponent } from '../../../shared/sidebar/sidebar.component';
import { BidService, BidDto } from '../../../services/bid.service';

@Component({
    selector: 'app-bids', // worker bids
    standalone: true,
    imports: [CommonModule, RouterLink, SidebarComponent],
    templateUrl: './bids.component.html',
    styleUrl: './bids.component.scss'
})
export class BidsComponent implements OnInit {
    myBids: BidDto[] = [];
    isLoading = true;

    // Alias for template usage
    get bids(): BidDto[] { return this.myBids; }

    constructor(private cdr: ChangeDetectorRef, private bidService: BidService) { }

    ngOnInit(): void {
        this.loadMyBids();
    }

    private loadMyBids(): void {
        this.bidService.getWorkerBids().subscribe({
            next: (result) => {
                this.myBids = result.items || [];
                this.isLoading = false;
                this.cdr.detectChanges();
            },
            error: (err) => {
                console.error('Error loading bids:', err);
                this.isLoading = false;
                this.cdr.detectChanges();
            }
        });
    }

    withdrawBid(bidId: number): void {
        if (confirm('Are you sure you want to withdraw this bid?')) {
            this.bidService.withdrawBid(bidId).subscribe({
                next: () => {
                    this.loadMyBids();
                },
                error: (err) => console.error('Error withdrawing bid:', err)
            });
        }
    }

    getStatusClass(status: number): string {
        switch (status) {
            case 0: return 'status-pending';
            case 1: return 'status-accepted';
            case 2: return 'status-rejected';
            default: return '';
        }
    }

    getStatusText(status: number): string {
        switch (status) {
            case 0: return 'Pending';
            case 1: return 'Accepted';
            case 2: return 'Rejected';
            default: return 'Unknown';
        }
    }
}
