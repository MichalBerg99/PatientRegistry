import { ConditionResponse } from './Condition';

export interface PatientResponse {
  id: string;
  name: string;
  age: number;
  dateOfBirth: string;
  conditions: ConditionResponse[];
}

export interface PatientRequest {
  name: string;
  dateOfBirth: string;
}
