using CP.Report.Persistence.Configurations;
using CP.Report.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Persistence.Data
{
    public partial class BaseDbContext : DbContext
    {
        public BaseDbContext(DbContextOptions options) : base(options)
        {
        }


    }

    public class SysDbReadContext : BaseDbContext
    {
        private CommandInterceptor _commandInterceptor;
        public SysDbReadContext(DbContextOptions<SysDbReadContext> options, CommandInterceptor commandInterceptor)
            : base(options)
        {
            _commandInterceptor = commandInterceptor;
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            GlobalFilters.ApplyGlobalFilters(builder);
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.AddInterceptors(_commandInterceptor);
        //}
    }
    public class SysDbReadFactoryContext : BaseDbContext
    {
        private CommandInterceptor _commandInterceptor;
        public SysDbReadFactoryContext(DbContextOptions<SysDbReadFactoryContext> options, CommandInterceptor commandInterceptor)
            : base(options)
        {
            _commandInterceptor = commandInterceptor;
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            GlobalFilters.ApplyGlobalFilters(builder);
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.AddInterceptors(_commandInterceptor);
        //}
    }
    public class SysDbWriteContext : BaseDbContext
    {
        private UpdateAuditableEntitiesInterceptor _auditableInterceptor;
        private CommandInterceptor _commandInterceptor;
        public SysDbWriteContext(DbContextOptions<SysDbWriteContext> options, UpdateAuditableEntitiesInterceptor auditableInterceptor, CommandInterceptor commandInterceptor)
            : base(options)
        {
            _auditableInterceptor = auditableInterceptor;
            _commandInterceptor = commandInterceptor;
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            GlobalFilters.ApplyGlobalFilters(builder);
            OnModelCreatingPartial(builder);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.AddInterceptors(_auditableInterceptor);
            //optionsBuilder.AddInterceptors(_commandInterceptor);
        }
        public void OnModelCreatingPartial(ModelBuilder builder)
        {
        }
    }
}
