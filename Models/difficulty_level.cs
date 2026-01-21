using System.ComponentModel.DataAnnotations;

namespace InterviewMistakes.Models
{
    public class difficulty_level
    {
        [Key]
        public int pk_difficulty_level_id { get; set; }
        public string display_name { get; set; }
        public ICollection<interview_mistake> interview_mistakes { get; set; }

    }
}
