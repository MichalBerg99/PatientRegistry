import {
    isRouteErrorResponse,
    Link,
    Links,
    Meta,
    NavLink,
    Outlet,
    Scripts,
    ScrollRestoration,
} from "react-router";

import type {Route} from "./+types/root";
import "./app.css";
import {type ReactNode} from "react";
import {AuthProvider, useAuth} from "./Context/AuthContext";

export const links: Route.LinksFunction = () => [
    {rel: "preconnect", href: "https://fonts.googleapis.com"},
    {
        rel: "preconnect",
        href: "https://fonts.gstatic.com",
        crossOrigin: "anonymous",
    },
    {
        rel: "stylesheet",
        href: "https://fonts.googleapis.com/css2?family=Inter:ital,opsz,wght@0,14..32,100..900;1,14..32,100..900&display=swap",
    },
];

export function Layout({children}: { children: ReactNode }) {
    return (
        <html lang="nb">
        <head>
            <meta charSet="utf-8"/>
            <meta name="viewport" content="width=device-width, initial-scale=1"/>
            <Meta/>
            <Links/>
        </head>
        <body>
        {children}
        <ScrollRestoration/>
        <Scripts/>
        </body>
        </html>
    );
}

export default function App() {
    return (
        <AuthProvider>
            <ApplicationLayout/>
        </AuthProvider>
    );
}

function ApplicationLayout() {
    const {user, logout} = useAuth();

    return (
        <>
            {user && (
                <header className="flex items-center justify-between border-b border-gray-200 px-6 py-4 dark:border-gray-800">
                    <NavLink className="font-semibold" to="/">
                        Pasientregister
                    </NavLink>
                    <nav aria-label="Hovedmeny" className="flex items-center gap-6">
                        <NavLink
                            className={({isActive}) =>
                                isActive
                                    ? "font-semibold text-blue-700 dark:text-blue-400"
                                    : "text-gray-600 hover:text-blue-700 dark:text-gray-300 dark:hover:text-blue-400"
                            }
                            end
                            to="/"
                        >
                            Hjem
                        </NavLink>
                        <NavLink
                            className={({isActive}) =>
                                isActive
                                    ? "font-semibold text-blue-700 dark:text-blue-400"
                                    : "text-gray-600 hover:text-blue-700 dark:text-gray-300 dark:hover:text-blue-400"
                            }
                            to="/pasientregister"
                        >
                            Pasientregister
                        </NavLink>
                    </nav>
                    <div className="flex items-center gap-4">
                        <span className="text-sm text-gray-600 dark:text-gray-300">{user.username}</span>
                        <button
                            className="rounded-md border border-gray-300 px-3 py-1.5 text-sm dark:border-gray-700"
                            onClick={logout}
                            type="button"
                        >
                            Logg ut
                        </button>
                    </div>
                </header>
            )}
            <main className="px-6 py-8">
                <Outlet/>
            </main>
        </>
    );
}

export function ErrorBoundary({error}: Route.ErrorBoundaryProps) {
    let message = "Oops!";
    let details = "An unexpected error occurred.";
    let stack: string | undefined;

    if (isRouteErrorResponse(error)) {
        message = error.status === 404 ? "404" : "Error";
        details =
            error.status === 404
                ? "The requested page could not be found."
                : error.statusText || details;
    } else if (import.meta.env.DEV && error && error instanceof Error) {
        details = error.message;
        stack = error.stack;
    }

    return (
        <main className="pt-16 p-4 container mx-auto">
            <h1>{message}</h1>
            <p>{details}</p>
            {stack && (
                <pre className="w-full p-4 overflow-x-auto">
          <code>{stack}</code>
        </pre>
            )}
        </main>
    );
}
