using InterviewMistakes.Models;

namespace InterviewMistakes.Repositories
{
    public interface IMistakeTypeRepo
    {
            Task<List<mistake_type>> GetAllAsync();
            Task<mistake_type> GetMistakeTypeByIdAsync(int id);
            Task<mistake_type> CreateMistakeTypeAsync(mistake_type MistakeTypeDomainModel);
    }
}
