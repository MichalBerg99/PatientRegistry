import {useAuth} from "~/Context/AuthContext";
import {useCallback} from "react";


export const useApi = () => {
    const {user, logout} = useAuth();

    return useCallback(async (path: string, init: RequestInit) => {
        if (!user) {
            throw new Error("User not authenticated");
        }

        const headers = new Headers(init.headers);
        headers.set("Authorization", `Bearer ${user.accessToken}`);

        const response = await fetch(path, {...init, headers});

        if (response.status === 401) {
            logout();
            throw new Error("Unauthorized");
        }

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(`API request failed: ${response.status} ${response.statusText} - ${errorText}`);
        }

        return response;
    }, [user, logout])

}