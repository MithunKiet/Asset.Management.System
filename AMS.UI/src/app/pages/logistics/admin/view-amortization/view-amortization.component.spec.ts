import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ViewAmortizationComponent } from './view-amortization.component';

describe('ViewAmortizationComponent', () => {
  let component: ViewAmortizationComponent;
  let fixture: ComponentFixture<ViewAmortizationComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ViewAmortizationComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ViewAmortizationComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
