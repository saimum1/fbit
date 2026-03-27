using garmentsiq.Data;
using garmentsiq.Dto;
using garmentsiq.Models;
using garmentsiq.Factories;
using Microsoft.EntityFrameworkCore;

namespace garmentsiq.Services
{
    public class OperatorService
    {
        private readonly IAppDbContextFactory _contextFactory;

        public OperatorService(IAppDbContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        private AppDBContext CreateContext()
        {
            return _contextFactory.CreateDbContext(DatabaseConnectionName.Maintenance);
        }

        public async Task<List<Operator>> GetAllAsync()
        {
            using var context = CreateContext();
            return await context.Operator.ToListAsync();
        }

        public async Task<List<Operator>> GetActiveAsync()
        {
            using var context = CreateContext();

            return await context.Operator
                .Where(x => x.IsActive == true)
                // .OrderBy(x => x.IssueDate) // 🔁 ascending (old → new)
                .OrderBy(x => x.OperatorName) // 🔁 if you want newest first
                .ToListAsync();
        }

        public async Task<List<DropdownItemDto>> GetOperatorsByZoneIdAsync(int zoneId)
        {
            using var context = CreateContext();

            return await context.Operator
                .Where(o => o.ZoneId == zoneId && o.IsActive == true)
                .OrderBy(o => o.OperatorName)
                .Select(o => new DropdownItemDto
                {
                    Id = o.OperatorId,
                    Text = o.OperatorName
                })
                .ToListAsync();
        }


        // public async Task<List<MachineCode>> GetByMachineIdAsync(int ZoneId)
        // {
        //     using var context = CreateContext();

        //     return await context.Machine
        //         .Where(m => m.ZoneId == ZoneId && m.IsActive)
        //         .OrderBy(z => z.MachineCode)
        //         .ToListAsync();
        // }



        public async Task<Operator?> GetByIdAsync(int OperatorId)
        {
            using var context = CreateContext();
            return await context.Operator.FindAsync(OperatorId);
        }


        public async Task<Operator> CreateAsync(OperatorDto dto)
        {
            using var context = CreateContext();

            var entity = MapDtoToEntity(dto);

            //entity.CompId ??= Guid.NewGuid().ToString();
            // optional default
            //entity.CrDt ??= DateTime.Now;

            entity.CrDt = DateTime.Now;
            entity.CrBy = Guid.NewGuid();

            context.Operator.Add(entity);
            await context.SaveChangesAsync();

            return entity;
        }

        public async Task<Operator?> UpdateAsync(int OperatorId, OperatorDto dto)
        {
            using var context = CreateContext();

            var entity = await context.Operator.FindAsync(OperatorId);
            if (entity == null) return null;

            // Audit fields (server-controlled)
            entity.EditDt = DateTime.Now;
            entity.EditBy = Guid.NewGuid();

            UpdateEntity(entity, dto);
            await context.SaveChangesAsync();

            return entity;
        }

        // soft delete
        public async Task<bool> DeleteAsync(int OperatorId)
        {
            using var context = CreateContext();

            var entity = await context.Operator.FindAsync(OperatorId);
            if (entity == null) return false;

            entity.IsActive = false;       
            entity.EditDt = DateTime.Now;
            entity.EditBy = Guid.NewGuid();

            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveAsync(int OperatorId)
        {
            using var context = CreateContext();

            var entity = await context.Operator.FindAsync(OperatorId);
            if (entity == null) return false;

            context.Operator.Remove(entity);
            await context.SaveChangesAsync();

            return true;
        }


        // -----------------------
        // Mapping Methods
        // -----------------------

        private Operator MapDtoToEntity(OperatorDto dto)
        {
            return new Operator
            {
                OperatorId = dto.OperatorId,
                OperatorName = dto.OperatorName,
                ZoneId = dto.ZoneId,

                IsActive = dto.IsActive,

                CrDt = dto.CrDt,
                CrBy = dto.CrBy,
                EditDt = dto.EditDt,
                EditBy = dto.EditBy
            };
        }

        private void UpdateEntity(Operator entity, OperatorDto dto)
        {
            entity.OperatorName = dto.OperatorName;
            entity.ZoneId = dto.ZoneId;

            entity.IsActive = dto.IsActive;

            entity.EditDt = dto.EditDt;
            entity.EditBy = dto.EditBy;
        }

    }
}