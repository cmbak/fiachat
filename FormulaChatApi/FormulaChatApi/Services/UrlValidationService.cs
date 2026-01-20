using System.Text.RegularExpressions;
using FormulaChatApi.Services.Interfaces;

namespace FormulaChatApi.Services;

public class UrlValidationService : IUrlValidationService
{
    public bool IsValidUrl(string url)
    {
        var pattern = @"[(http(s)?):\/\/(www\.)?a-zA-Z0-9@:%._\+~#=\-]{2,256}\.[a-z]{2,6}\b([-a-zA-Z0-9@:%_\+.~#?&//=]*)";
        return Regex.IsMatch(url, pattern);
    }
}