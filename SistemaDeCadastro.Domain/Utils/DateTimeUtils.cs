using System;

namespace SistemaDeCadastro.Domain.Utils
{
    public static class DateTimeUtils
    {
        private static readonly TimeZoneInfo SaoPauloTimeZone = ResolveSaoPauloTimeZone();

        private static TimeZoneInfo ResolveSaoPauloTimeZone()
        {
            foreach (var id in new[] { "America/Sao_Paulo", "E. South America Standard Time" })
            {
                try
                {
                    return TimeZoneInfo.FindSystemTimeZoneById(id);
                }
                catch (TimeZoneNotFoundException) { }
                catch (InvalidTimeZoneException) { }
            }

            return TimeZoneInfo.CreateCustomTimeZone(
                "America/Sao_Paulo_Fixed",
                TimeSpan.FromHours(-3),
                "Horario de Brasilia",
                "Horario de Brasilia");
        }

        public static DateTime ConvertWallClockToUtc(DateTime wallClock)
        {
            var unspecified = DateTime.SpecifyKind(wallClock, DateTimeKind.Unspecified);
            return TimeZoneInfo.ConvertTimeToUtc(unspecified, SaoPauloTimeZone);
        }

        public static DateTime ConvertUtcToWallClock(DateTime utc)
        {
            var utcKind = DateTime.SpecifyKind(utc, DateTimeKind.Utc);
            return TimeZoneInfo.ConvertTimeFromUtc(utcKind, SaoPauloTimeZone);
        }

        public static DateTime NowSaoPaulo()
        {
            return DateTime.SpecifyKind(ConvertUtcToWallClock(DateTime.UtcNow), DateTimeKind.Unspecified);
        }

        public static TimeSpan GetSaoPauloOffset(DateTime wallClock)
        {
            var unspecified = DateTime.SpecifyKind(wallClock, DateTimeKind.Unspecified);
            return SaoPauloTimeZone.GetUtcOffset(unspecified);
        }

        public static DateTimeOffset ToSaoPauloOffset(DateTime wallClock)
        {
            var unspecified = DateTime.SpecifyKind(wallClock, DateTimeKind.Unspecified);
            return new DateTimeOffset(unspecified, GetSaoPauloOffset(unspecified));
        }
    }
}
