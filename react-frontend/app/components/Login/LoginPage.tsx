import {useState, type FormEvent} from "react";
import {useAuth} from "~/Context/AuthContext";

export default function LoginPage() {
    const [username, setUsername] = useState("");
    const [password, setPassword] = useState("");
    const [isSubmitting, setIsSubmitting] = useState(false);
    const [error, setError] = useState("");
    const {login} = useAuth();

    async function handleSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        setError("");
        setIsSubmitting(true);

        try {
            await login(username, password);
        } catch (error) {
            setError(error instanceof Error ? error.message : "Innlogging mislyktes.");
        } finally {
            setIsSubmitting(false);
        }
    }

    return (
        <section className="mx-auto flex min-h-[70vh] w-full max-w-md items-center px-4 py-12">
            <div
                className="w-full rounded-2xl border border-gray-200 bg-white p-8 shadow-sm dark:border-gray-800 dark:bg-gray-900">
                <div className="mb-8">
                    <p className="text-sm font-semibold uppercase tracking-wide text-blue-700 dark:text-blue-400">
                        Pasientregister
                    </p>
                    <h1 className="mt-2 text-3xl font-bold text-gray-950 dark:text-white">
                        Logg inn
                    </h1>
                    <p className="mt-2 text-sm text-gray-600 dark:text-gray-300">
                        Logg inn for å åpne pasientregisteret.
                    </p>
                </div>

                <form className="space-y-5" onSubmit={handleSubmit}>
                    <div>
                        <label
                            className="mb-2 block text-sm font-medium text-gray-800 dark:text-gray-200"
                            htmlFor="username"
                        >
                            Brukernavn
                        </label>
                        <input
                            autoComplete="username"
                            className="w-full rounded-lg border border-gray-300 bg-white px-3 py-2.5 text-gray-950 outline-none transition focus:border-blue-600 focus:ring-2 focus:ring-blue-600/20 dark:border-gray-700 dark:bg-gray-950 dark:text-white"
                            id="username"
                            name="username"
                            onChange={(event) => setUsername(event.target.value)}
                            required
                            value={username}
                        />
                    </div>

                    <div>
                        <label
                            className="mb-2 block text-sm font-medium text-gray-800 dark:text-gray-200"
                            htmlFor="password"
                        >
                            Passord
                        </label>
                        <input
                            autoComplete="current-password"
                            className="w-full rounded-lg border border-gray-300 bg-white px-3 py-2.5 text-gray-950 outline-none transition focus:border-blue-600 focus:ring-2 focus:ring-blue-600/20 dark:border-gray-700 dark:bg-gray-950 dark:text-white"
                            id="password"
                            maxLength={256}
                            name="password"
                            onChange={(event) => setPassword(event.target.value)}
                            required
                            type="password"
                            value={password}
                        />
                    </div>

                    {error && (
                        <p
                            aria-live="polite"
                            className="rounded-lg bg-red-50 px-3 py-2 text-sm text-red-800 dark:bg-red-950 dark:text-red-200"
                        >
                            {error}
                        </p>
                    )}

                    <button
                        className="w-full rounded-lg bg-blue-700 px-4 py-3 font-semibold text-white transition hover:bg-blue-800 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-blue-700 disabled:cursor-not-allowed disabled:opacity-60"
                        disabled={isSubmitting}
                        type="submit"
                    >
                        {isSubmitting ? "Logger inn …" : "Logg inn"}
                    </button>
                </form>
            </div>
        </section>
    );
}