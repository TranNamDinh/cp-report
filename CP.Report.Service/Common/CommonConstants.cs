using CP.Report.Persistence;
using FirebaseAdmin.Auth.Multitenancy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Service.Common
{
    public class CommonConstants
    {
        public const int TenantId = 1;
        public class TimeZone
        {
            public const string Vietnam = "vi";
        }

        public enum UserTypeEnum
        {
            CASPER,
            MSAC
        }

        public class OutletInfoConsts
        {

            public const int MinMemberCodeLength = 0;
            public const int MaxMemberCodeLength = 40;

            public const int MinNameLength = 0;
            public const int MaxNameLength = 255;

            public const int MinPhoneLength = 0;
            public const int MaxPhoneLength = 40;

            public const int MinLNGLength = 0;
            public const int MaxLNGLength = 40;

            public const int MinLATLength = 0;
            public const int MaxLATLength = 40;

            public const int MinEmailLength = 0;
            public const int MaxEmailLength = 60;

            public const int MinGenderLength = 0;
            public const int MaxGenderLength = 20;

            public const int MinPIDLength = 0;
            public const int MaxPIDLength = 20;

            public const int MinSourceIDLength = 0;
            public const int MaxSourceIDLength = 20;

            public const int MinRankCodeLength = 0;
            public const int MaxRankCodeLength = 40;

            public const int MinNationalityCodeLength = 0;
            public const int MaxNationalityCodeLength = 40;

            public const int MinOccupationCodeLength = 0;
            public const int MaxOccupationCodeLength = 40;

            public const int MinAddressLength = 0;
            public const int MaxAddressLength = 255;

            public const int MinWardLength = 0;
            public const int MaxWardLength = 50;

            public const int MinDistrictLength = 0;
            public const int MaxDistrictLength = 50;

            public const int MinProvinceLength = 0;
            public const int MaxProvinceLength = 50;

            public const int MinCountryLength = 0;
            public const int MaxCountryLength = 50;

            public const int MinStatusLength = 0;
            public const int MaxStatusLength = 20;

            public const int MinCommunicationLanguageLength = 0;
            public const int MaxCommunicationLanguageLength = 40;

            public const int MinRankProposeLength = 0;
            public const int MaxRankProposeLength = 40;

            public const int MinPINCodeLength = 0;
            public const int MaxPINCodeLength = 200;

            public const int MinNameUnSignLength = 0;
            public const int MaxNameUnSignLength = 255;

            public const int MinAvatarLength = 0;
            public const int MaxAvatarLength = 2000;

            public const int MinCustomerCodeLength = 0;
            public const int MaxCustomerCodeLength = 40;

            public const int MinInterestOfLength = 0;
            public const int MaxInterestOfLength = 255;

            public const int MinMemberCardLength = 0;
            public const int MaxMemberCardLength = 40;

            public const int MinReferralCodeLength = 0;
            public const int MaxReferralCodeLength = 40;

            public const int MinOutletCodeLength = 0;
            public const int MaxOutletCodeLength = 40;

            public const int MinZaloNameLength = 0;
            public const int MaxZaloNameLength = 255;

            public const int MinDistributorCodeLength = 0;
            public const int MaxDistributorCodeLength = 40;

            public const int MinDistributorNameLength = 0;
            public const int MaxDistributorNameLength = 255;

            public const int MinRegionCodeLength = 0;
            public const int MaxRegionCodeLength = 255;

            public const int MinNote1Length = 0;
            public const int MaxNote1Length = 255;

            public const int MinNote2Length = 0;
            public const int MaxNote2Length = 255;

            public const int MinNote3Length = 0;
            public const int MaxNote3Length = 255;

            public const int MinNote4Length = 0;
            public const int MaxNote4Length = 255;

            public const int MinNote5Length = 0;
            public const int MaxNote5Length = 255;

            public const int MinSalesChannelLength = 0;
            public const int MaxSalesChannelLength = 40;

            public const int MinSupervisorCodeLength = 0;
            public const int MaxSupervisorCodeLength = 40;

            public const int MinSupervisorNameLength = 0;
            public const int MaxSupervisorNameLength = 255;

            public const int MinBrowserCodeLength = 0;
            public const int MaxBrowserCodeLength = 40;

            public const int MinDeviceNameCodeLength = 0;
            public const int MaxDeviceNameCodeLength = 40;

            public const int MinTypeOfDeviceCodeLength = 0;
            public const int MaxTypeOfDeviceCodeLength = 40;

            public const int MinSalesmanCodeLength = 0;
            public const int MaxSalesmanCodeLength = 40;

            public const int MinOrganizationCodeLength = 0;
            public const int MaxOrganizationCodeLength = 1000;

            public const int MinTypeLength = 0;
            public const int MaxTypeLength = 40;

            public const int MinPasswordLength = 0;
            public const int MaxPasswordLength = 32;

            public const string SALE_APP = "SALEAPP";

            public enum OutletTypeEnum
            {
                /// <summary>
                /// Địa lý tiềm năng
                /// </summary>
                PotentialRetailer,

                /// <summary>
                /// Cửa hàng chính thức
                /// </summary>
                OfficialRetailer,

                /// <summary>
                /// Cửa hàng chi nhánh
                /// </summary>
                BranchRetailer
            }
        }

        public class ConfigBrand
        {
            public const string Casper = "Casper";
            public const string Electrolux = "Electrolux";
            public const string Lenson = "Lenson";
        }
        public class TimingSettingNames
        {
            public const string TimeZone = "Abp.Timing.TimeZone";
        }

        [Flags]
        public enum SettingScopes
        {
            //
            // Summary:
            //     Represents a setting that can be configured/changed for the application level.
            Application = 1,
            //
            // Summary:
            //     Represents a setting that can be configured/changed for each Tenant. This is
            //     reserved
            Tenant = 2,
            //
            // Summary:
            //     Represents a setting that can be configured/changed for each User.
            User = 4,
            //
            // Summary:
            //     Represents a setting that can be configured/changed for all levels
            All = 7
        }
    }
}
