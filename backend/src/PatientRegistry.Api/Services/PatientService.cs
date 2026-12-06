using Microsoft.EntityFrameworkCore;
using PatientRegistry.Api.Data;
using PatientRegistry.Api.Domain;
using PatientRegistry.Api.Dtos;

namespace PatientRegistry.Api.Services;

public class PatientService(PatientRegistryDbContext dbContext) : IPatientService
{
    public async Task<IReadOnlyList<PatientResponse>> GetAllAsync(string? search)
    {
        IQueryable<Patient> query = dbContext.Patients
            .AsNoTracking()
            .Include(p => p.Conditions);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            var hasId = Guid.TryParse(term, out Guid id);
            query = query.Where(p =>
                p.Name.ToLower().Contains(term.ToLower()) ||
                (hasId && p.Id == id));
        }

        var patients = await query
            .OrderBy(p => p.Name)
            .ToListAsync();
        return patients.Select(p => p.ToPatientResponse()).ToList();
    }

    public async Task<PatientResponse?> GetByIdAsync(Guid id)
    {
        var patient = await dbContext.Patients
            .AsNoTracking()
            .Include(p => p.Conditions)
            .Where(p => p.Id == id)
            .FirstOrDefaultAsync();

        return patient?.ToPatientResponse();
    }

    public async Task<PatientResponse> CreateAsync(CreatePatientRequest request)
    {
        var dateOfBirth = request.DateOfBirth ??
                          throw new ArgumentException("Date of birth cannot be null", nameof(request.DateOfBirth));

        var patient = new Patient(request.Name, dateOfBirth);
        dbContext.Patients.Add(patient);
        await dbContext.SaveChangesAsync();

        return patient.ToPatientResponse();
    }

    public async Task<PatientResponse?> AddConditionAsync(Guid patientId, AddConditionRequest request)
    {
        var patient = await dbContext.Patients
            .Include(p => p.Conditions)
            .FirstOrDefaultAsync(p => p.Id == patientId);

        if (patient is null)
        {
            return null;
        }

        patient.AddCondition(request.Name);
        await dbContext.SaveChangesAsync();
        return patient.ToPatientResponse();
    }

    public async Task<bool> RemoveConditionAsync(Guid patientId, Guid conditionId)
    {
        var patient = await dbContext.Patients
            .Include(p => p.Conditions)
            .FirstOrDefaultAsync(p => p.Id == patientId);

        if (patient is null)
        {
            return false;
        }

        if (!patient.RemoveCondition(conditionId))
        {
            return false;
        }

        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var deleted = await dbContext.Patients
            .Where(patient => patient.Id == id)
            .ExecuteDeleteAsync();
        return deleted > 0;
    }
}