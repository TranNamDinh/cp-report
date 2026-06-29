using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Domain.Shared.General
{
    public static class CodeGeneratorUtil
    {
        private static readonly Random _random;

        static CodeGeneratorUtil()
        {
            _random = new Random();
        }

        public static string GenerateCode<T>(T entity)
        {
            string name = typeof(T).Name;
            string randText = _random.Next(9999).ToString("0000");
            return string.Concat(name, "_", DateTime.UtcNow.ToString("yyyyMMddHHmmssfff"), "_", randText);

        }

        public static string GenerateCode(Type type)
        {
            string name = type.Name;
            string randText = _random.Next(9999).ToString("0000");
            return string.Concat(name, "_", DateTime.UtcNow.ToString("yyyyMMddHHmmssfff"), "_", randText);
        }

        public static string GenerateCode(string name)
        {
            string randText = _random.Next(9999).ToString("0000");
            return string.Concat(name, "_", DateTime.UtcNow.ToString("yyyyMMddHHmmssfff"), "_", randText);
        }

        public static string GenerateCode(string prefix, int numberLength, int number)
        {
            return $"{prefix}{number.ToString().PadLeft(numberLength, '0')}";
        }

        public static DateTime ChangeMinTime(DateTime input)
        {
            var day = (input.Hour >= 17 && input.Minute >= 0 && input.Second >= 0) ? input.Day : input.Date.AddDays(-1).Day;

            var month = (input.Hour >= 17 && input.Minute >= 0 && input.Second >= 0) ? input.Month : input.Day == 1 ? input.Date.AddMonths(-1).Month : input.Month;

            var year = (input.Hour >= 17 && input.Minute >= 0 && input.Second >= 0) ? input.Year : (input.Day == 1 && input.Month == 1) ? input.Date.AddYears(-1).Year : input.Year;

            return new DateTime(
            year,
            month,
            day,
            17,
            0,
            01,
            input.Kind
            );
        }
        public static DateTime ChangeMaxTime(DateTime input)
        {
            var day = (input.Hour >= 17 && input.Minute >= 0 && input.Second >= 0) ? input.Date.AddDays(1).Day : input.Day;

            var month = (input.Hour >= 17 && input.Minute >= 0 && input.Second >= 0) ? input.Day == 31 ? input.Date.AddMonths(1).Month : input.Month : input.Month;

            var year = (input.Hour >= 17 && input.Minute >= 0 && input.Second >= 0) ? (input.Day == 31 && input.Month == 12) ? input.Date.AddYears(1).Year : input.Year : input.Year;

            return new DateTime(
                year,
                month,
                day,
                16,
                59,
                59,
                input.Kind
                );
        }
    }
}
