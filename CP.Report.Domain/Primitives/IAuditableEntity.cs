namespace CP.Report.Domain.Primitives;

public interface IAuditableEntity
{
    int UserCreatedId { get; set; }
    DateTime CreatedOn { get; set; }
    int? UserModifiedId { get; set; }
    DateTime? ModifiedOn { get; set; }
    bool IsActive { get; set; }

}
public enum AuditStatus
{
    Deleted = 0,
    Active = 1
}
public enum UserTypeEnum
{
    Employee = 1,
    Partner = 2
}
