using Moq;
using Xunit;
using PhotoViewer.Abstractions.Image;
using PhotoViewer.Abstractions.Location;
using PhotoViewer.Abstractions.Source;
using System;

namespace PhotoViewer.Test.Unit;

public class ImageTests
{
    [Fact]
    public void Title_GetterAndSetter_WorksCorrectly()
    {
        // Arrange
        var image = new PhotoViewer.ViewModels.Image.Image();
        var expectedTitle = "Sample Title";

        // Act
        image.Title = expectedTitle;

        // Assert
        Assert.Equal(expectedTitle, image.Title);
    }

    [Fact]
    public void Description_GetterAndSetter_WorksCorrectly()
    {
        // Arrange
        var image = new PhotoViewer.ViewModels.Image.Image();
        var expectedDescription = "Sample Description";

        // Act
        image.Description = expectedDescription;

        // Assert
        Assert.Equal(expectedDescription, image.Description);
    }

    [Fact]
    public void DateTaken_GetterAndSetter_WorksCorrectly()
    {
        // Arrange
        var image = new PhotoViewer.ViewModels.Image.Image();
        var expectedDate = new DateTime(2023, 1, 1);

        // Act
        image.DateTaken = expectedDate;

        // Assert
        Assert.Equal(expectedDate, image.DateTaken);
    }

    [Fact]
    public void Photographer_GetterAndSetter_WorksCorrectly()
    {
        // Arrange
        var image = new PhotoViewer.ViewModels.Image.Image();
        var mockPhotographer = new Mock<IPhotographer>();

        // Act
        image.Photographer = mockPhotographer.Object;

        // Assert
        Assert.Equal(mockPhotographer.Object, image.Photographer);
    }

    [Fact]
    public void Location_GetterAndSetter_WorksCorrectly()
    {
        // Arrange
        var image = new PhotoViewer.ViewModels.Image.Image();
        var mockLocation = new Mock<ILocation>();

        // Act
        image.Location = mockLocation.Object;

        // Assert
        Assert.Equal(mockLocation.Object, image.Location);
    }
}