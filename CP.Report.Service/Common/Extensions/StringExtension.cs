using CP.Report.Domain.Shared.Consts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CP.Report.Service.Common.Extensions
{
    public static class StringExtensions
    {
        public static DateTime ToDateTimeUtc(this string dateTimeString)
        {
            return DateTime.Parse(dateTimeString);
        }

        public static DateTime ToDateTimeLocal(this string dateTimeOffsetString)
        {
            DateTimeOffset dateTimeOffset;
            return DateTimeOffset.TryParse(dateTimeOffsetString, out dateTimeOffset) ? dateTimeOffset.LocalDateTime : DateTime.UtcNow;
        }

        public static string ConvertToUnSign(string input)
        {
            if (!string.IsNullOrWhiteSpace(input))
            {
                string[] VietnameseSigns = new string[]
            {

                    "aAeEoOuUiIdDyY",

                    "áàạảãâấầậẩẫăắằặẳẵ",

                    "ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ",

                    "éèẹẻẽêếềệểễ",

                    "ÉÈẸẺẼÊẾỀỆỂỄ",

                    "óòọỏõôốồộổỗơớờợởỡ",

                    "ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠ",

                    "úùụủũưứừựửữ",

                    "ÚÙỤỦŨƯỨỪỰỬỮ",

                    "íìịỉĩ",

                    "ÍÌỊỈĨ",

                    "đ",

                    "Đ",

                    "ýỳỵỷỹ",

                    "ÝỲỴỶỸ"
            };
                for (int i = 1; i < VietnameseSigns.Length; i++)
                {
                    for (int j = 0; j < VietnameseSigns[i].Length; j++)
                        input = input.Replace(VietnameseSigns[i][j], VietnameseSigns[0][i - 1]);
                }
            }

            return input;
        }

        public static string ConvertToUnSignWithEmpty(string input)
        {
            if (!string.IsNullOrWhiteSpace(input))
            {
                string[] VietnameseSigns = new string[]
            {

                    "aAeEoOuUiIdDyY",

                    "áàạảãâấầậẩẫăắằặẳẵ",

                    "ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ",

                    "éèẹẻẽêếềệểễ",

                    "ÉÈẸẺẼÊẾỀỆỂỄ",

                    "óòọỏõôốồộổỗơớờợởỡ",

                    "ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠ",

                    "úùụủũưứừựửữ",

                    "ÚÙỤỦŨƯỨỪỰỬỮ",

                    "íìịỉĩ",

                    "ÍÌỊỈĨ",

                    "đ",

                    "Đ",

                    "ýỳỵỷỹ",

                    "ÝỲỴỶỸ"
            };
                for (int i = 1; i < VietnameseSigns.Length; i++)
                {
                    for (int j = 0; j < VietnameseSigns[i].Length; j++)
                        input = input.Replace(VietnameseSigns[i][j], VietnameseSigns[0][i - 1]);
                }
                return input;
            }

            return "";
        }

        public static string ConvertToUnSignExt(string input, List<string> ignores)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }

            input = input.Trim();

            for (int i = 0x20; i < 0x30; i++)
            {
                if (!ignores.Any(x => x == ((char)i).ToString()))
                {
                    input = input.Replace(((char)i).ToString(), " ");
                }
            }

            Regex regex = new Regex(@"\p{IsCombiningDiacriticalMarks}+");
            string str = input.Normalize(NormalizationForm.FormD);
            string str2 = regex.Replace(str, string.Empty).Replace('đ', 'd').Replace('Đ', 'D');
            while (str2.IndexOf("?") >= 0)
            {
                str2 = str2.Remove(str2.IndexOf("?"), 1);
            }
            return str2;
        }

        //public static DateTime? ToDate(this string dateTimeStr, params string[] dateFmt)
        //{
        //    // example: var dt = "2011-03-21 13:26".ToDate(new string[]{"yyyy-MM-dd HH:mm", 
        //    //                                                  "M/d/yyyy h:mm:ss tt"});
        //    const DateTimeStyles style = DateTimeStyles.AllowWhiteSpaces;
        //    if (dateFmt == null)
        //    {
        //        var dateInfo = System.Threading.Thread.CurrentThread.CurrentCulture.DateTimeFormat;
        //        dateFmt = dateInfo.GetAllDateTimePatterns();
        //    }
        //    var result = (DateTime.TryParseExact(dateTimeStr, dateFmt,
        //         CultureInfo.InvariantCulture, style, out var dt)) ? dt : null as DateTime?;
        //    return result;
        //}


        public static string ToDateString(this long? value)
        {
            if (!value.HasValue)
            {
                return string.Empty;
            }

            if (value.Value.ToString().Length != 8)
            {
                return string.Empty;
            }

            var valueString = value.ToString();
            var year = valueString.Substring(0, 4);
            var month = valueString.Substring(4, 2);
            var day = valueString.Substring(6, 2);

            return $"{day}/{month}/{year}";
        }

        public static string ToMonthYearString(this long? value)
        {
            if (!value.HasValue)
            {
                return string.Empty;
            }

            if (value.Value.ToString().Length != 6)
            {
                return string.Empty;
            }

            var valueString = value.ToString();
            var year = valueString.Substring(0, 4);
            var month = valueString.Substring(4, 2);


            return $"{month}/{year}";
        }

        public static string ToDateString(this long value)
        {
            if (value.ToString().Length != 8)
            {
                return string.Empty;
            }
            var valueString = value.ToString();
            var year = valueString.Substring(0, 4);
            var month = valueString.Substring(4, 2);
            var day = valueString.Substring(6, 2);

            return $"{day}/{month}/{year}";
        }

        //public static bool PreventSign(string input)
        //{
        //    if (!string.IsNullOrWhiteSpace(input))
        //    {
        //        foreach (var element in input)
        //        {
        //            for (int i = 0; i < VietnameseSigns.Length; i++)
        //            {
        //                if (VietnameseSigns[i].Contains(Char.ToString(element)))
        //                {
        //                    return true;
        //                }
        //            }
        //        }
        //    }
        //    return false;
        //}

        //private static readonly string[] VietnameseSigns = new string[]
        //{
        //    "áàạảãâấầậẩẫăắằặẳẵ",

        //    "ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ",

        //    "éèẹẻẽêếềệểễ",

        //    "ÉÈẸẺẼÊẾỀỆỂỄ",

        //    "óòọỏõôốồộổỗơớờợởỡ",

        //    "ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠ",

        //    "úùụủũưứừựửữ",

        //    "ÚÙỤỦŨƯỨỪỰỬỮ",

        //    "íìịỉĩ",

        //    "ÍÌỊỈĨ",

        //    "đ",

        //    "Đ",

        //    "ýỳỵỷỹ",

        //    "ÝỲỴỶỸ"
        //};

        public static bool IsVietnameseSign(this string input)
        {
            if (!string.IsNullOrWhiteSpace(input))
            {
                foreach (var element in input)
                {
                    if (VietnameseSigns.Contains(Char.ToString(element)))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static readonly string VietnameseSigns = "áàạảãâấầậẩẫăắằặẳẵÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴéèẹẻẽêếềệểễÉÈẸẺẼÊẾỀỆỂỄóòọỏõôốồộổỗơớờợởỡÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠúùụủũưứừựửữÚÙỤỦŨƯỨỪỰỬỮíìịỉĩÍÌỊỈĨđĐýỳỵỷỹÝỲỴỶỸ";

        public static bool CheckForCode(this string code)
        {
            foreach (char c in code)
            {
                if ((!Char.IsLetterOrDigit(c) && c != '_' && c != '-') || VietnameseSigns.Contains(Char.ToString(c)))
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Parse given requestType (enum name or numeric string) and return the Description attribute
        /// of corresponding RequestTypeEnum. If parse fails returns original input or empty string.
        /// Examples:
        ///   "RegistMemberShop" => "Đăng ký Membershop"
        ///   "1" => "Đăng ký Membershop"
        /// </summary>
        public static string GetRequestTypeDescription(string requestType)
        {
            if (string.IsNullOrWhiteSpace(requestType))
                return string.Empty;

            // Try parse by name (case-insensitive)
            if (Enum.TryParse<RequestTypeEnum>(requestType, true, out var enumValue))
            {
                return GetDescription(enumValue);
            }

            // Try parse as integer
            if (int.TryParse(requestType, out var intVal) && Enum.IsDefined(typeof(RequestTypeEnum), intVal))
            {
                enumValue = (RequestTypeEnum)intVal;
                return GetDescription(enumValue);
            }

            // Not matched: return the original input so caller can decide
            return requestType;
        }

        public static string GetRequestTypeEnum(this RequestTypeEnum requestTypeEnum) 
        {
            var enumInt = Convert.ToInt32(requestTypeEnum);
            return enumInt.ToString();
        }

        private static string GetDescription(RequestTypeEnum value)
        {
            var memInfo = typeof(RequestTypeEnum).GetMember(value.ToString());
            if (memInfo != null && memInfo.Length > 0)
            {
                var attr = memInfo[0].GetCustomAttribute<DescriptionAttribute>();
                if (attr != null)
                    return attr.Description;
            }
            return value.ToString();
        }
    }
}
