using garmentsiq.Data;
using garmentsiq.Dto;
using garmentsiq.Models;
using garmentsiq.Factories;
using Microsoft.EntityFrameworkCore;

namespace garmentsiq.Services
{
    public class MachineService
    {
        private readonly IAppDbContextFactory _contextFactory;

        public MachineService(IAppDbContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        private AppDBContext CreateContext()
        {
            return _contextFactory.CreateDbContext(DatabaseConnectionName.Maintenance);
        }

        public async Task<List<Machine>> GetAllAsync()
        {
            using var context = CreateContext();
            return await context.Machine.ToListAsync();
        }

        public async Task<List<Machine>> GetActiveAsync()
        {
            using var context = CreateContext();

            return await context.Machine
                .Where(x => x.IsActive == true)
                // .OrderBy(x => x.IssueDate) // 🔁 ascending (old → new)
                .OrderBy(x => x.MachineCode) // 🔁 if you want newest first
                .ToListAsync();
        }

        public async Task<List<DropdownItemDto>> GetMachinesByZoneIdAsync(int zoneId)
        {
            using var context = CreateContext();

            return await context.Machine
                .Where(m => m.ZoneId == zoneId && m.IsActive == true)
                .OrderBy(m => m.MachineCode)
                .Select(m => new DropdownItemDto
                {
                    Id = m.MachineId,
                    Text = m.MachineCode,
                    InternalSlNo = m.InternalSlNo,
                    MachineKey = m.MachineKey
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



        public async Task<Machine?> GetByIdAsync(int MachineId)
        {
            using var context = CreateContext();
            return await context.Machine.FindAsync(MachineId);
        }


        public async Task<Machine> CreateAsync(MachineDto dto)
        {
            using var context = CreateContext();

            var entity = MapDtoToEntity(dto);

            //entity.CompId ??= Guid.NewGuid().ToString();
            // optional default
            //entity.CrDt ??= DateTime.Now;

            entity.CrDt = DateTime.Now;
            entity.CrBy = Guid.NewGuid();

            context.Machine.Add(entity);
            await context.SaveChangesAsync();

            return entity;
        }

        // public async Task<Machine?> UpdateAsync(int MachineId, MachineDto dto)
        // {
        //     using var context = CreateContext();

        //     var entity = await context.Machine.FindAsync(MachineId);
        //     if (entity == null) return null;

        //     // Audit fields (server-controlled)
        //     entity.EditDt = DateTime.Now;
        //     entity.EditBy = Guid.NewGuid();

        //     UpdateEntity(entity, dto);
        //     await context.SaveChangesAsync();

        //     return entity;
        // }

        public async Task<Machine?> UpdateAsync(int MachineId, MachineDto dto)
{
    using var context = CreateContext();

    var entity = await context.Machine.FindAsync(MachineId);
    if (entity == null) return null;

    UpdateEntity(entity, dto); // now updates ALL fields
    await context.SaveChangesAsync();

    return entity;
}


        // soft delete
        public async Task<bool> DeleteAsync(int MachineId)
        {
            using var context = CreateContext();

            var entity = await context.Machine.FindAsync(MachineId);
            if (entity == null) return false;

            entity.IsActive = false;       
            entity.EditDt = DateTime.Now;
            entity.EditBy = Guid.NewGuid();

            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveAsync(int MachineId)
        {
            using var context = CreateContext();

            var entity = await context.Machine.FindAsync(MachineId);
            if (entity == null) return false;

            context.Machine.Remove(entity);
            await context.SaveChangesAsync();

            return true;
        }


        // -----------------------
        // Mapping Methods
        // -----------------------

        // private Machine MapDtoToEntity(MachineDto dto)
        // {
        //     return new Machine
        //     {
        //         MachineId = dto.MachineId,
        //         MachineCode = dto.MachineCode,
        //         ZoneId = dto.ZoneId,

        //         IsActive = dto.IsActive,

        //         CrDt = dto.CrDt,
        //         CrBy = dto.CrBy,
        //         EditDt = dto.EditDt,
        //         EditBy = dto.EditBy
        //     };
        // }

        // private void UpdateEntity(Machine entity, MachineDto dto)
        // {
        //     entity.MachineCode = dto.MachineCode;
        //     entity.ZoneId = dto.ZoneId;

        //     entity.IsActive = dto.IsActive;

        //     entity.EditDt = dto.EditDt;
        //     entity.EditBy = dto.EditBy;
        // }


        private Machine MapDtoToEntity(MachineDto dto)
{
    return new Machine
    {
        MachineId = dto.MachineId,
        MachineCode = dto.MachineCode,
        ZoneId = dto.ZoneId,
        Gauge = dto.Gauge,
        InternalSlNo = dto.InternalSlNo,
        Brand = dto.Brand,
        Origin = dto.Origin,
        Model = dto.Model,
        MachineKey = dto.MachineKey,
        PurchaseDate = dto.PurchaseDate,
        Status = dto.Status,
        IsActive = dto.IsActive,
        CrDt = DateTime.Now,       // Set creation time
        CrBy = Guid.NewGuid(),     // Or pass the actual user GUID
        EditDt = null,
        EditBy = null
    };
}


private void UpdateEntity(Machine entity, MachineDto dto)
{
    entity.MachineCode = dto.MachineCode;
    entity.ZoneId = dto.ZoneId;
    entity.Gauge = dto.Gauge;
    entity.InternalSlNo = dto.InternalSlNo;
    entity.Brand = dto.Brand;
    entity.Origin = dto.Origin;
    entity.Model = dto.Model;
    entity.MachineKey = dto.MachineKey;
    entity.PurchaseDate = dto.PurchaseDate;
    entity.Status = dto.Status;
    entity.IsActive = dto.IsActive;

    // Audit fields handled in UpdateAsync
    entity.EditDt = DateTime.Now;
    entity.EditBy = Guid.NewGuid();
}


    }
}