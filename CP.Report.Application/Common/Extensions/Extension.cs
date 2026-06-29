
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Application.Common.Extensions
{
    public static class Extension
    {
        public static TEnum GetEnumByDescription<TEnum>(string description, bool ignoreCase = false)
            // Add a condition to the generic type
            where TEnum : Enum
        {
            // Loop through all the items in the specified enum
            foreach (var item in typeof(TEnum).GetFields())
            {
                // Check to see if the enum item has a description attribute
                if (Attribute.GetCustomAttribute(item, typeof(DescriptionAttribute)) is
                    DescriptionAttribute attribute)
                {
                    // If the enum item has a description attribute, then check if
                    // the description matches the given description parameter
                    if (string.Equals(attribute.Description, description,
                        ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
                        return (TEnum)item.GetValue(null);
                }
            }

            // If no enum item was found with the specified description, throw an
            // exception
            throw new ArgumentException($"Enum item with description \"{description}\" could not be found",
                nameof(description));
        }

        /// <summary>
        /// Tries to retrieve an enum item from the specified string by matching the string to the DescriptionAttribute
        /// elements assigned to each enum item
        /// </summary>
        /// <typeparam name="TEnum">The enum type that should be retrieved</typeparam>
        /// <param name="description">The description that should be searched</param>
        /// <param name="ignoreCase">Whether string comparison of descriptions should be case-sensitive or not</param>
        /// <param name="result">The matched enum item if it was found</param>
        /// <returns>Whether or not the enum item was found or not</returns>
        public static bool TryGetEnumByDescription<TEnum>(string description, bool ignoreCase, out TEnum result)
            where TEnum : Enum
        {
            try
            {
                // We try to get the enum using our original method
                result = GetEnumByDescription<TEnum>(description, ignoreCase);
                return true;
            }
            catch (ArgumentException)
            {
                // If we cannot retrieve the enum item, set it to the default and
                // return false
                result = default(TEnum);
                return false;
            }
        }

        /// <summary>
        /// Tries to retrieve an enum item from the specified string by matching the string to the DescriptionAttribute
        /// elements assigned to each enum item
        /// </summary>
        /// <typeparam name="TEnum">The enum type that should be retrieved</typeparam>
        /// <param name="description">The description that should be searched</param>
        /// <param name="result">The matched enum item if it was found</param>
        /// <returns>Whether or not the enum item was found or not</returns>
        public static bool TryGetEnumByDescription<TEnum>(string description, out TEnum result)
            where TEnum : Enum
        {
            return TryGetEnumByDescription(description, false, out result);
        }

        public static string GetEnumDescription(Enum value)
        {
            var fieldInfo = value.GetType().GetField(value.ToString());
            var attributes = fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false) as DescriptionAttribute[];

            return attributes.Length > 0 ? attributes[0].Description : value.ToString();
        }

        public static string GetDescriptionByConstValue<T>(int constValue) where T : struct, IConvertible
        {
            if (!typeof(T).IsEnum)
            {
                throw new ArgumentException("T must be an enumerated type");
            }

            foreach (var field in typeof(T).GetFields())
            {
                if (field.IsLiteral && (int)field.GetRawConstantValue() == constValue)
                {
                    var attribute = (DescriptionAttribute)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));
                    return attribute == null ? field.Name : attribute.Description;
                }
            }

            return null;
        }

        public static class SerialRule
        {
            static SerialRule()
            {

            }

            public static SerialRuleResultDto VerifySerialRuleAirConditioner(string itemCode, string serial, string departmentCode, string hotOrColdCheck, bool verifyAirConditioner = true)
            {
                if (string.IsNullOrWhiteSpace(serial))
                {
                    return new SerialRuleResultDto()
                    {
                        Success = false,
                        ErrorMsg = "Serial không được để trống"
                    };
                }

                if (serial.Length < 5)
                {
                    return new SerialRuleResultDto()
                    {
                        Success = false,
                        ErrorMsg = "Serial không hợp lệ"
                    };
                }

                string[] departments = { "M0001", "M0002", "M0003", "M0011" };

                if (verifyAirConditioner)
                {
                    #region Air conditioner
                    if (hotOrColdCheck != TypeOfAirConditioner.Hot && hotOrColdCheck != TypeOfAirConditioner.Cold)
                    {
                        return new SerialRuleResultDto()
                        {
                            Success = false,
                            ErrorMsg = "TypeOfAirConditioner không đúng"
                        };
                    }

                    if (Array.IndexOf(departments, departmentCode) == -1)
                    {
                        return new SerialRuleResultDto()
                        {
                            Success = false,
                            ErrorMsg = String.Format("Serial {0} không phải điều hòa", serial)
                        };
                    }

                    if (serial.Length == 13)
                    {
                        int tempInt = 0;
                        if (int.TryParse(serial.Substring(0, 4), out tempInt))
                        {
                            if (tempInt >= 1000 && tempInt <= 1999)//Cold
                            {
                                if (hotOrColdCheck.Equals(TypeOfAirConditioner.Hot))
                                {
                                    return new SerialRuleResultDto()
                                    {
                                        Success = false,
                                        ErrorMsg = String.Format("Serial {0} là của cục lạnh", serial)
                                    };
                                }
                            }
                            else//Hot
                            {
                                if (hotOrColdCheck.Equals(TypeOfAirConditioner.Cold))
                                {
                                    return new SerialRuleResultDto()
                                    {
                                        Success = false,
                                        ErrorMsg = String.Format("Serial {0} là của cục nóng", serial)
                                    };
                                }
                            }
                        }
                    }
                    else
                    {
                        if (hotOrColdCheck.Equals(TypeOfAirConditioner.Hot))
                        {
                            if (serial.ToUpper().StartsWith("I") || serial.ToUpper().StartsWith("1") || (!string.IsNullOrEmpty(itemCode) && itemCode.Trim().ToUpper().EndsWith("/I")))
                            {
                                return new SerialRuleResultDto()
                                {
                                    Success = false,
                                    ErrorMsg = String.Format("Serial {0} là của cục lạnh", serial)
                                };
                            }
                        }
                        else
                        {
                            if (serial.ToUpper().StartsWith("O") || serial.ToUpper().StartsWith("2") || (!string.IsNullOrEmpty(itemCode) && itemCode.Trim().ToUpper().EndsWith("/O")))
                            {
                                return new SerialRuleResultDto()
                                {
                                    Success = false,
                                    ErrorMsg = String.Format("Serial {0} là của cục nóng", serial)
                                };
                            }
                        }
                    }
                    #endregion
                }
                else
                {
                    #region Other
                    if (Array.IndexOf(departments, departmentCode) != -1)
                    {
                        return new SerialRuleResultDto()
                        {
                            Success = false,
                            ErrorMsg = String.Format("Serial {0} là của điều hòa", serial)
                        };
                    }
                    #endregion
                }



                return new SerialRuleResultDto()
                {
                    Success = true
                };
            }

            public static SerialRuleResultDto VerifySerialRuleByYear(int yearOfSerial)
            {
                int x = DateTime.UtcNow.Year - 2;

                if (yearOfSerial >= x)
                {
                    return new SerialRuleResultDto()
                    {
                        Success = true
                    };
                }

                return new SerialRuleResultDto()
                {
                    Success = false,
                    ErrorMsg = "Serial đã quá hạn kích hoạt."
                };
            }

            public static int getNumberOfMonthsBetween(int monthStart, int yearStart, int monthEnd, int yearEnd)
            {
                int numberOfMonths = (yearEnd - yearStart) * 12 + monthEnd - monthStart;
                return numberOfMonths;
            }

            public static SerialRuleResultDto VerifySerialRuleByProductType(string serial, string departmentCode, string productType)
            {
                /* M0001, M0002, M0011 air-conditioner
                 * M0004 fridge
                 * M0005 washing-machine
                 * M0006 tivi
                 * M0008 electric-water-heater
                 * M0009 cooker
                 * M0010 air-purifier
                 */

                string[] departments = { };

                switch (productType)
                {
                    case "air-conditioner":
                        departments = new string[] { "M0001", "M0002", "M0011" };
                        break;
                    case "fridge":
                        departments = new string[] { "M0004" };
                        break;
                    case "washing-machine":
                        departments = new string[] { "M0005" };
                        break;
                    case "tivi":
                        departments = new string[] { "M0006" };
                        break;
                    case "electric-water-heater":
                        departments = new string[] { "M0008" };
                        break;
                    case "cooker":
                        departments = new string[] { "M0009" };
                        break;
                    case "air-purifier":
                        departments = new string[] { "M0010" };
                        break;
                }

                if (departments.Length > 0 && Array.IndexOf(departments, departmentCode) == -1)
                {
                    return new SerialRuleResultDto()
                    {
                        Success = false,
                        ErrorMsg = "Serial không hợp lệ"
                    };
                }

                return new SerialRuleResultDto()
                {
                    Success = true
                };
            }

            public class TypeOfAirConditioner
            {
                public const string Hot = "Hot";
                public const string Cold = "Cold";
            }

            public class SerialRuleResultDto
            {
                public bool Success { get; set; } = false;
                public string ErrorMsg { get; set; } = null;
            }
        }
    }
}
