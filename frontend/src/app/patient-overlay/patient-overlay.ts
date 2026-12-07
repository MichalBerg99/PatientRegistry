import {
  Component,
  effect,
  ElementRef,
  inject,
  input,
  output,
  signal,
  untracked,
  viewChild,
} from '@angular/core';
import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { form, FormField, maxLength, required, submit } from '@angular/forms/signals';
import { PatientService } from '../services/patient-service';
import { Patient } from '../models/Patient';
import { AuthService } from '../auth/auth.service';

@Component({
  selector: 'app-patient-overlay',
  imports: [FormField, DatePipe],
  templateUrl: './patient-overlay.html',
  styleUrl: './patient-overlay.css',
})
export class PatientOverlay {
  private readonly patientService = inject(PatientService);
  private readonly authService = inject(AuthService);
  private readonly dialog = viewChild.required<ElementRef<HTMLDialogElement>>('dialog');

  readonly open = input.required<boolean>();
  readonly patient = input<Patient | null>(null);

  readonly closed = output<void>();
  readonly saved = output<Patient>();
  readonly deleted = output<string>();

  protected readonly currentPatient = signal<Patient | null>(null);
  protected readonly error = signal<string | null>(null);
  protected readonly busy = signal(false);
  protected readonly confirmingDelete = signal(false);
  protected readonly today = new Date().toISOString().slice(0, 10);

  protected readonly patientModel = signal({ name: '', dateOfBirth: '' });
  protected readonly patientForm = form(this.patientModel, (path) => {
    required(path.name, { message: 'Navn er påkrevd' });
    maxLength(path.name, 100, { message: 'Navn kan maks være 100 tegn' });
    required(path.dateOfBirth, { message: 'Fødselsdato er påkrevd' });
  });

  protected readonly conditionModel = signal({ name: '' });
  protected readonly conditionForm = form(this.conditionModel, (path) => {
    required(path.name, { message: 'Navn på diagnose er påkrevd' });
    maxLength(path.name, 100, { message: 'Diagnose kan maks være 100 tegn' });
  });

  constructor() {
    effect(() => {
      const element = this.dialog().nativeElement;
      if (this.open() && !element.open) {
        untracked(() => this.reset());
        element.showModal();
      } else if (!this.open() && element.open) {
        element.close();
      }
    });
  }

  private reset() {
    this.currentPatient.set(this.patient());
    this.error.set(null);
    this.busy.set(false);
    this.confirmingDelete.set(false);
    this.patientModel.set({ name: '', dateOfBirth: '' });
    this.conditionModel.set({ name: '' });
    this.patientForm().reset();
    this.conditionForm().reset();
  }

  protected close() {
    this.dialog().nativeElement.close();
  }

  protected onBackdropClick(event: MouseEvent) {
    if (event.target === this.dialog().nativeElement) this.close();
  }

  protected async createPatient(event: Event) {
    event.preventDefault();
    await submit(this.patientForm, async (f) => {
      this.error.set(null);
      this.busy.set(true);
      const { name, dateOfBirth } = f().value();
      this.patientService.createPatient({ name: name.trim(), dateOfBirth }).subscribe({
        next: (created) => {
          this.busy.set(false);
          this.saved.emit(created);
          this.close();
        },
        error: (e) => this.fail(e),
      });
    });
  }

  protected async addCondition(event: Event) {
    event.preventDefault();
    const patient = this.currentPatient();
    if (!patient) return;

    await submit(this.conditionForm, async (f) => {
      this.error.set(null);
      this.busy.set(true);
      const name = f().value().name.trim();
      this.patientService.addConditionToPatient(patient.id, { name }).subscribe({
        next: (updated) => {
          this.busy.set(false);
          this.currentPatient.set(updated);
          this.conditionModel.set({ name: '' });
          this.conditionForm().reset();
          this.saved.emit(updated);
        },
        error: (e) => this.fail(e),
      });
    });
  }

  protected removeCondition(conditionId: string) {
    const patient = this.currentPatient();
    if (!patient) return;

    this.error.set(null);
    this.busy.set(true);
    this.patientService.removeConditionFromPatient(patient.id, conditionId).subscribe({
      next: () => {
        const updated = {
          ...patient,
          conditions: patient.conditions.filter((c) => c.id !== conditionId),
        };
        this.busy.set(false);
        this.currentPatient.set(updated);
        this.saved.emit(updated);
      },
      error: (e) => this.fail(e),
    });
  }

  protected deletePatient() {
    const patient = this.currentPatient();
    if (!patient) return;

    this.error.set(null);
    this.busy.set(true);
    this.patientService.deletePatient(patient.id).subscribe({
      next: () => {
        this.busy.set(false);
        this.deleted.emit(patient.id);
        this.close();
      },
      error: (e) => this.fail(e),
    });
  }

  private fail(e: HttpErrorResponse) {
    this.busy.set(false);
    this.confirmingDelete.set(false);
    this.error.set(this.errorMessage(e));
  }

  private errorMessage(e: HttpErrorResponse): string {
    if (e.status === 404) return 'Pasienten finnes ikke lenger';
    if (e.status === 409) return 'Diagnosen finnes allerede for pasienten';
    if (e.status === 400) {
      if (typeof e.error === 'string' && e.error) return e.error;
      const messages = Object.values(e.error?.errors ?? {}).flat();
      if (messages.length) return messages.join(' ');
      if (e.error?.title) return e.error.title;
      return 'Ugyldig input';
    }
    return 'Noe gikk galt';
  }
}
