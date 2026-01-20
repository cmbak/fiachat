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
        var urlValidator = Substitute.For<IUrlValidationService>();
        _sut = new PublishedDocumentsService(_client, urlValidator);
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

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public async Task ExtractChunksFromUrlAsync_WithNullOrEmptyUrl_ThrowsArgumentNullException(string url)
    {
        // Act
        var act = () => _sut.ExtractChunksFromUrlAsync(url);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    [Theory]
    [InlineData("http://google.")]
    [InlineData("1")]
    public async Task ExtractChunksFromUrlAsync_WithInvalidUrl_ThrowsArgumentException(string url)
    {
        // Act
        var act = () => _sut.ExtractChunksFromUrlAsync(url);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>(); 
    }

// TODO chunk tests
}