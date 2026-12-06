using Microsoft.EntityFrameworkCore;
using PatientRegistry.Api.Domain;

namespace PatientRegistry.Api.Data;

public static class DemoDataSeeder
{
    private static readonly (string Name, DateTime BirthDate, string[] Conditions)[] Patients =
    [
        ("Ola Nordmann", new DateTime(1958, 3, 14, 0, 0, 0, DateTimeKind.Utc), ["Hypertensjon", "Diabetes type 2"]),
        ("Kari Hansen", new DateTime(1985, 11, 2, 0, 0, 0, DateTimeKind.Utc), ["Astma"]),
        ("Per Olsen", new DateTime(1972, 7, 23, 0, 0, 0, DateTimeKind.Utc), ["Migrene", "Søvnapné"]),
        ("Ingrid Olafsen", new DateTime(1999, 1, 30, 0, 0, 0, DateTimeKind.Utc), []),
        ("Lars Johansen", new DateTime(1946, 9, 5, 0, 0, 0, DateTimeKind.Utc),
            ["Atrieflimmer", "Artrose", "Hjertesvikt"]),
        ("Silje Andersen", new DateTime(2012, 5, 18, 0, 0, 0, DateTimeKind.Utc), ["Eksem", "Pollenallergi"]),
        ("Magnus Pedersen", new DateTime(1990, 12, 9, 0, 0, 0, DateTimeKind.Utc), ["Depresjon"]),
        ("Nina Kristiansen", new DateTime(1966, 4, 27, 0, 0, 0, DateTimeKind.Utc),
            ["Revmatoid artritt", "Hypotyreose"]),
        ("Tor Larsen", new DateTime(1979, 8, 11, 0, 0, 0, DateTimeKind.Utc), ["Ryggsmerter"]),
        ("Hanne Eriksen", new DateTime(2003, 6, 3, 0, 0, 0, DateTimeKind.Utc), ["Cøliaki"])
    ];

    public static async Task SeedAsync(PatientRegistryDbContext db)
    {
        if (await db.Patients.AnyAsync())
        {
            return;
        }

        foreach (var (name, birthDate, conditions) in Patients)
        {
            var patient = new Patient(name, birthDate);
            foreach (var condition in conditions)
            {
                patient.AddCondition(condition);
            }

            db.Patients.Add(patient);
        }

        await db.SaveChangesAsync();
    }
}
