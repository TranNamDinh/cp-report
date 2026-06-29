using System.ComponentModel;

namespace CP.Report.Application.Common.Constants
{
    public class Constant
    {
        public class StatusConsts
        {
            public const string Active = "Active";

            public const string Inactive = "Inactive";
        }

        public class StatusAIConst
        {
            public const string Active = "A";
            public const string InActive = "I";
        }

        public class DeleteProfileRequestStatus
        {
            public const string Deleted = "Deleted";
            public const string Inactive = "Inactive";
            public const string Reject = "Reject";
            public const string Reactivate = "Reactivate";
        }
        public class SMSStatus
        {
            public const string Failed = "F";
            public const string Success = "S";
        }

        //public class ValidateSerialStatus
        //{
        //    public const string Success = "S";

        //    public const string Error = "E";
        //    public const string Error401 = "401";
        //}

        public enum InboundTypeMappingConsts
        {
            [Description("Nhập đổi")]
            Import = 1,

            [Description("Nhập khẩu")]
            Merge = 2,

            [Description("Trả hàng")]
            Return = 3,

            [Description("Khác")]
            Other = 4,
        }

        public class MoveTypeConst
        {
            public const string Z01 = "Z01";
            public const string M301 = "301";
            public const string Z23 = "Z23";
        }

        //public class DoTypeConst
        //{
        //    public const string ZLF1 = "ZLF1";
        //    public const string ZLF2 = "ZLF2";
        //    public const string ZLF3 = "ZLF3";
        //    public const string ZFOC = "ZFOC";
        //    public const string ZNL = "ZNL";
        //    public const string EL = "EL";
        //    public const string ZRE1 = "ZRE1";
        //}

        //public static class SalesTypeConst
        //{
        //    public const string SELLIN = "SellIn";
        //    public const string SELLOUT = "SellOut";
        //    public const string INTERNALTRANSFER = "InternalTransfer";
        //    public const string SOLDTOCUSTOMER = "SoldtoCustomer";
        //    public const string SOLDTORETAILER = "SoldtoRetailer";
        //    public const string SOLDTODISTRIBUTOR = "SoldtoDistributor";
        //    public const string TRANSFER = "Transfer";
        //    public const string DISTRIBUTORSELLTHRU = "DistributorSellthru";
        //    public const string VIPSHOPSELLTHRU = "VipShopSellthru";
        //    public const string BRANDSHOPSELLTHRU = "BrandShopSellthru";
        //}
        //public enum TypeData
        //{
        //    ReceiveSerial,
        //    ExportSerial
        //}

        public class MaterialType
        {
            public const string ZTRM = "ZTRM";
            public const string ZTRP = "ZTRP";
            public const string ZNOV = "ZNOV";
        }

        public class SoTypeConst
        {
            public const string ZFOC = "ZFOC";
            public const string ZFO2 = "ZFO2";
            public const string ZFO7 = "ZFO7";
        }
        //public static class StatusSaleConst
        //{
        //    public const string ACTIVE = "Active";
        //    public const string INACTIVE = "InActive";
        //    public const string ROLLBACK = "Rollback";
        //}
        //public enum GLCTypeMappingConsts
        //{
        //    SoldToCustomer = 1,
        //    Prize,
        //    Gift,
        //    Transfer,
        //    ProductLiquidation,
        //    Dispose,
        //    Exchange,
        //    SoldtoDistributor,
        //}
        public class MasterDetailType
        {
            public const string Rank = "Rank";
            public const string Region = "Region";
            public const string Occupation = "Occupation";
            public const string Hobby = "Hobby";
            public const string CommunicationChannel = "CommunicationChannel";
            public const string Nationality = "Nationality";
            public const string ProductHierarchy = "ProductHierarchy";
            public const string PaymentMethod = "PaymentMethod";
            public const string BroadcastCategory = "BroadcastCategory";
            public const string AcceptAllNotify = "AcceptAllNotify";
            public const string InternalWarehouse = "InternalWarehouse";
            public const string IsSellinAfterGiftChange = "isSellinAfterGiftChange";
        }
    }
    //public enum NotificationSeverity : byte
    //{
    //    //
    //    // Summary:
    //    //     Info.
    //    Info,
    //    //
    //    // Summary:
    //    //     Success.
    //    Success,
    //    //
    //    // Summary:
    //    //     Warn.
    //    Warn,
    //    //
    //    // Summary:
    //    //     Error.
    //    Error,
    //    //
    //    // Summary:
    //    //     Fatal.
    //    Fatal
    //}
}
