using FrontendObligationChecker.Models.Session;
using FrontendObligationChecker.Services.PageService;
using FrontendObligationChecker.Services.Session;

using Microsoft.Extensions.Logging;
using Moq;

namespace FrontendObligationChecker.UnitTests.Helpers;

public static class TestPageService
{
    public static PageService GetPageService()
    {
        var distributedSession = new TestDistributedSession<SessionJourney>();

        var logger = new Mock<ILogger<JourneySession>>();

        var journeySession = new JourneySession(distributedSession, logger.Object);

        return new PageService(journeySession);
    }
}