namespace PhotoViewer.Abstractions.Source;

public interface IPhotographer
{
    int Id { get; set; }
    string Name { get; set; }
    string Bio { get; set; }
    string Website { get; set; }
    string Email { get; set; }
    string PhoneNumber { get; set; }
    string ProfilePictureUrl { get; set; }
}