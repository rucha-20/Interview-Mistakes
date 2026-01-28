using AutoMapper;
using InterviewMistakes.DTOs;
using InterviewMistakes.Models;
using InterviewMistakes.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InterviewMistakes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MistakeTypeController : ControllerBase
    {
        private readonly AppDbContext dbContext;
        private readonly IMistakeTypeRepo MistakeTypeRepo;
        private readonly IMapper autoMapper;
        public MistakeTypeController(AppDbContext dbContext, IMistakeTypeRepo MistakeTypeRepo, IMapper automapper)
        {
            this.dbContext = dbContext;
            this.MistakeTypeRepo = MistakeTypeRepo;
            this.autoMapper = automapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMistakeTypes()
        {
            var mistakeTypes = await MistakeTypeRepo.GetAllAsync();
            var mistakeTypeDTOList = autoMapper.Map<List<MistakeTypeDTO>>(mistakeTypes);
            return Ok(mistakeTypeDTOList);
        }

        [HttpGet]
        [Route("{mistakeTypeId:int}")]
        public async Task<IActionResult> GetMistakeTypeById([FromRoute] int mistakeTypeId)
        {
            var mistakeType = await MistakeTypeRepo.GetMistakeTypeByIdAsync(mistakeTypeId);
            if (mistakeType == null)
            {
                return NotFound();
            }
            var mistakeTypeDTO = autoMapper.Map<MistakeTypeDTO>(mistakeType);

            return Ok(mistakeTypeDTO);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMistakeType([FromBody] CreateMistakeTypeDTO MistakeTypeDTO)
        {

            var MistakeTypeDomainModel = autoMapper.Map<mistake_type>(MistakeTypeDTO);

            MistakeTypeDomainModel = await MistakeTypeRepo.CreateMistakeTypeAsync(MistakeTypeDomainModel);

            var mistakeTypeDTO = autoMapper.Map<MistakeTypeDTO>(MistakeTypeDomainModel);

            return CreatedAtAction(nameof(GetMistakeTypeById), new { mistakeTypeId = MistakeTypeDomainModel.pk_mistake_type_id }, mistakeTypeDTO);
        }
    }
}
