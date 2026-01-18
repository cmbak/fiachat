using FormulaChatApi.Services;
using FormulaChatApi.Services.Interfaces;
using NSubstitute;

namespace FormulaChatApi.Tests;

public class PublishedDocumentsServiceTests
{
    private readonly IPublishedDocumentsService _sut;
    private readonly HttpClient _client;

    public PublishedDocumentsServiceTests()
    {
        _client = Substitute.For<HttpClient>();
        _sut = new PublishedDocumentsService(_client);
    }
    
    [Fact]
    public void ParseTimeToUtc_WithCETTime_ParsesToUtc()
    {
        // Arrange
        var time = "05.10.20 10:44";
        var timeZone = "CET";
        
        // Act
        var utcTime = _sut.ParseTimeToUtc(time, timeZone);

        // Assert
        Assert.Equal(utcTime, new DateTimeOffset(2020, 10, 5, 10, 44, 0, TimeSpan.FromHours(1)));
    }

    [Fact]
    public void ParseTimeToUtc_WithNotCETTime_ThrowsFormatException()
    {
        // Arrange
        var time = "05.10.20 10:44";
        var timeZone = "BST";
        
        // Act/Assert
        Assert.Throws<FormatException>(() => _sut.ParseTimeToUtc(time, timeZone));
    }
    
    // TODO chunk tests
    // TODO Extract chunk tests
}