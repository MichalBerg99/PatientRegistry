using PatientRegistry.Api.Dtos;

namespace PatientRegistry.Api.Services;

/// <summary>
/// Business logic for patients.
/// </summary>
public interface IPatientService
{
    /// <summary>
    /// Gets patients, optionally filtered by a search term.
    /// </summary>
    /// <param name="search">
    /// Partial, case-insensitive match on name, or exact match on patient id. All patients are returned if empty.
    /// </param>
    /// <returns>Matching patients. An empty list if there are no matches.</returns>
    Task<IReadOnlyList<PatientResponse>> GetAllAsync(string? search = null);

    /// <summary>
    /// Gets a single patient.
    /// </summary>
    /// <returns>The patient, or <c>null</c> if it does not exist.</returns>
    Task<PatientResponse?> GetByIdAsync(Guid id);

    /// <summary>
    /// Creates a new patient.
    /// </summary>
    /// <returns>The created patient</returns>
    /// <exception cref="ArgumentException">If the name is empty, or the date of birth is missing or in the future.</exception>
    Task<PatientResponse> CreateAsync(CreatePatientRequest request);

    /// <summary>
    /// Adds a condition to a patient.
    /// </summary>
    /// <returns>The updated patient, or <c>null</c> if the patient does not exist.</returns>
    /// <exception cref="ArgumentException">If the condition name is empty.</exception>
    /// <exception cref="InvalidOperationException">If the patient already has the condition.</exception>
    Task<PatientResponse?> AddConditionAsync(Guid patientId, AddConditionRequest request);

    /// <summary>
    /// Removes a condition from a patient.
    /// </summary>
    /// <returns><c>true</c> if the condition was removed, <c>false</c> if the patient or condition does not exist.</returns>
    Task<bool> RemoveConditionAsync(Guid patientId, Guid conditionId);

    /// <summary>
    /// Deletes a patient.
    /// </summary>
    /// <returns><c>true</c> if the patient was deleted, <c>false</c> if it does not exist.</returns>
    Task<bool> DeleteAsync(Guid id);
}
