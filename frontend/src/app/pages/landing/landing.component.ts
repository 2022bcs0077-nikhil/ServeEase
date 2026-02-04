import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
    selector: 'app-landing',
    standalone: true,
    imports: [RouterLink],
    templateUrl: './landing.component.html',
    styleUrl: './landing.component.scss'
})
export class LandingComponent {
    services = [
        { icon: '🔧', title: 'Plumbing', description: 'Expert plumbing services for all your needs' },
        { icon: '⚡', title: 'Electrical', description: 'Safe and reliable electrical solutions' },
        { icon: '🧹', title: 'Cleaning', description: 'Professional home cleaning services' },
        { icon: '🎨', title: 'Painting', description: 'Transform your space with our painters' },
        { icon: '❄️', title: 'AC Repair', description: 'Quick and efficient AC maintenance' },
        { icon: '🛠️', title: 'Carpentry', description: 'Custom woodwork and repairs' }
    ];
}
