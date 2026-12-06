import { Component, inject, OnInit, signal } from '@angular/core';
import { PatientService } from '../services/patient-service';
import { PatientResponse } from '../models/Patient';
import { DatePipe } from '@angular/common';

@Component({
  imports: [DatePipe],
  selector: 'app-patient-registry',
  styleUrl: './patient-registry.css',
  templateUrl: './patient-registry.html',
})
export class PatientRegistry implements OnInit {
  private readonly patientService = inject(PatientService);

  loading = signal(false);
  error = signal<string | null>(null);
  patients = signal<PatientResponse[]>([]);
  ngOnInit() {
    this.loadPatients();
  }

  loadPatients() {
    this.loading.set(true);
    this.error.set(null);
    this.patientService.getPatients().subscribe({
      next: (patients) => {
        this.patients.set(patients);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Kunne ikke hente pasienter');
        this.loading.set(false);
      },
    });
  }
}
