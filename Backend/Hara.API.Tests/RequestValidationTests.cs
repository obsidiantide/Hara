using System.ComponentModel.DataAnnotations;
using Hara.API.DTOs;

namespace Hara.API.Tests;

public class RequestValidationTests
{
    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }

    private static CreatePlaceRequest ValidPlace() => new()
    {
        Name = "Maiden Tower",
        Description = "Old City landmark",
        Category = "Landmark",
        MoodTags = new List<string> { "Chill", "Romantic" },
        Latitude = 40.366,
        Longitude = 49.837,
        Rating = 4.7,
        Address = "Old City, Baku, Azerbaijan"
    };

    [Fact]
    public void Register_ValidRequest_Passes()
    {
        var request = new RegisterRequest { Name = "Aysel", Email = "aysel@example.com", Password = "longenough" };
        Assert.Empty(Validate(request));
    }

    [Theory]
    [InlineData("A", "aysel@example.com", "longenough", nameof(RegisterRequest.Name))]
    [InlineData("Aysel", "not-an-email", "longenough", nameof(RegisterRequest.Email))]
    [InlineData("Aysel", "aysel@example.com", "short", nameof(RegisterRequest.Password))]
    public void Register_InvalidField_IsReported(string name, string email, string password, string field)
    {
        var request = new RegisterRequest { Name = name, Email = email, Password = password };
        var results = Validate(request);
        Assert.Contains(results, r => r.MemberNames.Contains(field));
    }

    [Fact]
    public void Login_EmptyPassword_Fails()
    {
        var request = new LoginRequest { Email = "aysel@example.com", Password = "" };
        Assert.Contains(Validate(request), r => r.MemberNames.Contains(nameof(LoginRequest.Password)));
    }

    [Fact]
    public void Place_ValidRequest_Passes()
    {
        Assert.Empty(Validate(ValidPlace()));
    }

    [Theory]
    [InlineData(91, 0, 3)]
    [InlineData(0, -181, 3)]
    [InlineData(0, 0, 5.5)]
    public void Place_OutOfRangeNumbers_Fail(double lat, double lng, double rating)
    {
        var request = ValidPlace();
        request.Latitude = lat;
        request.Longitude = lng;
        request.Rating = rating;
        Assert.NotEmpty(Validate(request));
    }

    [Fact]
    public void Place_EmptyMoodTags_Fail()
    {
        var request = ValidPlace();
        request.MoodTags = new List<string>();
        Assert.Contains(Validate(request), r => r.MemberNames.Contains(nameof(CreatePlaceRequest.MoodTags)));
    }

    [Theory]
    [InlineData("Sleepy")]
    [InlineData("chill")]
    [InlineData("1")]
    public void Place_UnknownMoodTag_Fails(string tag)
    {
        var request = ValidPlace();
        request.MoodTags = new List<string> { tag };
        var result = Assert.Single(Validate(request));
        Assert.Contains(tag, result.ErrorMessage);
    }

    [Fact]
    public void Place_DuplicateMoodTags_Fail()
    {
        var request = ValidPlace();
        request.MoodTags = new List<string> { "Fun", "Fun" };
        Assert.Contains(Validate(request), r => r.ErrorMessage!.Contains("duplicates"));
    }
}
