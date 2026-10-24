using AutoMapper;
using Diyametrik.Entity.DTOs.Requests;
using Diyametrik.Entity.DTOs.Responses;
using Diyametrik.Entity.Enums;
using Diyametrik.Entity.Logs;
using Diyametrik.Entity.Models;
using Diyametrik.Infrastructure.Security;
using Diyametrik.Repository.Abstract;
using Diyametrik.Service.Abstract;
using Diyametrik.Service.Exceptions;
using Diyametrik.Service.Exceptions.Types;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace Diyametrik.Service.Concrete
{
    public sealed class UserService : IUserService
    {
        private readonly IRepositoryManager _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IMapper _mapper;
        private readonly ILogger<UserService> _logger;


        public UserService(IRepositoryManager repository, IUnitOfWork unitOfWork, IPasswordHasher passwordHasher, IMapper mapper, ILogger<UserService> logger)
        {
            _logger = logger;
            _repository = repository;
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _mapper = mapper;
        }


        /// <inheritdoc />
        public async Task<PaginationResponseDto<UserResponseDto>> GetAllAsync(UserFilterRequestDto request, CancellationToken ct = default)
        {
            var users = await _repository.User.GetAllAsync(
                request.Search?.Trim(), request.Sort, request.Direction, (request.Page - 1) * request.PageSize, request.PageSize, ct)
                ?? [];
            var totalCount = await _repository.User.GetCountAsync(request.Search?.Trim(), ct);

            _logger.UsersRead(users.Count, totalCount);
            return new PaginationResponseDto<UserResponseDto>
            {
                Items = _mapper.Map<List<UserResponseDto>>(users),
                Pagination = new ApiPaginationDto { Page = request.Page, PageSize = request.PageSize, TotalCount = totalCount }
            };
        }


        /// <inheritdoc />
        public async Task<UserResponseDto> CreateAsync(CreateUserRequestDto request, CancellationToken ct = default)
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Role = UserRole.Admin,
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = request.Email.Trim().ToLowerInvariant(),
                PasswordHash = _passwordHasher.HashPassword(request.Password)
            };

            await _unitOfWork.BeginAsync(ct);
            try
            {
                user = await _repository.User.CreateAsync(user, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627 && ex.Message.Contains("uq_users_email"))
            {
                await _unitOfWork.RollbackAsync(ct);
                throw new ConflictException("Bu e-posta adresiyle bir yönetici zaten var.", ErrorCodes.EmailInUse);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.UserCreated(user.Id);
            return _mapper.Map<UserResponseDto>(user);
        }


        /// <inheritdoc />
        public async Task<UserResponseDto> UpdatePasswordAsync(Guid id, UpdateUserPasswordRequestDto request, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(id, ct)
                ?? throw new NotFoundException("Yönetici bulunamadı.", ErrorCodes.UserNotFound);

            await _unitOfWork.BeginAsync(ct);
            try
            {
                user = await _repository.User.UpdatePasswordAsync(user.Id, _passwordHasher.HashPassword(request.Password), _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.UserPasswordUpdated(id);
            return _mapper.Map<UserResponseDto>(user);
        }


        /// <inheritdoc />
        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var user = await _repository.User.GetByIdAsync(id, ct)
                ?? throw new NotFoundException("Yönetici bulunamadı.", ErrorCodes.UserNotFound);
            if (user.Role.Equals(UserRole.SuperAdmin))
            {
                throw new ConflictException("Bu hesap silinemez.", ErrorCodes.ProtectedAccount);
            }

            await _unitOfWork.BeginAsync(ct);
            try
            {
                await _repository.User.DeleteAsync(id, _unitOfWork, ct);

                await _unitOfWork.CommitAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackAsync(ct);
                throw;
            }

            _logger.UserDeleted(id);
        }
    }
}
