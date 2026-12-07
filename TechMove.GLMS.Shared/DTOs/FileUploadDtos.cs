namespace TechMove.GLMS.Shared.DTOs
{
    public class FileUploadResultDto
    {
        public string RelativePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
    }
}
