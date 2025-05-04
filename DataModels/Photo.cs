
namespace RetroCollectionService.DataModels;

using System.ComponentModel.DataAnnotations.Schema;

public class Photo
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public string Id { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public string BlobUrl { get; set; } = string.Empty;

    public bool IsPrimary { get; set; }

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}

