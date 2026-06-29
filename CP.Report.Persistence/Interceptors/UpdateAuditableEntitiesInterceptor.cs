using CP.Report.Domain.Primitives;
using CP.Report.Domain.Shared.Extensions;
using CP.Report.Persistence.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Reflection;

namespace CP.Report.Persistence.Interceptors;

public sealed class UpdateAuditableEntitiesInterceptor
    : SaveChangesInterceptor
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IMessageContextFlag _contextFlag;
    private readonly ICurrentUserProvider _currentUserProvider;

    public UpdateAuditableEntitiesInterceptor(IHttpContextAccessor httpContextAccessor, IMessageContextFlag contextFlag, ICurrentUserProvider currentUserProvider)
    {
        _httpContextAccessor = httpContextAccessor;
        _contextFlag = contextFlag;
        _currentUserProvider = currentUserProvider;
    }
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        DbContext? dbContext = eventData.Context;

        if (dbContext is null)
        {
            return base.SavingChangesAsync(
                eventData,
                result,
                cancellationToken);
        }

        var entries = dbContext.ChangeTracker.Entries()
     .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted);

        var currentNewUserId = _currentUserProvider.GetUserId();
        var currentUsername = _currentUserProvider.GetUserName();
        var context = dbContext as BaseDbContext;
        if (context == null)
        {
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
        var currentUserId = 0;

        foreach (var entry in entries)
        {
            var entity = entry.Entity;
            var type = entity.GetType();
            if (_contextFlag.IsManualAuditContext == true)
            {

            }
            else
            // 🔹 Added
            if (entry.State == EntityState.Added)
            {
                SetPropertyIfExists(entity, type, "IsActive", true);
                SetDateTimeIfDefault(entity, "CreationTime");
                SetDateTimeIfDefault(entity, "DatabaseCreationTime");
                SetPropertyIfExists(entity, type, "UserCreatedId", (int)currentUserId);
                SetPropertyIfExists(entity, type, "RecordStatus", AuditStatus.Active); // 1 = Active
                SetPropertyIfExists(entity, type, "CreatedDate", DateTime.UtcNow);
                SetPropertyIfExists(entity, type, "IsDeleted", false); // 0 = Default
                SetPropertyIfExists(entity, type, "CreatorUserId", currentUserId);
                SetPropertyIfExists(entity, type, "CreatorName", currentUsername);
                SetProperty(entry, "TenantId", 1);
            }

            // 🔹 Modified
            if (entry.State == EntityState.Modified)
            {
                SetPropertyIfExists(entity, type, "LastModificationTime", DateTime.UtcNow);
                SetPropertyIfExists(entity, type, "LastModifierUserId", currentUserId);
                SetProperty(entry, "TenantId", 1);
            }

            // 🔹 Deleted => Soft Delete
            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;

                SetPropertyIfExists(entity, type, "LastModificationTime", DateTime.UtcNow);
                SetPropertyIfExists(entity, type, "LastModifierUserId", currentUserId);
                SetPropertyIfExists(entity, type, "RecordStatus", AuditStatus.Deleted); // 0 = Deleted
                SetPropertyIfExists(entity, type, "IsDeleted", true); // 1 = Deleted
                SetPropertyIfExists(entity, type, "DeleterUserId", currentUserId);
                SetPropertyIfExists(entity, type, "DeletionTime", DateTime.UtcNow);
                SetProperty(entry, "TenantId", 1);
            }
        }


        return base.SavingChangesAsync(
            eventData,
            result,
            cancellationToken);
    }
    //public long GetCurrentUserId()
    //{
    //    var userIdString = _httpContextAccessor?.HttpContext?.Request?.Headers["olduserid"].ToString();
    //    return string.IsNullOrWhiteSpace(userIdString) ? 0 : long.Parse(userIdString);
    //}
    //private string GetCurrentUsername()
    //{
    //    var usernameClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name);
    //    if (usernameClaim != null)
    //    {
    //        return usernameClaim.Value;
    //    }
    //    return "";
    //}

    private void SetProperty(EntityEntry entry, string propertyName, object? value)
    {
        var prop = entry.Metadata.FindProperty(propertyName);
        if (prop != null)
        {
            entry.Property(propertyName).CurrentValue = value;
        }
    }

    private void SetDateTimeIfDefault(object obj, string propertyName)
    {
        if (obj == null) return;

        // 🔥 Nếu là EntityEntry → lấy entity thật
        if (obj is Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry ee)
            obj = ee.Entity;

        var type = obj.GetType();

        var prop = type.GetProperty(
            propertyName,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
        );

        if (prop == null || !prop.CanWrite) return;

        if (prop.PropertyType == typeof(DateTime))
        {
            var value = (DateTime)prop.GetValue(obj)!;
            if (value == default)
                prop.SetValue(obj, DateTime.UtcNow);
        }
        else if (prop.PropertyType == typeof(DateTime?))
        {
            var value = (DateTime?)prop.GetValue(obj);
            if (!value.HasValue || value.Value == default)
                prop.SetValue(obj, DateTime.UtcNow);
        }
    }

    private void SetPropertyIfExists(object entity, Type type, string propertyName, object value)
    {
        var property = type.GetProperty(propertyName);
        if (property != null && property.CanWrite)
        {
            // Check type compatibility trước khi set
            try
            {
                if (property.PropertyType.IsAssignableFrom(value?.GetType()))
                {
                    property.SetValue(entity, value);
                }
                else if (Nullable.GetUnderlyingType(property.PropertyType) != null)
                {
                    // Handle nullable types
                    property.SetValue(entity, value);
                }
            }
            catch
            {
                // Ignore nếu không set được (type mismatch)
            }
        }
    }
}
