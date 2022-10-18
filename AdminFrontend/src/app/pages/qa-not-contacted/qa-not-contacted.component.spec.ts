import { ComponentFixture, TestBed } from '@angular/core/testing';

import { QaNotContactedComponent } from './qa-not-contacted.component';

describe('QaNotContactedComponent', () => {
  let component: QaNotContactedComponent;
  let fixture: ComponentFixture<QaNotContactedComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ QaNotContactedComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(QaNotContactedComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
