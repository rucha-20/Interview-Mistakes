using InterviewMistakes.Models;

namespace InterviewMistakes.Repositories
{
    public interface IInterviewMistakesRepo
    {
        Task<List<interview_mistake>> GetAllAsync(string? filterOn = null, string? filterBy = null, string? sortBy = null, bool? isAscending = true, int? pageSize = null, int? pageNumber = null);
        Task<interview_mistake> GetMistakeByIdAsync(int id);
        Task<interview_mistake> CreateMistakeAsync(interview_mistake interviewMistakeDomainModel);
        Task<interview_mistake> UpdateMistakeAsync(int mistakeId, interview_mistake interviewMistakeDomainModel);
        Task<interview_mistake> DeleteMistakeAsync(int mistakeId);
    }
}
