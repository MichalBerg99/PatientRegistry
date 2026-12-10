export type PatientRegisterFilterState = {
    name: string;
    conditions: string[];
};

export type PatientRegisterFilterAction =
    | { type: "nameChanged"; name: string }
    | { type: "conditionToggled"; condition: string }
    | { type: "filtersCleared" };

export const initialPatientRegisterState: PatientRegisterFilterState = {
    name: "",
    conditions: [],
};

export function normalizeCondition(condition: string) {
    return condition.trim().toLocaleLowerCase("nb-NO");
}

export function patientsRegisterFilterReducer(
    state: PatientRegisterFilterState,
    action: PatientRegisterFilterAction,
): PatientRegisterFilterState {
    switch (action.type) {
        case "nameChanged":
            return {...state, name: action.name};

        case "conditionToggled": {
            const conditionKey = normalizeCondition(action.condition);
            const isSelected = state.conditions.some(
                (condition) => normalizeCondition(condition) === conditionKey,
            );

            return {
                ...state,
                conditions: isSelected
                    ? state.conditions.filter(
                        (condition) => normalizeCondition(condition) !== conditionKey,
                    )
                    : [...state.conditions, action.condition],
            };
        }

        case "filtersCleared":
            return initialPatientRegisterState;

        default: {
            return state;
        }
    }
}
