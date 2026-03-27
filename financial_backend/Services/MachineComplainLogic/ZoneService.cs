using garmentsiq.Data;
using garmentsiq.Dto;
using garmentsiq.Models;
using garmentsiq.Factories;
using Microsoft.EntityFrameworkCore;

namespace garmentsiq.Services
{
    public class ZoneService
    {
        private readonly IAppDbContextFactory _contextFactory;

        public ZoneService (IAppDbContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        private AppDBContext CreateContext()
        {
            return _contextFactory.CreateDbContext(DatabaseConnectionName.Maintenance);
        }

        public async Task<List<ZoneDto>> GetAllAsync()
        {
            using var context = CreateContext();
            // return await context.Zone.OrderBy(z => z.CrDt).ToListAsync();
              var zones = await (from z in context.Zone
                       join u in context.Unit on z.UnitId equals u.UnitId
                       orderby z.CrDt descending
                       select new ZoneDto
                       {
                           ZoneId = z.ZoneId,
                           ZoneName = z.ZoneName,
                           UnitId = z.UnitId,
                           UnitName = u.UnitName, 
                           IsActive = z.IsActive,
                           CrDt = z.CrDt,
                           CrBy = z.CrBy,
                           EditDt = z.EditDt,
                           EditBy = z.EditBy
                       }).ToListAsync();

             return zones;
        }

        public async Task<List<Zone>> GetActiveAsync()
        {
            using var context = CreateContext();

            return await context.Zone
                .Where(z => z.IsActive)
                .OrderBy(z => z.CrDt)
                .ToListAsync();
        }


        public async Task<List<Zone>> GetByUnitIdAsync(int unitId)
        {
            using var context = CreateContext();

            return await context.Zone
                .Where(z => z.UnitId == unitId && z.IsActive)
                .OrderBy(z => z.ZoneName)   // ✅ updated property name
                .ToListAsync();
        }

        public async Task<Zone?> GetByIdAsync(int zoneId)
        {
            using var context = CreateContext();
            return await context.Zone.FindAsync(zoneId);
        }

        public async Task<Zone> CreateAsync(ZoneDto dto)
        {
            using var context = CreateContext();

            var entity = MapDtoToEntity(dto);

            //entity.CompId ??= Guid.NewGuid().ToString();
            // optional default
            //entity.CrDt ??= DateTime.Now;

            entity.CrDt = DateTime.Now;
            entity.CrBy = Guid.NewGuid();

            context.Zone.Add(entity);
            await context.SaveChangesAsync();

            return entity;
        }

        public async Task<Zone?> UpdateAsync(int zoneId, ZoneDto dto)
        {
            using var context = CreateContext();

            var entity = await context.Zone.FindAsync(zoneId);
            if (entity == null) return null;

            // Audit fields (server-controlled)
            entity.EditDt = DateTime.Now;
            entity.EditBy = Guid.NewGuid();

            UpdateEntity(entity, dto);
            await context.SaveChangesAsync();

            return entity;
        }

        // soft delete
        public async Task<bool> DeleteAsync(int ZoneId)
        {
            using var context = CreateContext();

            var entity = await context.Zone.FindAsync(ZoneId);
            if (entity == null) return false;

            entity.IsActive = false;       
            entity.EditDt = DateTime.Now;
            entity.EditBy = Guid.NewGuid();

            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveAsync(int ZoneId)
        {
            using var context = CreateContext();

            var entity = await context.Zone.FindAsync(ZoneId);
            if (entity == null) return false;

            context.Zone.Remove(entity);
            await context.SaveChangesAsync();

            return true;
        }


        // -----------------------
        // Mapping Methods
        // -----------------------

    private Zone MapDtoToEntity(ZoneDto dto)
    {
        return new Zone
        {
            ZoneId = dto.ZoneId,
            ZoneName = dto.ZoneName,
            UnitId = dto.UnitId,
            IsActive = dto.IsActive,
            CrDt = dto.CrDt,
            CrBy = dto.CrBy,
            EditDt = dto.EditDt,
            EditBy = dto.EditBy
        };
    }

    private void UpdateEntity(Zone entity, ZoneDto dto)
    {
        entity.ZoneName = dto.ZoneName;
        entity.UnitId = dto.UnitId;
        entity.IsActive = dto.IsActive;
        entity.EditDt = dto.EditDt;
        entity.EditBy = dto.EditBy;
    }

    }
}
