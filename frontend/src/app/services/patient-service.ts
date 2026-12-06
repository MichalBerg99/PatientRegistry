import { inject, Injectable, Service } from '@angular/core';
import { API_URL } from '../api.config';
import { HttpClient, HttpParams } from '@angular/common/http';
import { PatientRequest, PatientResponse } from '../models/Patient';
import { ConditionRequest } from '../models/Condition';

@Injectable({ providedIn: 'root' })
export class PatientService {
  private readonly apiUrl = `${API_URL}/patients`;
  private http = inject(HttpClient);

  getPatients(search?: string) {
    const params = search ? new HttpParams().set('search', search) : undefined;
    return this.http.get<PatientResponse[]>(`${this.apiUrl}`, { params });
  }

  getPatientById(id: string) {
    return this.http.get<PatientResponse>(`${this.apiUrl}/${id}`);
  }

  deletePatient(id: string) {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  createPatient(patient: PatientRequest) {
    return this.http.post<PatientResponse>(`${this.apiUrl}`, patient);
  }

  addConditionToPatient(patientId: string, condition: ConditionRequest) {
    return this.http.post<PatientResponse>(`${this.apiUrl}/${patientId}/conditions`, condition);
  }

  removeConditionFromPatient(patiendId: string, conditionId: string) {
    return this.http.delete<void>(`${this.apiUrl}/${patiendId}/conditions/${conditionId}`);
  }
}
