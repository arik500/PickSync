// ===================== AuthorizationService.cs =====================
using BeanCode.Core.DTOs;
using BeanCode.Core.Entity;
using BeanCode.Core.Exceptions;
using BeanCode.Core.Interfaces;
using BeanCode.Data.Repositories;
using BeanCode.Models;
using Microsoft.AspNetCore.Identity;

namespace BeanCode.Core.Services
{
    /// <summary>
    /// Сервис для управления аутентификацией и авторизацией пользователей.
    /// Обеспечивает вход (логин) и регистрацию новых пользователей с использованием Identity.
    /// </summary>
    public class AuthorizationService
    {
        private readonly IUserRepository _userRepository;
        private readonly IdentityService _identityService;
        private readonly IPasswordHasher<User> _passwordHasher;

        /// <summary>
        /// Инициализирует новый экземпляр сервиса авторизации.
        /// </summary>
        /// <param name="userRepository">Репозиторий для работы с пользователями.</param>
        /// <param name="identityService">Сервис для управления cookie-аутентификацией.</param>
        /// <param name="passwordHasher">Хешер паролей пользователей.</param>
        public AuthorizationService(IUserRepository userRepository, IdentityService identityService, IPasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _identityService = identityService;
            _passwordHasher = passwordHasher;
        }

        /// <summary>
        /// Выполняет вход пользователя в систему.
        /// </summary>
        /// <param name="dto">Данные для входа (логин, пароль, запомнить ли пользователя).</param>
        /// <exception cref="BusinessException">Выбрасывается с кодом BadRequest, если пользователь не найден или пароль неверен.</exception>
        /// <returns>Задача, представляющая асинхронную операцию.</returns>
        public async Task LoginUserAsync(LoginUserDto dto)
        {
            User? user = await _userRepository.FindByLoginAsync(dto.Login) ?? throw BusinessException.BadRequest("Пользователь не существует");
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);

            if (result == PasswordVerificationResult.Success)
            {
                await _userRepository.UpdateForActionAsync(user.Id, user =>
                {
                    user.RememberMe = dto.RememberMe;
                });
                await _identityService.CreateCookieAsync(UserDto.FromEntity(user));
            }
            else throw BusinessException.BadRequest("Неверный пароль");
        }

        /// <summary>
        /// Регистрирует нового пользователя в системе.
        /// </summary>
        /// <param name="dto">Данные для регистрации (логин, имя, фамилия, пароль, запомнить пользователя).</param>
        /// <exception cref="BusinessException">Выбрасывается с кодом Conflict, если пользователь с таким логином уже существует.</exception>
        /// <returns>Задача, представляющая асинхронную операцию.</returns>
        public async Task RegisterUserAsync(RegisterUserDto dto)
        {
            if (await _userRepository.FindByLoginAsync(dto.Login) is not null)
                throw BusinessException.Conflict("Пользователь с таким логином уже существует");

            User user = new User
            {
                Login = dto.Login,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Role = dto.Role,
                RememberMe = dto.RememberMe,
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);
            await _userRepository.AddAsync(user);

            await _identityService.CreateCookieAsync(UserDto.FromEntity(user));
        }
    }
}