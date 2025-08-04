namespace Exam_Api_v2.DTOs
{
    // DTOs/ExamResponseDto.cs
    public class ExamResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public List<QuestionResponseDto> Questions { get; set; }
    }

}
