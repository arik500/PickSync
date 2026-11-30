using BeanCode.Core.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BeanCode.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class ApiExceptionFilterAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<ApiExceptionFilterAttribute>>();

            string responseMessage;
            int statusCode;

            if (context.Exception is BusinessException businessEx)
            {
                logger.LogError(businessEx, "Произошла ошибка при обработке запроса: {Message}", context.Exception.Message);
                responseMessage = businessEx.Message;
                statusCode = businessEx.StatusCode;
            }
            else
            {
                responseMessage = "Internal server error";
                statusCode = 500;
                logger.LogError(context.Exception, "Произошла ошибка при обработке запроса: {Message}", context.Exception.Message);
                logger.LogError(context.Exception.StackTrace);
            }

            // Формируем JSON ответ
            context.Result = new JsonResult(new
            {
                Result = false,
                ErrorMessage = responseMessage
            })
            {
                StatusCode = statusCode
            };

            context.ExceptionHandled = true;
        }
    }
}
