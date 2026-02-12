using PhotoViewer.Abstractions.Location;
using PhotoViewer.Abstractions.Source;

namespace PhotoViewer.Abstractions.Image;

public interface IImage
{
    DateTime? DateTaken { get; set; }
    string? Description { get; set; }
    int Id { get; set; }
    ILocation? Location { get; set; }
    IPhotographer? Photographer { get; set; }
    string? Title { get; set; }
}