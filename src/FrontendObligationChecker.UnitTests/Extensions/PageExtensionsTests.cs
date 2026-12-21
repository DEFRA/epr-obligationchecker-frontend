namespace FrontendObligationChecker.UnitTests.Extensions;

using AwesomeAssertions;
using FrontendObligationChecker.Extensions;
using FrontendObligationChecker.Models.ObligationChecker;
using FrontendObligationChecker.Models.Session;

[TestClass]
public class PageExtensionsTests
{
    [TestMethod]
    public void ToSessionPage_CopiesPathIndexAndQuestionAnswers()
    {
        // Arrange
        var page = new Page
        {
            Path = PagePath.TypeOfOrganisation,
            Index = 10,
            Questions = new List<Question>
            {
                new() { Key = QuestionKey.TypeOfOrganisation, Answer = "parent", Title = "Not copied" },
                new() { Key = "second-question", Answer = "yes" }
            }
        };

        // Act
        var result = page.ToSessionPage();

        // Assert
        result.Should().BeEquivalentTo(new SessionPage
        {
            Path = PagePath.TypeOfOrganisation,
            Index = 10,
            Questions = new List<SessionQuestion>
            {
                new() { Key = QuestionKey.TypeOfOrganisation, Answer = "parent" },
                new() { Key = "second-question", Answer = "yes" }
            }
        });
    }

    [TestMethod]
    public void ToSessionPage_PageWithNoQuestions_ReturnsEmptyQuestions()
    {
        // Arrange
        var page = new Page { Path = PagePath.TypeOfOrganisation, Index = 10 };

        // Act
        var result = page.ToSessionPage();

        // Assert
        result.Questions.Should().BeEmpty();
    }
}
