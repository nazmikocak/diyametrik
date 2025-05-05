namespace Hospital.Repositories.Contracts
{
    public interface IRepositoryManager : IDisposable
    {
        IPatientRepository Patient { get; }

        IDoctorRepository Doctor { get; }

        IDiabetesRepository Diabetes { get; }


        void BeginTransaction();

        void Commit();

        void Rollback();
    }
}