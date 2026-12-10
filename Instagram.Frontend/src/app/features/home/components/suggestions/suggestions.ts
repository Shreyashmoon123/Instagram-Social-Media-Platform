import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-suggestions',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './suggestions.html',
  styleUrl: './suggestions.scss'
})
export class Suggestions {
  suggestions = [
    { userName: 'sarah_lee', image: 'https://i.pravatar.cc/150?img=32' },
    { userName: 'alex_dev', image: 'https://i.pravatar.cc/150?img=11' },
    { userName: 'travel_world', image: 'https://i.pravatar.cc/150?img=44' },
    { userName: 'emma_rose', image: 'https://i.pravatar.cc/150?img=47' },
    { userName: 'mike_99', image: 'https://i.pravatar.cc/150?img=15' }
  ];
}