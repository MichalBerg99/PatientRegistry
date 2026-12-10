import type {Route} from "./+types/patient-register";
import {useAuth} from "~/Context/AuthContext";
import LoginPage from "~/components/Login/LoginPage";
import PatientRegistry from "~/components/PatientRegistry/PatientRegistry";

export function meta({}: Route.MetaArgs) {
    return [
        {title: "Pasientregister"},
        {name: "description", content: "Søk og filtrer i pasientregisteret."},
    ];
}

export default function PatientRegisterRoute() {
    const {user, isReady} = useAuth();

    if (!isReady) {
        return <p className="p-6 text-center">Laster inn …</p>;
    }

    return user ? <PatientRegistry/> : <LoginPage/>;
}
