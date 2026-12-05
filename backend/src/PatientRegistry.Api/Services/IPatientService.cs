using PatientRegistry.Api.Domain;
using PatientRegistry.Api.Dtos;

namespace PatientRegistry.Api.Services;

public interface IPatientService
{
    Task<IReadOnlyList<PatientResponse>> GetAllAsync();
    Task<PatientResponse?> GetByIdAsync(Guid id);
    Task<PatientResponse> CreateAsync(CreatePatientRequest request);
    Task<PatientResponse?> AddConditionAsync(Guid patientId, AddConditionRequest request);
    Task<bool> RemoveConditionAsync(Guid patientId, Guid conditionId);
    Task<bool> DeleteAsync(Guid id);
}