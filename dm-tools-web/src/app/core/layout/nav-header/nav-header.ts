import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  imports: [RouterLink, RouterLinkActive],
  selector: 'app-nav-header',
  styleUrl: './nav-header.css',
  templateUrl: './nav-header.html',
})
export class NavHeaderComponent {}
