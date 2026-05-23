public class PromptHistory
{
    public int Id { get; set; }
    public required string Prompt { get; set; }
    public required string Response { get; set; }
    public DateTime CreatedAt { get; set; }
}