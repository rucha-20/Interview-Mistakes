using System.ComponentModel.DataAnnotations;

namespace InterviewMistakes.Models
{
    public class mistake_type
    {
        [Key]
        public int pk_mistake_type_id { get; set; }
        public string display_name { get; set; }
        public ICollection<interview_mistake> interview_mistakes { get; set; }

    }
}
