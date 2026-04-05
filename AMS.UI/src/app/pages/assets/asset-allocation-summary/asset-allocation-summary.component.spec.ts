import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AssetAllocationSummaryComponent } from './asset-allocation-summary.component';

describe('AssetAllocationSummaryComponent', () => {
  let component: AssetAllocationSummaryComponent;
  let fixture: ComponentFixture<AssetAllocationSummaryComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AssetAllocationSummaryComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AssetAllocationSummaryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
