// ===================== IdentityService.cs =====================
using BeanCode.Core.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace BeanCode.Core.Services
{
    /// <summary>
    /// Сервис для управления аутентификацией на основе cookie.
    /// Позволяет создавать, получать идентификатор пользователя из cookie и удалять cookie.
    /// </summary>
    public class IdentityService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        /// <summary>
        /// Инициализирует новый экземпляр сервиса Identity.
        /// </summary>
        /// <param name="httpContextAccessor">Доступ к текущему HTTP-контексту.</param>
        public IdentityService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Создаёт cookie аутентификации для указанного пользователя.
        /// </summary>
        /// <param name="user">Данные пользователя, для которого создаются cookie.</param>
        /// <param name="rememberMe">Признак того, нужно ли сохранять cookie между сессиями (постоянная аутентификация).</param>
        /// <returns>
        /// <see langword="true"/>, если cookie успешно созданы; 
        /// <see langword="false"/>, если HTTP-контекст недоступен.
        /// </returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="user"/> равен <see langword="null"/>.</exception>
        public async Task<bool> CreateCookieAsync(UserDto user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            var context = _httpContextAccessor.HttpContext;

            if (context == null)
                return false;

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Login),
                new Claim(ClaimsIdentity.DefaultRoleClaimType, user.Role.ToString().ToLowerInvariant())
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = user.RememberMe,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30),
                IssuedUtc = DateTimeOffset.UtcNow,
                AllowRefresh = true
            };

            await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

            return true;
        }

        /// <summary>
        /// Получает идентификатор пользователя из текущей cookie аутентификации.
        /// </summary>
        /// <returns>
        /// Идентификатор пользователя (целое число), если аутентификация выполнена и идентификатор успешно распарсен;
        /// иначе возвращает <c>0</c> (в том числе при отсутствии контекста или неаутентифицированного пользователя).
        /// </returns>
        /// <remarks>В случае возникновения исключения при парсинге возвращается <c>0</c>.</remarks>
        public int GetUserIdFromCookie()
        {
            var context = _httpContextAccessor.HttpContext;

            if (context == null)
                return 0;

            if (!context.User.Identity?.IsAuthenticated ?? false)
                return 0;

            int.TryParse(context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int value);

            return value;
        }

        /// <summary>
        /// Удаляет cookie аутентификации текущего пользователя (выход из системы).
        /// </summary>
        /// <returns>
        /// <see langword="true"/>, если выход выполнен успешно; 
        /// <see langword="false"/>, если HTTP-контекст недоступен.
        /// </returns>
        public async Task<bool> DeleteCookieAsync()
        {
            var context = _httpContextAccessor.HttpContext;

            if (context == null)
                return false;

            await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return true;
        }
    }
}