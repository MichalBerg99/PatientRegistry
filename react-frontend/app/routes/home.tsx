import type {Route} from "./+types/home";
import {Link} from "react-router";
import LoginPage from "../components/Login/LoginPage";
import {useAuth} from "~/Context/AuthContext";

export function meta({}: Route.MetaArgs) {
    return [
        {title: "Velkommen | Pasientregister"},
        {name: "description", content: "Velkomstside for Pasientregister."},
    ];
}

export default function Home() {
    const {user, isReady} = useAuth();

    if (!isReady) {
        return <p className="p-6 text-center">Laster inn …</p>;
    }

    if (!user) {
        return <LoginPage/>;
    }

    return (
        <section className="mx-auto flex min-h-[60vh] w-full max-w-4xl items-center">
            <div className="w-full rounded-3xl bg-blue-50 px-8 py-12 dark:bg-gray-900 sm:px-12 sm:py-16">
                <p className="text-sm font-semibold uppercase tracking-wide text-blue-700 dark:text-blue-400">
                    Pasientregister
                </p>
                <h1 className="mt-3 text-4xl font-bold tracking-tight text-gray-950 dark:text-white sm:text-5xl">
                    Velkommen, {user.username}
                </h1>
                <p className="mt-5 max-w-2xl text-lg leading-8 text-gray-600 dark:text-gray-300">
                    Her finner du oversikten over pasientene. Gå til pasientregisteret
                    for å søke og filtrere i registeret.
                </p>
                <Link
                    className="mt-8 inline-flex rounded-lg bg-blue-700 px-5 py-3 font-semibold text-white transition hover:bg-blue-800 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-blue-700"
                    to="/pasientregister"
                >
                    Åpne pasientregisteret
                </Link>
            </div>
        </section>
    );
}
