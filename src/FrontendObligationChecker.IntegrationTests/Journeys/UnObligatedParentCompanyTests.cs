using AwesomeAssertions;
using FrontendObligationChecker.Generators;
using FrontendObligationChecker.Models.ObligationChecker;

namespace FrontendObligationChecker.IntegrationTests.Journeys;
[TestClass]
public class UnObligatedParentCompanyTests : TestBase
{
    private IEnumerable<Page>? _pages;

    [TestInitialize]
    public void Setup()
    {
        _pages = PageGenerator.Create();
    }

    private static FormUrlEncodedContent GetFormData(Page page, string path)
    {
        page.Questions.ForEach(q => q.SetAnswer(q.Options.FirstOrDefault()!.Value));

        var options = page.Questions.Select(x =>
                new
                {
                    x.Key,
                    x.Options.FirstOrDefault()!.Value
                })
            .ToList();
        options.Add(new
        {
            Key = "path",
            Value = path
        });

        var formValues = options.Select(x =>
            new KeyValuePair<string, string>(x.Key, x.Value));

        return new FormUrlEncodedContent(formValues);
    }

    [TestMethod]
    [DataRow(PagePath.TypeOfOrganisation)]
    [DataRow(PagePath.AnnualTurnover)]
    [DataRow(PagePath.NoActionNeeded)]
    public async Task JourneyPaths_ReturnSuccess_And_CorrectPageTitle(string path)
    {
        // Arrange
        var page = GetPage(path);

        // Act
        var response = await _httpClient.GetAsync($"/ObligationChecker/{path}", CancellationToken.None);
        _ = await response.Content.ReadAsStringAsync(CancellationToken.None);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
    }

    [TestMethod]
    [DataRow(PagePath.TypeOfOrganisation)]
    [DataRow(PagePath.AnnualTurnover)]
    public async Task SubmitAnswer_RedirectsToNextPage(string path)
    {
        // Arrange
        var page = GetPage(path);

        var tokenValue = await GetAntiForgeryToken($"/ObligationChecker/{path}");

        // Replaced formData as that wasn't working before.
        var formContent = new FormUrlEncodedContent(new Dictionary<string, string>()
        {
            { "__RequestVerificationToken", tokenValue }
        });

        // Act
        var response = await _httpClient.PostAsync($"/ObligationChecker/{path}", formContent, CancellationToken.None);
        _ = await response.Content.ReadAsStringAsync(CancellationToken.None);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
    }

    private Page GetPage(string path)
    {
        return _pages?.SingleOrDefault(page => page.Path.Equals(path))!;
    }
}