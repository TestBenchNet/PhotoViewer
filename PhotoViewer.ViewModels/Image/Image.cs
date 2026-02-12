using PhotoViewer.Abstractions.Image;
using PhotoViewer.Abstractions.Location;
using PhotoViewer.Abstractions.Source;

namespace PhotoViewer.ViewModels.Image;

public class Image : IImage
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public DateTime? DateTaken { get; set; }
    public IPhotographer? Photographer { get; set; }
    public ILocation? Location { get; set; }
}