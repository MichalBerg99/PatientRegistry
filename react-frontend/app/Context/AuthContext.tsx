import {
    createContext,
    useCallback,
    useContext,
    useEffect,
    useMemo,
    useState,
    type ReactNode,
} from "react";
import { clearPatientQueryCache } from "../components/PatientRegistry/patientQueryCache";

const STORAGE_KEY = "patient-registry.auth";

export type AuthUser = {
    accessToken: string;
    expiresAt: string;
    username: string;
    role: "Admin" | "User";
};

type AuthContextValue = {
    user: AuthUser | null;
    isReady: boolean;
    login: (username: string, password: string) => Promise<void>;
    logout: () => void;
};

const AuthContext = createContext<AuthContextValue | null>(null);

function isAuthUser(value: unknown): value is AuthUser {
    return (
        typeof value === "object" &&
        value !== null &&
        "accessToken" in value &&
        typeof value.accessToken === "string" &&
        "expiresAt" in value &&
        typeof value.expiresAt === "string" &&
        Date.parse(value.expiresAt) > Date.now() &&
        "username" in value &&
        typeof value.username === "string" &&
        "role" in value &&
        (value.role === "Admin" || value.role === "User")
    );
}

function getErrorMessage(value: unknown): string | undefined {
    if (
        typeof value === "object" &&
        value !== null &&
        "message" in value &&
        typeof value.message === "string"
    ) {
        return value.message;
    }

    return undefined;
}

export function AuthProvider({children}: { children: ReactNode }) {
    const [user, setUser] = useState<AuthUser | null>(null);
    const [isReady, setIsReady] = useState(false);

    useEffect(() => {
        const stored = sessionStorage.getItem(STORAGE_KEY);
        if (stored) {
            try {
                const parsed: unknown = JSON.parse(stored);
                if (isAuthUser(parsed)) {
                    setUser(parsed);
                } else {
                    sessionStorage.removeItem(STORAGE_KEY);
                }
            } catch {
                sessionStorage.removeItem(STORAGE_KEY);
            }
        }

        setIsReady(true);
    }, []);

    const logout = useCallback(() => {
        clearPatientQueryCache();
        sessionStorage.removeItem(STORAGE_KEY);
        setUser(null);
    }, []);

    useEffect(() => {
        if (!user) return;

        const remaining = Date.parse(user.expiresAt) - Date.now();
        if (remaining <= 0) {
            logout();
            return;
        }

        const timeout = window.setTimeout(logout, remaining);
        return () => window.clearTimeout(timeout);
    }, [user, logout]);

    const login = useCallback(async (username: string, password: string) => {
        let response: Response;
        try {
            response = await fetch("/api/auth/login", {
                method: "POST",
                headers: {"Content-Type": "application/json"},
                body: JSON.stringify({username, password}),
            });
        } catch {
            throw new Error("Kunne ikke kontakte API-et. Kontroller at backend kjører.");
        }

        let result: unknown;
        try {
            result = await response.json();
        } catch {
            throw new Error("API-et returnerte et ugyldig svar.");
        }

        if (!response.ok) {
            throw new Error(
                getErrorMessage(result) ?? "Innlogging mislyktes. Prøv igjen.",
            );
        }

        if (!isAuthUser(result)) {
            throw new Error("API-et returnerte et ugyldig innloggingssvar.");
        }

        clearPatientQueryCache();
        sessionStorage.setItem(STORAGE_KEY, JSON.stringify(result));
        setUser(result);
    }, []);

    const value = useMemo(
        () => ({user, isReady, login, logout}),
        [user, isReady, login, logout],
    );

    return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
    const context = useContext(AuthContext);
    if (!context) {
        throw new Error("useAuth must be used within an AuthProvider.");
    }

    return context;
}