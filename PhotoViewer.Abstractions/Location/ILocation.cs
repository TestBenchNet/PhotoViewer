namespace PhotoViewer.Abstractions.Location;

public interface ILocation
{
    int Id { get; set; }
    string Name { get; set; }
    string Address { get; set; }
    string City { get; set; }
    string State { get; set; }
    string Country { get; set; }
    string PostalCode { get; set; }
    double Latitude { get; set; }
    double Longitude { get; set; }
}