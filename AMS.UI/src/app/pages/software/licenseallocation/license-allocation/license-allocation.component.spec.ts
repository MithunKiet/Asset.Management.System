import { ComponentFixture, TestBed } from '@angular/core/testing';

import { LicenseAllocationComponent } from './license-allocation.component';

describe('LicenseAllocationComponent', () => {
  let component: LicenseAllocationComponent;
  let fixture: ComponentFixture<LicenseAllocationComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LicenseAllocationComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(LicenseAllocationComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
