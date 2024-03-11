namespace backend.Entities
{
    public class Major
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [JsonIgnore]
        public IList<Course> Courses { get; set; }
    }
}