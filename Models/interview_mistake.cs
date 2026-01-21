using System.ComponentModel.DataAnnotations;

namespace InterviewMistakes.Models
{
    public class interview_mistake
    {
        [Key]
        public int pk_interview_mistakes_id { get; set; }
        public string company { get; set; }
        public DateTime? interview_date { get; set; }
        public string question { get; set; }
        public string? your_answer { get; set; }
        public string? improvement_needed { get; set; }
        public int? fk_mistake_type_id { get; set; }
        public int? fk_difficulty_level_id { get; set; }
        public string? narration { get; set; }
        public int? inserted_by_id { get; set; }
        public DateTime? inserted_when { get; set; }
        public int? updated_by_id { get; set; }
        public DateTime? updated_when { get; set; }
        public mistake_type mistake_type { get; set; }
        public difficulty_level difficulty_level { get; set; }
    }
}
