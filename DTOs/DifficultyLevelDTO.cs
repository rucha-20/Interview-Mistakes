using InterviewMistakes.Models;
using System.ComponentModel.DataAnnotations;

namespace InterviewMistakes.DTOs
{
    public class DifficultyLevelDTO
    {
            public int pk_difficulty_level_id { get; set; }
            public string display_name { get; set; }
    }
}
