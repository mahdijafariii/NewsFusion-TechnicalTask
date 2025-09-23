using System.ComponentModel.DataAnnotations;

public class ImportArticlesFormDto
{
    [Required]
    public IFormFile File { get; set; } = null!;
}


