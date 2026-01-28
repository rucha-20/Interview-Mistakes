using InterviewMistakes.DTOs;
using InterviewMistakes.Models;
using Microsoft.EntityFrameworkCore;

namespace InterviewMistakes.Repositories
{
    public class SqliteInterviewMistakeRepository : IInterviewMistakesRepo
    {
        AppDbContext appDbContext;
        public SqliteInterviewMistakeRepository(AppDbContext dbContext)
        {
            this.appDbContext = dbContext;
        }

        public async Task<List<interview_mistake>> GetAllAsync(string? filterOn = null, string? filterBy = null, string? sortBy = null, bool? isAscending = true, int? pageSize = null, int? pageNumber = null)
        {
            var results = appDbContext.interview_mistakes.Include("difficulty_level").Include("mistake_type").AsQueryable();

            //Filtering
            if (string.IsNullOrWhiteSpace(filterOn) == false && string.IsNullOrWhiteSpace(filterBy) == false)
            {
                if (filterOn.Equals("company", StringComparison.OrdinalIgnoreCase))
                {
                    results = results.Where(x => x.company.Contains(filterBy));
                }
            }

            //Sorting
            if (string.IsNullOrWhiteSpace(sortBy) == false)
            {
                if (sortBy.Equals("company", StringComparison.OrdinalIgnoreCase))
                {
                    results = isAscending == true ?  results.OrderBy(x => x.company) : results.OrderByDescending(x => x.company);
                }
            }

            //Pagination
            if (pageSize != null && pageNumber != null)
            {
                var skipRecords = ((pageNumber - 1) * pageSize) ?? 0;
                results = results.Skip(skipRecords).Take(pageSize ?? 1);
            }

            return await results.ToListAsync();
        }

        public async Task<interview_mistake?> GetMistakeByIdAsync(int id)
        {
            return await appDbContext.interview_mistakes.Include("difficulty_level").Include("mistake_type").FirstOrDefaultAsync(x => x.pk_interview_mistakes_id == id);
        }
        public async Task<interview_mistake> CreateMistakeAsync(interview_mistake interviewMistakeDomainModel)
        {
            await appDbContext.interview_mistakes.AddAsync(interviewMistakeDomainModel);
            await appDbContext.SaveChangesAsync();
            return interviewMistakeDomainModel;

        }
        public async Task<interview_mistake> UpdateMistakeAsync(int mistakeId, interview_mistake interviewMistakeDomainModel)
        {
            var interview_mistake = await appDbContext.interview_mistakes.FirstOrDefaultAsync(x => x.pk_interview_mistakes_id == mistakeId);
            if (interview_mistake == null)
            {
                return null;
            }

            interview_mistake.company = interviewMistakeDomainModel.company;
            interview_mistake.question = interviewMistakeDomainModel.question;
            interview_mistake.interview_date = interviewMistakeDomainModel.interview_date;
            interview_mistake.your_answer = interviewMistakeDomainModel.your_answer;
            interview_mistake.improvement_needed = interviewMistakeDomainModel.improvement_needed;
            interview_mistake.fk_mistake_type_id = interviewMistakeDomainModel.fk_mistake_type_id;
            interview_mistake.fk_difficulty_level_id = interviewMistakeDomainModel.fk_difficulty_level_id;
            interview_mistake.narration = interviewMistakeDomainModel.narration;
            interview_mistake.updated_when = DateTime.Now.ToString();

            await appDbContext.SaveChangesAsync();
            return interview_mistake;

        }
        public async Task<interview_mistake?> DeleteMistakeAsync(int mistakeId)
        {
            var interview_mistake = await appDbContext.interview_mistakes.FirstOrDefaultAsync(x => x.pk_interview_mistakes_id == mistakeId);
            
            if (interview_mistake == null)
            {
                return null;
            }

            appDbContext.interview_mistakes.Remove(interview_mistake);
            await appDbContext.SaveChangesAsync();
            return interview_mistake;
        }
    }
}
