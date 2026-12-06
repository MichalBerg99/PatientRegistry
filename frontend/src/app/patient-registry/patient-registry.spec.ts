import { ComponentFixture, TestBed } from '@angular/core/testing';
import { PatientRegistry } from './patient-registry';

describe('PatientRegistry', () => {
  let component: PatientRegistry;
  let fixture: ComponentFixture<PatientRegistry>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PatientRegistry],
    }).compileComponents();

    fixture = TestBed.createComponent(PatientRegistry);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
