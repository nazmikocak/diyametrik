namespace Hospital.Services.Abstract
{
    public interface IServiceManager
    {
        IDiabetesService Diabetes { get; }

        IPatientService Patient { get; }

        IDoctorService Doctor { get; }
    }
}