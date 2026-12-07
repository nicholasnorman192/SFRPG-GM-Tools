import { Component, inject, OnInit } from '@angular/core';
import { AliensService } from '../core/layout/nav-header/Services/AliensService';

@Component({
  imports: [],
  selector: 'app-aliens',
  styleUrl: './aliens.css',
  templateUrl: './aliens.html',
})
export class AliensComponent implements OnInit {
  aliensService = inject(AliensService);
 
  ngOnInit(): void {
    this.aliensService.getAliens();
  }
}
