namespace Entities.DTO
{
    public class ProjectDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string Description { get; set; }
        public int Year { get; set; }
        public string Category { get; set; }
        public string Label { get; set; }
        public string ArtTheme { get; set; }
        public string MockType { get; set; }
        public string MockText { get; set; }
        public string MockSubText { get; set; }
        public string VideoUrl { get; set; }
        public string Duration { get; set; }
        public bool IsFeatured { get; set; }
        public int DisplayOrder { get; set; }
    }
}
