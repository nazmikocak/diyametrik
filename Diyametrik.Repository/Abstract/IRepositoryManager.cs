namespace Diyametrik.Repository.Abstract
{
    /// <summary>
    /// Gives the services all repositories in one place.
    /// </summary>
    public interface IRepositoryManager
    {
        IPatientRepository Patient { get; }
        IMeasurementRepository Measurement { get; }
    }
}
