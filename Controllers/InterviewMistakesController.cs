using AutoMapper;
using InterviewMistakes.CustomeActionFilters;
using InterviewMistakes.DTOs;
using InterviewMistakes.Models;
using InterviewMistakes.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InterviewMistakes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InterviewMistakesController : ControllerBase
    {
        private readonly AppDbContext dbContext;
        private readonly IInterviewMistakesRepo interviewMistakesRepo;
        private readonly IMapper autoMapper;
        public InterviewMistakesController(AppDbContext dbContext, IInterviewMistakesRepo interviewMistakesRepo, IMapper automapper)
        {
            this.dbContext = dbContext;
            this.interviewMistakesRepo = interviewMistakesRepo;
            this.autoMapper = automapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllInterviewMistakesOfStudent(string? filterOn = null, string? filterBy = null, string? sortBy = null, bool? isAscending = true, int? pageSize = null, int? pageNumber = null)
        {
            //string[] mistakesOfStudent = new string[] { "a", "b", "c"};

            //List<interview_mistake> mistakesOfStudent = new List<interview_mistake> { 
            //    new interview_mistake
            //    {
            //        pk_interview_mistakes_id = 1,company = "WA", question = "abcd",
            //    },
            //    new interview_mistake
            //    {
            //        pk_interview_mistakes_id = 2,company = "WS", question = "efgh",
            //    }

            //};

            //var path = dbContext.Database.GetDbConnection().DataSource;


            var mistakesOfStudent = await interviewMistakesRepo.GetAllAsync(filterOn, filterBy, sortBy, isAscending, pageSize, pageNumber);
            var mistakesDTOList = autoMapper.Map<List<InterviewMistakeDTO>>(mistakesOfStudent);
            return Ok(mistakesDTOList);
        }

        [HttpGet]
        [Route("{mistakeId:int}")]
        public async Task<IActionResult> GetMistakeById([FromRoute] int mistakeId)
        {
            var mistake = await interviewMistakesRepo.GetMistakeByIdAsync(mistakeId);
            if (mistake == null)
            {
                return NotFound();
            }
            var mistakesDTO = autoMapper.Map<InterviewMistakeDTO>(mistake);

            return Ok(mistakesDTO);
        }

        [HttpPost]
        public async Task<IActionResult> CreateInteriewMistake([FromBody] CreateInterviewMistakeDTO interviewMistakeDTO)
        {

            var MistakeDomainModel = autoMapper.Map<interview_mistake>(interviewMistakeDTO);

            MistakeDomainModel = await interviewMistakesRepo.CreateMistakeAsync(MistakeDomainModel);

            var mistakesDTO = autoMapper.Map<InterviewMistakeDTO>(MistakeDomainModel);

            return CreatedAtAction(nameof(GetMistakeById), new { mistakeId = MistakeDomainModel.pk_interview_mistakes_id }, mistakesDTO);          
        }

        [HttpPut]
        [Route("{interviewMistakeId:int}")]
        [ValidateModel]
        public async Task<IActionResult> UpdateInteriewMistake([FromRoute] int interviewMistakeId, [FromBody] CreateInterviewMistakeDTO interviewMistakeDTO)
        {

            var MistakeDomainModel = autoMapper.Map<interview_mistake>(interviewMistakeDTO);

            var updatedMistakeDomainModel = await interviewMistakesRepo.UpdateMistakeAsync(interviewMistakeId, MistakeDomainModel);

            var mistakesDTO = autoMapper.Map<InterviewMistakeDTO>(updatedMistakeDomainModel);

            return Ok(mistakesDTO);
        }

        [HttpDelete]
        [Route("{interviewMistakeId:int}")]
        public async Task<IActionResult> DeleteInteriewMistake([FromRoute] int interviewMistakeId)
        {
            var deletedMistakeDomainModel = await interviewMistakesRepo.DeleteMistakeAsync(interviewMistakeId);

            var mistakesDTO = autoMapper.Map<InterviewMistakeDTO>(deletedMistakeDomainModel);

            return Ok(mistakesDTO);

        }
    }
}
