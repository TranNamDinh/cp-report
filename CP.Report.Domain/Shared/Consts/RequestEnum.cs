using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Domain.Shared.Consts
{
    public enum RequestTypeEnum
    {
        [Description("Đăng ký Membershop")]
        RegistMemberShop = 1,

        [Description("Đăng ký Đại lí chính thức")]
        RegistOfficialAgency = 2,

        [Description("Duyệt tạo cửa hàng mới")]
        CreateNewStore = 3,

        [Description("Đặt lịch ghé thăm")]
        VisitSchedule = 4,

        [Description("Duyệt đăng ký tài khoản Member App")]
        RegistMemberAppAccount = 5,

        [Description("Duyệt cập nhật thông tin tài khoản")]
        UpdateAccountInfo = 6,

        [Description("Khai báo kho hàng")]
        WarehouseDeclaration = 7
    }

    public class VerifyStatus 
    {
        public const string Approved = "Approved";
        public const string Reject = "Reject";
    }

    public class RequestStatus 
    {
        public const string Approved = "Approved";
        public const string Rejected = "Rejected";
        public const string Finished = "Finished";
        public const string Open = "Open";
        public const string Reject = "Reject";
    }
}
