using Casper.Library.Helpers.Enums;
using CP.Report.Domain.Primitives;
using CP.Report.Service.Common.Models.MessageQueue;
namespace CP.Report.Application.Common.Models.MessageQueue;


public class UserSync
{
    public TypeSyncUser TypeSync { get; set; }
    public int Id { get; set; }
    public string? UserName { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Password { get; set; }
    public bool? IsTwoFactorEnabled { get; set; }
    public bool? ShouldChangePasswordOnNextLogin { get; set; }
    public string? RegionCode { get; set; }
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public string? AppFrom { get; set; }
    public UserTypeEnum UserType { get; set; }
    //
    public DateTime CreatedOn { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public int UserCreatedId { get; set; }
    public int? UserModifiedId { get; set; }
    public ERecordStatus? RecordStatus { get; set; }
    public bool IsActive { get; set; }
}
public class MigrateUserInfoEventData
{
    /// <summary>
    /// Thông tin user cần migrate
    /// </summary>
    /// 
    public long? UserId { get; set; }
    public UserSync UserInfo { get; set; }
}

