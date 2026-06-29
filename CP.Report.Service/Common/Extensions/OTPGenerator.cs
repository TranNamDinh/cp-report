using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Service.Common.Extensions
{
    public static class OTPGenerator
    {
        private static readonly RandomNumberGenerator generator;

        static OTPGenerator()
        {
            generator = RandomNumberGenerator.Create();
        }

        public static string GenerateOTP(int length)
        {
            if (length < 4) length = 4;

            int randomValue = Convert.ToInt32(Next(0, Math.Pow(10, length) - 1));
            return randomValue.ToString().PadLeft(length, '0');
        }

        private static double Next(double minValue, double maxValue)
        {
            return Math.Round(NextDouble() * (maxValue - minValue - 1)) + minValue;
        }

        private static double NextDouble()
        {
            byte[] b = new byte[4];
            generator.GetBytes(b);
            return (double)BitConverter.ToUInt32(b, 0) / UInt32.MaxValue;
        }
    }
}
