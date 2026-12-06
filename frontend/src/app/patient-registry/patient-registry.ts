import { Component, inject, OnInit, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { PatientService } from '../services/patient-service';
import { Patient } from '../models/Patient';
import { PatientOverlay } from '../patient-overlay/patient-overlay';

@Component({
  imports: [DatePipe, PatientOverlay],
  selector: 'app-patient-registry',
  styleUrl: './patient-registry.css',
  templateUrl: './patient-registry.html',
})
export class PatientRegistry implements OnInit {
  private readonly patientService = inject(PatientService);

  loading = signal(false);
  error = signal<string | null>(null);
  patients = signal<Patient[]>([]);

  overlayOpen = signal(false);
  selectedPatient = signal<Patient | null>(null);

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

  openPatient(patient: Patient) {
    this.selectedPatient.set(patient);
    this.overlayOpen.set(true);
  }

  openCreate() {
    this.selectedPatient.set(null);
    this.overlayOpen.set(true);
  }

  onSaved(patient: Patient) {
    this.patients.update((list) =>
      list.some((p) => p.id === patient.id)
        ? list.map((p) => (p.id === patient.id ? patient : p))
        : [...list, patient],
    );
  }

  onDeleted(id: string) {
    this.patients.update((list) => list.filter((p) => p.id !== id));
  }
}
