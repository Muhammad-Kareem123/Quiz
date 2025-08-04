namespace Exam_Api_v2.DTOs
{
    public class QuizUpdateDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime EndAt { get; set; }
    }
}
