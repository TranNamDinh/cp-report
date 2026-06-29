//using CP.Report.Domain.Primitives;
//using CP.Report.Domain.Repositories;
//using Microsoft.AspNetCore.Http;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.ChangeTracking;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Security.Claims;
//using System.Text;
//using System.Threading.Tasks;

//namespace CP.Report.Persistence;

//internal sealed class UnitOfWork : IUnitOfWork
//{
//    private readonly AppDbContext _dbContext;
//    private readonly IHttpContextAccessor _httpContextAccessor;

//    public UnitOfWork(AppDbContext dbContext, IHttpContextAccessor httpContextAccessor)
//    {
//        _dbContext = dbContext;
//        _httpContextAccessor = httpContextAccessor;
//    }

//    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
//    {
//        //ConvertDomainEventsToOutboxMessages();
//      //  UpdateAuditableEntities();

//        return _dbContext.SaveChangesAsync(cancellationToken);
//    }
//    private void UpdateAuditableEntities()
//    {
//        IEnumerable<EntityEntry<IAuditableEntity>> entries =
//            _dbContext
//                .ChangeTracker
//                .Entries<IAuditableEntity>();

//        foreach (EntityEntry<IAuditableEntity> entityEntry in entries)
//        {
//            var currentUserId = GetCurrentUserId();
//            if (entityEntry.State == EntityState.Added)
//            {
//                entityEntry.Property(a => a.IsActive)
//                    .CurrentValue =true;
//                 entityEntry.Property(a => a.CreatedOn)
//                    .CurrentValue = DateTime.UtcNow;
//                entityEntry.Property(a => a.UserCreatedId)
//                       .CurrentValue = currentUserId;
//                entityEntry.Property(a => a.RecordStatus)
//                        .CurrentValue = AuditStatus.Active;
//            }

//            if (entityEntry.State == EntityState.Modified)
//            {
//                entityEntry.Property(a => a.ModifiedOn)
//                    .CurrentValue = DateTime.UtcNow;
//                entityEntry.Property(a => a.UserModifiedId)
//                   .CurrentValue = currentUserId;
//            }
//            if (entityEntry.State == EntityState.Deleted)
//            {
//                entityEntry.State = EntityState.Modified;

//                entityEntry.Property(a => a.ModifiedOn).CurrentValue = DateTime.UtcNow;
//                entityEntry.Property(a => a.UserModifiedId).CurrentValue = currentUserId;

//                // Soft delete
//                entityEntry.Property(a => a.RecordStatus).CurrentValue = AuditStatus.Deleted;
//            }
           
//        }
//    }
//    public int GetCurrentUserId()
//    {
//        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
//        if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
//        {
//            return userId;
//        }
//        return 0;
//    }
//}
