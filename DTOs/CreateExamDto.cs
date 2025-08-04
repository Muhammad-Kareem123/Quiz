namespace Exam_Api_v2.DTOs
{
    // DTOs/ExamDto.cs
    public class CreateExamDto
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime? EndAt { get; set; }
        public List<CreateQuestionDto> Questions { get; set; }
    }

}
