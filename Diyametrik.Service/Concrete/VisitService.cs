using Diyametrik.Entity.Enums;
using Diyametrik.Entity.Logs;
using Diyametrik.Entity.Models;
using Diyametrik.Repository.Abstract;
using Diyametrik.Service.Abstract;
using Microsoft.Extensions.Logging;

namespace Diyametrik.Service.Concrete
{
    public sealed class VisitService : IVisitService
    {
        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<VisitService> _logger;


        public VisitService(IRepositoryManager repository, IUnitOfWork unitOfWork, ILogger<VisitService> logger)
        {
            _logger = logger;
            _repository = repository;
            _unitOfWork = unitOfWork;
        }


        /// <inheritdoc />
        public async Task CreateAsync(string visitorHash, string path, string? referrerHost, DeviceType device, CancellationToken ct = default)
        {
            var visit = new Visit
            {
                Id = Guid.NewGuid(),
                VisitorHash = visitorHash,
                Path = path,
                ReferrerHost = referrerHost,
                Device = device
            };

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.Visit.CreateAsync(visit, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.VisitCreated(visit.Id);
        }
    }
}
