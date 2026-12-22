namespace SicMobile.Api.Common;

/// O banco guarda tudo em UTC; prazos e a marca d'água seguem o horário oficial de Brasília.
public static class HorarioBrasilia
{
    private static readonly TimeZoneInfo Fuso = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

    public static DateTime DeUtc(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Fuso);

    public static DateOnly Hoje => DateOnly.FromDateTime(DeUtc(DateTime.UtcNow));
}
