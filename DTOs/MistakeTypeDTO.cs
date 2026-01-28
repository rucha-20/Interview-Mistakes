using InterviewMistakes.Models;
using System.ComponentModel.DataAnnotations;

namespace InterviewMistakes.DTOs
{
    public class MistakeTypeDTO
    {
            public int pk_mistake_type_id { get; set; }
            public string display_name { get; set; }
    }
    public class CreateMistakeTypeDTO
    {
        public string display_name { get; set; }
    }
}
