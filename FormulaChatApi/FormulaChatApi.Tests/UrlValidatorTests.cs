using AwesomeAssertions;
using FormulaChatApi.Services;
using FormulaChatApi.Services.UrlValidation;

namespace FormulaChatApi.Tests;

public class UrlValidatorTests
{
    private readonly IUrlValidationService _sut;
    
    public UrlValidatorTests()
    {
        _sut = new UrlValidationService();
    }

    [Fact]
    public void IsValidUrl_WithValidUrl_IsTrue()
    {
        // Arrange
        var url = "https://valid-url.com";

        // Act
        var result = _sut.IsValidUrl(url);

        // Assert
        result.Should().BeTrue();
    }
    
    [Theory]
    [InlineData("http://goog")]
    [InlineData("1")]
    public void IsValidUrl_WithInvalidUrl_IsFalse(string url)
    {
        // Act
        var result = _sut.IsValidUrl(url);

        // Assert
        result.Should().BeFalse();
    }
}