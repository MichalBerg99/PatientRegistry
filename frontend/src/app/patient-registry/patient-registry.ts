import { Component, inject, OnInit } from '@angular/core';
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

  loading = false;
  error: string | null = null;
  patients: PatientResponse[] = [];

  ngOnInit() {
    this.loadPatients();
  }

  loadPatients() {
    this.loading = true;
    this.error = null;
    this.patientService.getPatients().subscribe({
      next: (patients) => {
        this.patients = patients;
        this.loading = false;
      },
      error: () => {
        this.error = 'Kunne ikke hente pasienter';
        this.loading = false;
      },
    });
  }
}
