import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WarehouseInfrastructureComponent } from './warehouse-infrastructure.component';

describe('WarehouseInfrastructureComponent', () => {
  let component: WarehouseInfrastructureComponent;
  let fixture: ComponentFixture<WarehouseInfrastructureComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [WarehouseInfrastructureComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(WarehouseInfrastructureComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
