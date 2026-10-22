using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Infrastructure.Security;
using Diyametrik.Infrastructure.Settings;
using Diyametrik.Repository.Abstract;
using Diyametrik.Service.Abstract;
using Diyametrik.Service.Exceptions;
using Diyametrik.Service.Exceptions.Types;
using Microsoft.Extensions.Options;

namespace Diyametrik.Service.Concrete
{
    public sealed class AuthService : IAuthService
    {
        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IMapper _mapper;
        private readonly AdminSettings _settings;


        public AuthService(
            IRepositoryManager repository,
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            IMapper mapper,
            IOptions<AdminSettings> settings)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _mapper = mapper;
            _settings = settings.Value;
        }


        /// <inheritdoc />
        public async Task<SessionResponseDto> LogInAsync(LogInRequestDto request, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByEmailAsync(request.Email.Trim(), ct);

            // The super admin comes from the seed script without a password and takes both values from the settings.
            var isFirstLogin = user?.PasswordHash is null
                && _settings.Password.Length > 0
                && string.Equals(request.Email.Trim(), _settings.Email.Trim(), StringComparison.OrdinalIgnoreCase)
                && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(request.Password), Encoding.UTF8.GetBytes(_settings.Password));

            // Always verified, so the answer takes the same time for an unknown address.
            var isPasswordCorrect = _passwordHasher.VerifyPassword(request.Password, user?.PasswordHash);
            if (!isFirstLogin && (user is not { IsActive: true } || !isPasswordCorrect))
            {
                throw new BadRequestException("E-posta adresi veya şifre hatalı.", ErrorCodes.InvalidCredentials);
            }

            await _unitOfWork.BeginAsync(ct);
            try
            {
                if (isFirstLogin)
                {
                    user = await _repository.User.ActivateSuperAdminAsync(_settings.Email.Trim().ToLowerInvariant(), _passwordHasher.HashPassword(request.Password), _unitOfWork, ct)
                        ?? throw new BadRequestException("E-posta adresi veya şifre hatalı.", ErrorCodes.InvalidCredentials);
                }

                user = await _repository.User.UpdateLastLoginAsync(user!.Id, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            return _mapper.Map<SessionResponseDto>(user);
        }


        /// <inheritdoc />
        public async Task<SessionResponseDto?> GetSessionAsync(Guid userId, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(userId, ct);
            return user is { IsActive: true } ? _mapper.Map<SessionResponseDto>(user) : null;
        }
    }
}
