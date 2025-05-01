namespace Hospital.Repositories.Contracts
{
    public interface IRepositoryManager : IDisposable
    {
        IPatientRepository Patient { get; }

        IDoctorRepository Doctor { get; }

        IDiabetesRepository Diabetes { get; }


        Task BeginTransactionAsync();

        Task CommitAsync();

        Task RollbackAsync();
    }
}