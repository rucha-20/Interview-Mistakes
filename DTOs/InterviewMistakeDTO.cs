using InterviewMistakes.Models;
using System.ComponentModel.DataAnnotations;

namespace InterviewMistakes.DTOs
{
    public class InterviewMistakeDTO
    {
        public int pk_interview_mistakes_id { get; set; }

        [Required]
        [MaxLength(50)]
        public string company { get; set; }
        public string? interview_date { get; set; }
        
        [Required]
        [MaxLength(1000)]
        public string question { get; set; }

        [MaxLength(1000)]
        public string? your_answer { get; set; }

        [MaxLength(1000)]
        public string? improvement_needed { get; set; }
        //public int? fk_mistake_type_id { get; set; }
        //public int? fk_difficulty_level_id { get; set; }

        [MaxLength(1000)]
        public string? narration { get; set; }
        public MistakeTypeDTO mistakeTypeDto { get; set; }
        public DifficultyLevelDTO difficultyLevelDTO { get; set; }
    }

    public class CreateInterviewMistakeDTO
    {
        [Required]
        [MaxLength(50)]
        public string company { get; set; }
        public string? interview_date { get; set; }

        [MaxLength(1000)]
        public string question { get; set; }

        [MaxLength(1000)]
        public string? your_answer { get; set; }

        [MaxLength(1000)]
        public string? improvement_needed { get; set; }
        public int? fk_mistake_type_id { get; set; }
        public int? fk_difficulty_level_id { get; set; }

        [MaxLength(1000)]
        public string? narration { get; set; }
    }
}
