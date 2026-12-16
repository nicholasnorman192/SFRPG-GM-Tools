import { Component, input, model } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  // eslint-disable-next-line @angular-eslint/component-selector
  selector: 'th[app-sortable-table-header]',
  host: { class: 'sortable-table-header' },
  styleUrl: './sortable-table-header.css',
  templateUrl: './sortable-table-header.html',
})
export class SortableTableHeaderComponent {
  title = input<string | null>(null);
  value = model<string | null>(null);
}
