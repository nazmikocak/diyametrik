using Diyametrik.Service.Exceptions;
using Diyametrik.Service.Exceptions.Types;

namespace Diyametrik.Service.Utilities
{
    /// <summary>
    /// Checks that a measurement day fits the birth date of the patient.
    /// </summary>
    public static class MeasurementDateValidator
    {
        // The risk model has learned from people of at least this age.
        private const int MinimumAge = 21;
        private const int MaximumAge = 120;


        /// <exception cref="BadRequestException">The day is in the future, or the patient is too young or too old on it.</exception>
        public static void EnsureValid(DateOnly birthDate, DateOnly measuredOn)
        {
            if (measuredOn > DateOnly.FromDateTime(TurkeyTimeConverter.FromUtc(DateTime.UtcNow)))
            {
                throw new BadRequestException("Ölçüm tarihi bugünden ileri olamaz.", ErrorCodes.MeasurementDateInFuture);
            }

            if (birthDate > measuredOn.AddYears(-MinimumAge) || birthDate < measuredOn.AddYears(-MaximumAge))
            {
                throw new BadRequestException("Hasta, ölçüm gününde 21 ile 120 yaş arasında olmalıdır.", ErrorCodes.PatientAgeOutOfRange);
            }
        }
    }
}
