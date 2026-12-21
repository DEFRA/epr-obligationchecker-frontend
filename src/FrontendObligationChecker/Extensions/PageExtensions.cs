namespace FrontendObligationChecker.Extensions;

using Models.ObligationChecker;
using Models.Session;

public static class PageExtensions
{
    public static SessionPage ToSessionPage(this Page page) => new()
    {
        Path = page.Path,
        Index = page.Index,
        Questions = page.Questions
            .Select(question => new SessionQuestion { Key = question.Key, Answer = question.Answer })
            .ToList()
    };
}
