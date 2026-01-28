using InterviewMistakes.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace InterviewMistakes.Repositories
{
    public class SqliteMistakeTypeRepository : IMistakeTypeRepo
    {
        AppDbContext appDbContext;
        public SqliteMistakeTypeRepository(AppDbContext dbContext)
        {
            this.appDbContext = dbContext;
        }
        public async Task<List<mistake_type>> GetAllAsync()
        {
            return await appDbContext.mistake_types.ToListAsync();
        }

        public async Task<mistake_type?> GetMistakeTypeByIdAsync(int id)
        {
            return await appDbContext.mistake_types.FirstOrDefaultAsync(x => x.pk_mistake_type_id == id);
        }
        public async Task<mistake_type> CreateMistakeTypeAsync(mistake_type MistakeTypeDomainModel)
        {
            await appDbContext.mistake_types.AddAsync(MistakeTypeDomainModel);
            await appDbContext.SaveChangesAsync();
            return MistakeTypeDomainModel;

        }
    }
}
