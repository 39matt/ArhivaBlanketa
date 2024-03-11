namespace backend.Entities
{
    public class Blanket
    {
        public int Id { get; set; }
        [Required]
        public string Type { get; set; }
        [Required]
        public int Year { get; set; }
        [Required]
        public string Term { get; set; }
        [Required]
        public string DocumentUrl { get; set; }
        [Required]
        [DefaultValue(false)]
        public bool Approved { get; set; }

        [ForeignKey("Course")]
        public int CourseId { get; set; }
        public Course Course { get; set; }


        [JsonIgnore]
        public IList<Question> Questions { get; set; }


    }
}