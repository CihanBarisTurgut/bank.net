using Bank.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Bank.Domain.Entities.AuditLogs;
using Bank.Domain.Enums;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Newtonsoft.Json;

namespace Bank.Infrastructure.Interceptors
{
    public sealed class Interceptor : SaveChangesInterceptor
    {
        private readonly Dictionary<object, (EntityState State, object? OriginalValues, object CurrentValues)>
            _pendingAudits = new();

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            if (eventData.Context is not null)
            {
                ProcessEntitiesBeforeSave(eventData.Context);
            }

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        public override ValueTask<int> SavedChangesAsync(
            SaveChangesCompletedEventData eventData,
            int result,
            CancellationToken cancellationToken = default)
        {
            if (eventData.Context is not null && _pendingAudits.Any())
            {
                ProcessAuditLogs(eventData.Context);
                _pendingAudits.Clear();
            }

            return base.SavedChangesAsync(eventData, result, cancellationToken);
        }

        private void ProcessEntitiesBeforeSave(DbContext context)
        {
            var entries = context.ChangeTracker.Entries<FullAuditedEntity<int>>()
                .Where(e => e.Entity.GetType() != typeof(AuditLog))
                .ToList();

            foreach (var entry in entries)
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        HandleAddedEntity(entry);
                        break;
                    case EntityState.Modified:
                        HandleModifiedEntity(entry);
                        break;
                    case EntityState.Deleted:
                        HandleDeletedEntity(entry);
                        break;
                }
            }
        }

        private void HandleAddedEntity(EntityEntry<FullAuditedEntity<int>> entry)
        {
            // Creation time ve isdeleted 
            entry.Property(x => x.CreationTime).CurrentValue = DateTime.UtcNow;
            entry.Property(x => x.IsDeleted).CurrentValue = false;


            _pendingAudits[entry.Entity] = (
                State: EntityState.Added,
                OriginalValues: null,
                CurrentValues: entry.CurrentValues.ToObject()
            );
        }

        private void HandleModifiedEntity(EntityEntry<FullAuditedEntity<int>> entry)
        {
            // Last modification time 
            entry.Property(x => x.LastModificationTime).CurrentValue = DateTime.UtcNow;


            _pendingAudits[entry.Entity] = (
                State: EntityState.Modified,
                OriginalValues: entry.OriginalValues.ToObject(),
                CurrentValues: entry.CurrentValues.ToObject()
            );
        }

        private void HandleDeletedEntity(EntityEntry<FullAuditedEntity<int>> entry)
        {
            // Soft delete 
            entry.State = EntityState.Modified;
            entry.Property(x => x.DeletionTime).CurrentValue = DateTime.UtcNow;
            entry.Property(x => x.IsDeleted).CurrentValue = true;

            _pendingAudits[entry.Entity] = (
                State: EntityState.Deleted,
                OriginalValues: entry.OriginalValues.ToObject(),
                CurrentValues: entry.CurrentValues.ToObject()
            );
        }

        private void ProcessAuditLogs(DbContext context)
        {
            foreach (var (entity, auditInfo) in _pendingAudits)
            {
                if (entity is FullAuditedEntity<int> auditedEntity)
                {
                    var operationType = auditInfo.State switch
                    {
                        EntityState.Added => OperationTypeEnum.INSERT,
                        EntityState.Modified => OperationTypeEnum.UPDATE,
                        EntityState.Deleted => OperationTypeEnum.DELETE,
                        _ => OperationTypeEnum.UNKNOWN
                    };

                    var tableName = entity.GetType().Name;
                    var recordId = auditedEntity.Id;

                    var oldData = auditInfo.OriginalValues != null
                        ? JsonConvert.SerializeObject(auditInfo.OriginalValues)
                        : "{}";

                    var newData = JsonConvert.SerializeObject(auditInfo.CurrentValues);

                    var auditLog = new AuditLog(
                        OperationTypeId: (int)operationType,
                        TableName: tableName,
                        RecordId: recordId,
                        OldData: oldData,
                        NewData: newData,
                        CreatedBy: "System"
                    )
                    {
                        CreationTime = DateTime.UtcNow
                    };

                    context.Set<AuditLog>().Add(auditLog);
                }
            }

            context.SaveChanges();
        }
    }
}


/*using Bank.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Bank.Application.Contracts.Services;
using Bank.Domain.Entities.AuditLogs;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Newtonsoft.Json;

namespace Bank.Infrastructure.Interceptors
{
    public sealed class Interceptor : SaveChangesInterceptor
    {
        /*private readonly ICurrentUserService _currentUserService;

        public Interceptor(ICurrentUserService currentUserService)
        {
            _currentUserService = currentUserService;
        }

        private int GetUserId() => _currentUserService.GetUserId();*/ /*

        public override ValueTask<int> SavedChangesAsync(
            SaveChangesCompletedEventData eventData,
            int result,
            CancellationToken cancellationToken = default)
        {
            var context = eventData.Context;

            if (context is not null)
            {
                var entries = context.ChangeTracker.Entries()
                    .Where(e => e.State == EntityState.Added
                                || e.State == EntityState.Modified
                                || e.State == EntityState.Deleted);

                foreach (var entry in entries)
                {
                    var entity = entry.Entity;

                    // Burada Id artık DB’den gelmiş oluyor
                    var idProp = entry.Metadata.FindPrimaryKey()?.Properties.FirstOrDefault();
                    var idValue = entry.Property(idProp!.Name).CurrentValue;

                    // AuditLog kaydı atabilirsin
                    AddAuditLogGeneric(context, entity, 2, "System");
                }
            }

            return new ValueTask<int>(result);
        }


        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = new CancellationToken())
        {
            var response = base.SavingChangesAsync(eventData, result, cancellationToken);
            if (eventData.Context is not null)
            {
                Update(eventData.Context);
                Create(eventData.Context);
                Delete(eventData.Context);
            }

            return response;
        }

        public static void Update(DbContext context)
        {
            var entities = context.ChangeTracker.Entries<FullAuditedEntity<int>>().ToList().Where(e => e.Entity.GetType() != typeof(AuditLog)) // AuditLog kendisini atla
                .ToList();

            //where koşulunu auditlog kendisini de tablosuna kaydettiği için ekledim

            foreach (var entity in entities)
            {

                if (entity.State == EntityState.Modified)
                {


                    entity.Property(x => x.LastModificationTime).CurrentValue = DateTime.UtcNow;
                    entity.Property(x => x.LastModificationTime).IsModified = true;
                    AddAuditLogGeneric(context, entity, 2, "System");



                }
            }
        }

        public static void Create(DbContext context)
        {
            var entities = context.ChangeTracker.Entries<FullAuditedEntity<int>>().ToList().Where(e => e.Entity.GetType() != typeof(AuditLog)) // AuditLog kendisini atla
                .ToList();
            foreach (var entity in entities)
            {

                if (entity.State == EntityState.Added)
                {


                    entity.Property(x => x.CreationTime).CurrentValue = DateTime.UtcNow;
                    AddAuditLogGeneric(context, entity, 1, "System");



                }
            }
        }
        public static void Delete(DbContext context)
        {
            var entities = context.ChangeTracker.Entries<FullAuditedEntity<int>>().ToList().Where(e => e.Entity.GetType() != typeof(AuditLog)) // AuditLog kendisini atla
                .ToList();

            foreach (var entity in entities)
            {


                if (entity.State == EntityState.Deleted)

                {


                    entity.State = EntityState.Modified;

                    entity.Property(x => x.DeletionTime).CurrentValue = DateTime.UtcNow;
                    entity.Property(x => x.DeletionTime).IsModified = true;
                    entity.Property(x => x.IsDeleted).CurrentValue = true;
                    entity.Property(x => x.IsDeleted).IsModified = true;

                    entity.Property(x => x.LastModificationTime).CurrentValue = DateTime.UtcNow;
                    entity.Property(x => x.LastModificationTime).IsModified = true;

                    AddAuditLogGeneric(context, entity, 4, "System");


                }


            }
        }

        private static void AddAuditLogGeneric<T>(DbContext context, EntityEntry<T> entityEntry, int operationTypeId, string createdBy = "System")
            where T : FullAuditedEntity<int>
        {
            var entity = entityEntry.Entity;
            string tableName = entityEntry.Entity.GetType().Name;
            int recordId = entity.Id;


            string oldData = operationTypeId==1 ? "{}" : JsonConvert.SerializeObject(entityEntry.OriginalValues.ToObject());
            string newData = JsonConvert.SerializeObject(entityEntry.CurrentValues.ToObject());



            var audit = new AuditLog(
                OperationTypeId: operationTypeId,
                TableName: tableName,
                RecordId: recordId,
                OldData: oldData,
                NewData: newData,
                CreatedBy: createdBy
            );

            audit.CreationTime = DateTime.UtcNow;

            context.Set<AuditLog>().Add(audit);
        }
    }
}*/