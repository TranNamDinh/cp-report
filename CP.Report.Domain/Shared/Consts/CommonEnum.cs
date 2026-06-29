using System.ComponentModel;

namespace CP.Report.Domain.Shared.Consts;

public enum PaymentStatusConsts
{
    [Description("Chờ thanh toán")]
    Waiting = 0,

    [Description("Đã thanh toán")]
    Paid = 1,

    [Description("Từ chối thanh toán")]
    Reject = 2,

    [Description("Đang cập nhật")]
    Updating = 3
}
