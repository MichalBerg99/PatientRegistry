export interface Patient {
    id: string;
    name: string;
    dateOfBirth: string;
    age: number;
    conditions: Condition[];
}

export interface Condition {
    id: string;
    name: string;
}