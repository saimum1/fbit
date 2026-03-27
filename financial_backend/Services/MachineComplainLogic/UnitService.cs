using garmentsiq.Data;
using garmentsiq.Dto;
using garmentsiq.Models;
using garmentsiq.Factories;
using Microsoft.EntityFrameworkCore;
using garmentsiq.DapperConnection;

namespace garmentsiq.Services
{
    public class UnitService
    {
        private readonly IAppDbContextFactory _contextFactory;
        private readonly DapperService _dapper;

        public UnitService(IAppDbContextFactory contextFactory, DapperService dapper)
        {
            _contextFactory = contextFactory;
            _dapper = dapper;
        }

        private AppDBContext CreateContext()
        {
            return _contextFactory.CreateDbContext(DatabaseConnectionName.Maintenance);
        }

        public async Task<List<Unit>> GetAllAsync()
        {
            using var context = CreateContext();
            return await context.Unit.ToListAsync();
        }

        public async Task<List<Unit>> GetActiveAsync()
        {
            using var context = CreateContext();

            return await context.Unit
                .Where(x => x.IsActive == true)
                // .OrderBy(x => x.IssueDate) // 🔁 ascending (old → new)
                .OrderBy(x => x.UnitName) // 🔁 if you want newest first
                .ToListAsync();
        }

        public async Task<List<Zone>> GetByUnitIdAsync(int unitId)
        {
            using var context = CreateContext();

            return await context.Zone
                .Where(z => z.UnitId == unitId && z.IsActive)
                .OrderBy(z => z.ZoneName)
                .ToListAsync();
        }



        public async Task<Unit?> GetByIdAsync(int UnitId)
        {
            using var context = CreateContext();
            return await context.Unit.FindAsync(UnitId);
        }

  
        public async Task<Unit> CreateAsync(UnitDto dto)
        {
            using var context = CreateContext();

            var entity = MapDtoToEntity(dto);

            //entity.CompId ??= Guid.NewGuid().ToString();
            // optional default
            //entity.CrDt ??= DateTime.Now;

            entity.CrDt = DateTime.Now;
            entity.CrBy = Guid.NewGuid();

            context.Unit.Add(entity);
            await context.SaveChangesAsync();

            return entity;
        }

        public async Task<Unit?> UpdateAsync(int UnitId, UnitDto dto)
        {
            using var context = CreateContext();

            var entity = await context.Unit.FindAsync(UnitId);
            if (entity == null) return null;

            // Audit fields (server-controlled)
            entity.EditDt = DateTime.Now;
            entity.EditBy = Guid.NewGuid();

            UpdateEntity(entity, dto);
            await context.SaveChangesAsync();

            return entity;
        }

        // soft delete
        public async Task<bool> DeleteAsync(int UnitId)
        {
            using var context = CreateContext();

            var entity = await context.Unit.FindAsync(UnitId);
            if (entity == null) return false;

            entity.IsActive = false;       
            entity.EditDt = DateTime.Now;
            entity.EditBy = Guid.NewGuid();

            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveAsync(int UnitId)
        {
            using var context = CreateContext();

            var entity = await context.Unit.FindAsync(UnitId);
            if (entity == null) return false;

            context.Unit.Remove(entity);
            await context.SaveChangesAsync();

            return true;
        }


        // -----------------------
        // Mapping Methods
        // -----------------------

        private Unit MapDtoToEntity(UnitDto dto)
        {
            return new Unit
            {
                UnitId = dto.UnitId,
                UnitName = dto.UnitName,

                IsActive = dto.IsActive,

                CrDt = dto.CrDt,
                CrBy = dto.CrBy,
                EditDt = dto.EditDt,
                EditBy = dto.EditBy
            };
        }

        private void UpdateEntity(Unit entity, UnitDto dto)
        {
            entity.UnitName = dto.UnitName;

            entity.IsActive = dto.IsActive;

            entity.EditDt = dto.EditDt;
            entity.EditBy = dto.EditBy;
        }




            public async Task<IEnumerable<dynamic>> GetProductType()
            {
                string sql = @"
                    SELECT *
                    FROM [MC01].[dbo].[Set_GmtTp]
                ";

                var result = await _dapper.QueryAsync<dynamic>(
                        sql,
                        Data.DatabaseConnectionName.Maintenance
                    );  

                return result;
            }

    }
}