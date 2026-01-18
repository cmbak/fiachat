using FluentAssertions;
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
    
    [Fact]
    public async Task ExtractChunksFromUrlAsync_WithNoUrl_ThrowsException()
    {
        // Arrange
        var url = "";
        
        // Act
        var act = () => _sut.ExtractChunksFromUrlAsync(url);
        
        // Assert
        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]

    public async Task ExtractChunksFromUrlAsync_WithValidUrl_DoesNotThrowException()
    {
        // Arrange
        var url = "https://valid-url.com";
        
        // Act
        var act = () => _sut.ExtractChunksFromUrlAsync(url);
        
        // Assert
        await act.Should().NotThrowAsync();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("1")]
    [InlineData("http://google.")]
    public async Task ExtractChunksFromUrlAsync_WithInvalidUrl_ThrowsException(string invalidUrl)
    {
        // Act
        var act = () => _sut.ExtractChunksFromUrlAsync(invalidUrl);
        
        // Assert
          await act.Should().ThrowAsync<InvalidOperationException>();
    }
    
    // TODO chunk tests
}