import { Condition } from './Condition';

export interface Patient {
  id: string;
  name: string;
  age: number;
  dateOfBirth: string;
  conditions: Condition[];
}

export interface PatientRequest {
  name: string;
  dateOfBirth: string;
}
