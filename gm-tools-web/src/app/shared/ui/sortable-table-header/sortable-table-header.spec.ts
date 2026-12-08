import { ComponentFixture, TestBed } from '@angular/core/testing';
import { SortableTableHeaderComponent } from './sortable-table-header';

describe('SortableTableHeader', () => {
  let component: SortableTableHeaderComponent;
  let fixture: ComponentFixture<SortableTableHeaderComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SortableTableHeaderComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(SortableTableHeaderComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
