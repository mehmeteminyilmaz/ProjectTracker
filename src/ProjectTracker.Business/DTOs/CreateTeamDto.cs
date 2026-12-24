namespace ProjectTracker.Business.DTOs
{
    /// <summary>
    /// DTO for creating a new team
    /// </summary>
    public class CreateTeamDto
    {
        public string TeamName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
