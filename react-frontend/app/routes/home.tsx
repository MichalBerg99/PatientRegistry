import type {Route} from "./+types/home";
import LoginPage from "../components/Login/LoginPage";
import PatientRegistry from "../components/PatientRegistry/PatientRegistry";
import {useAuth} from "~/Context/AuthContext";

export function meta({}: Route.MetaArgs) {
    return [
        {title: "Logg inn | Pasientregister"},
        {name: "description", content: "Logg inn i pasientregisteret."},
    ];
}

export default function Home() {
    const {user, isReady} = useAuth();

    if (!isReady) {
        return <p className="p-6 text-center">Laster inn …</p>;
    }

    return user ? <PatientRegistry/> : <LoginPage/>;
}
