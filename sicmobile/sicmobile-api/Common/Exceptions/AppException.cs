using SicMobile.Api.Domain.Enums;

namespace SicMobile.Api.Common.Exceptions;

/// <summary>
/// Base das exceções esperadas da aplicação. O GlobalExceptionHandler converte
/// qualquer AppException em ProblemDetails. Nunca coloque CPF ou outro dado
/// pessoal na mensagem: ela vai para o cliente e para o log.
/// </summary>
public abstract class AppException : Exception
{
    protected AppException(int statusCode, ErrorCode code, string title, string message, Exception? inner = null)
        : base(message, inner)
    {
        StatusCode = statusCode;
        Code = code;
        Title = title;
    }

    public int StatusCode { get; }
    public ErrorCode Code { get; }
    public string Title { get; }
}
