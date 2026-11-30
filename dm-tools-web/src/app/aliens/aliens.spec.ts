import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AliensComponent } from './aliens';

describe('Aliens', () => {
  let component: AliensComponent;
  let fixture: ComponentFixture<AliensComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AliensComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(AliensComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
