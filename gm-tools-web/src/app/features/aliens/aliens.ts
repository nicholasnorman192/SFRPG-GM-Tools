import { Component, inject } from '@angular/core';
import { AliensService } from '@features/aliens/aliens-service';
import { SortableTableHeaderComponent } from '@shared/ui/sortable-table-header/sortable-table-header';

@Component({
  imports: [SortableTableHeaderComponent],
  selector: 'app-aliens',
  styleUrl: './aliens.css',
  templateUrl: './aliens.html',
})
export class AliensComponent {
  alienService = inject(AliensService);

  aliens = this.alienService.aliens;
  loading = this.alienService.loading;
  error = this.alienService.error;
}
