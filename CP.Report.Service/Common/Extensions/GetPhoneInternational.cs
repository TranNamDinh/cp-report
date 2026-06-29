using PhoneNumbers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Service.Common.Extensions
{
    public class Extensions
    {
        public static string GetPhoneInternational(string phoneNumber)
        {
            var phoneNumberUtil = PhoneNumberUtil.GetInstance();
            PhoneNumber phoneNumberNation = phoneNumberUtil.Parse(phoneNumber, "VN");
            if (phoneNumberUtil.IsValidNumber(phoneNumberNation))
            {
                phoneNumber = phoneNumberUtil.Format(phoneNumberNation, PhoneNumberFormat.INTERNATIONAL);
            }

            return phoneNumber.Replace(" ", "");
        }

        public static string GetPhoneNationVN(string phoneNumber)
        {
            var phoneNumberUtil = PhoneNumberUtil.GetInstance();
            PhoneNumber phoneNumberNation = phoneNumberUtil.Parse(phoneNumber, "VN");
            if (phoneNumberUtil.IsValidNumber(phoneNumberNation))
            {
                phoneNumber = phoneNumberUtil.Format(phoneNumberNation, PhoneNumberFormat.NATIONAL);
            }

            return phoneNumber.Replace(" ", "");
        }
    }
}
