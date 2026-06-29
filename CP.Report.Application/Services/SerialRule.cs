namespace CP.Report.Application.Services;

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
