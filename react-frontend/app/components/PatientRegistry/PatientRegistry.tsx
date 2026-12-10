import {useEffect, useMemo, useReducer, useState} from "react";
import type {Patient} from "~/models/Patient";
import {useApi} from "~/hooks/useApi";
import {
    initialPatientRegisterState,
    normalizeCondition,
    patientsRegisterFilterReducer,
} from "~/components/PatientRegistry/PatientsRegisterFilterReducer";
import {cachePatients, getCachedPatients,} from "~/components/PatientRegistry/patientQueryCache";
import {useAuth} from "~/Context/AuthContext";

const PatientRegistry = () => {
    const [patients, setPatients] = useState<Patient[]>([]);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const [filter, dispatch] = useReducer(
        patientsRegisterFilterReducer,
        initialPatientRegisterState,
    );

    const api = useApi();
    const {user} = useAuth();

    const conditionNames = [
        ...patients.flatMap((patient) =>
            patient.conditions.map((condition) => condition.name),
        ),
        ...filter.conditions,
    ];
    const conditionsByKey = new Map<string, string>();
    for (const condition of conditionNames) {
        const key = normalizeCondition(condition);
        if (key && !conditionsByKey.has(key)) {
            conditionsByKey.set(key, condition.trim());
        }
    }
    const uniqueConditions = [...conditionsByKey.values()].sort((a, b) =>
        a.localeCompare(b, "nb"),
    );

    useEffect(() => {
        const controller = new AbortController();

        const fetchPatients = async () => {
            setIsLoading(true);
            setError(null);

            if (!user) {
                setPatients([]);
                setIsLoading(false);
                return;
            }

            const name = filter.name.trim();
            const cachedPatients = getCachedPatients(user.username, name);
            if (cachedPatients) {
                setPatients(cachedPatients);
                setIsLoading(false);
                return;
            }

            try {
                const params = new URLSearchParams();
                if (name) {
                    params.set("search", name);
                }

                const query = params.toString();
                const path = query ? `/api/patients?${query}` : "/api/patients";
                const response = await api(path, {
                    method: "GET",
                    signal: controller.signal,
                });
                const data: Patient[] = await response.json();

                if (!controller.signal.aborted) {
                    cachePatients(user.username, name, data);
                    setPatients(data);
                }
            } catch (error) {
                if (!controller.signal.aborted) {
                    setError(
                        error instanceof Error
                            ? error.message
                            : "Kunne ikke hente pasientene.",
                    );
                }
            } finally {
                if (!controller.signal.aborted) {
                    setIsLoading(false);
                }
            }
        };

        void fetchPatients();
        return () => controller.abort();
    }, [filter.name, api, user]);

    const combinedAge = useMemo(() => {
        return patients.reduce((acc, patient) => acc + patient.age, 0);
    }, [patients]);

    const selectedConditions = new Set(filter.conditions.map(normalizeCondition));
    const filteredPatients = patients.filter(
        (patient) =>
            selectedConditions.size === 0 ||
            patient.conditions.some((condition) =>
                selectedConditions.has(normalizeCondition(condition.name)),
            ),
    );

    return (
        <>
            <h1>Pasientregister</h1>
            <div className="mt-8">
                <label className="sr-only" htmlFor="patient-search">
                    Søk etter pasientnavn
                </label>
                <input
                    id="patient-search"
                    onChange={(event) =>
                        dispatch({type: "nameChanged", name: event.target.value})
                    }
                    value={filter.name}
                    type="search"
                    className="border border-slate-400 rounded-lg p-2 mb-4 min-w-60"
                />
                {(filter.name.trim() || filter.conditions.length > 0) && (
                    <button
                        className="mb-4 ml-2 rounded-lg border border-slate-400 px-3 py-2"
                        onClick={() => dispatch({type: "filtersCleared"})}
                        type="button"
                    >
                        Fjern filtre
                    </button>
                )}
                <div className="flex">
                    <div className="flex flex-col gap-2 w-1/6">
                        <h2>Filter</h2>
                        {uniqueConditions.map((condition, index) => {
                            const id = `condition-filter-${index}`;
                            const isChecked = filter.conditions.some(
                                (selected) =>
                                    normalizeCondition(selected) ===
                                    normalizeCondition(condition),
                            );

                            return (
                                <div
                                    key={normalizeCondition(condition)}
                                    className="flex items-center"
                                >
                                    <input
                                        checked={isChecked}
                                        id={id}
                                        onChange={() =>
                                            dispatch({
                                                type: "conditionToggled",
                                                condition,
                                            })
                                        }
                                        type="checkbox"
                                        className="mr-2"
                                    />
                                    <label htmlFor={id}>{condition}</label>
                                </div>
                            );
                        })}
                    </div>
                    <table className="w-full table border-collapse p-2 text-left rounded-lg  shadow">
                        <thead className="bg-slate-100 text-slate-600">
                        <tr className="p-2">
                            <th>Id</th>
                            <th>Navn</th>
                            <th>Alder</th>
                            <th>Diagnoser</th>
                        </tr>
                        </thead>
                        <tbody>
                        {filteredPatients.map((patient) => (
                            <tr key={patient.id}>
                                <td>{patient.id}</td>
                                <td>{patient.name}</td>
                                <td>{patient.age}</td>
                                <td>
                                    {patient.conditions
                                        .map((condition) => condition.name)
                                        .join(", ")}
                                </td>
                            </tr>
                        ))}
                        {!isLoading && !error && filteredPatients.length === 0 && (
                            <tr>
                                <td className="p-4 text-center" colSpan={4}>
                                    Ingen pasienter matcher filtrene.
                                </td>
                            </tr>
                        )}
                        </tbody>
                    </table>
                    {isLoading && <p role="status">Henter pasienter …</p>}
                    {error && <p role="alert">{error}</p>}
                </div>
            </div>
        </>
    );
}

export default PatientRegistry;
