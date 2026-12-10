import type { Patient } from "~/models/Patient";

const CACHE_TTL_MS = 30_000;
const MAX_CACHE_ENTRIES = 50;

type CacheEntry = {
    patients: Patient[];
    expiresAt: number;
};

const patientQueryCache = new Map<string, CacheEntry>();

function getCacheKey(username: string, search: string) {
    return JSON.stringify([username, search.trim()]);
}

export function getCachedPatients(username: string, search: string) {
    const key = getCacheKey(username, search);
    const entry = patientQueryCache.get(key);

    if (!entry || entry.expiresAt <= Date.now()) {
        patientQueryCache.delete(key);
        return undefined;
    }

    patientQueryCache.delete(key);
    patientQueryCache.set(key, entry);
    return entry.patients;
}

export function cachePatients(username: string, search: string, patients: Patient[]) {
    const now = Date.now();

    for (const [key, entry] of patientQueryCache) {
        if (entry.expiresAt <= now) {
            patientQueryCache.delete(key);
        }
    }

    const key = getCacheKey(username, search);
    patientQueryCache.delete(key);
    patientQueryCache.set(key, {
        patients,
        expiresAt: now + CACHE_TTL_MS,
    });

    while (patientQueryCache.size > MAX_CACHE_ENTRIES) {
        const oldestKey = patientQueryCache.keys().next().value;
        if (oldestKey === undefined) break;
        patientQueryCache.delete(oldestKey);
    }
}

export function clearPatientQueryCache() {
    patientQueryCache.clear();
}
