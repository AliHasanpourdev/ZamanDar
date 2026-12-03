using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using ZamanDar.Application.Common.Behaviours;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Application.WeatherForecasts.Queries.GetWeatherForecasts;

namespace ZamanDar.Application.UnitTests.Common.Behaviours;

public class RequestLoggerTests
{
    private Mock<ILogger<GetWeatherForecastsQuery>> _logger = null!;
    private Mock<IUser> _user = null!;
    private Mock<IIdentityService> _identityService = null!;

    [SetUp]
    public void Setup()
    {
        _logger = new Mock<ILogger<GetWeatherForecastsQuery>>();
        _user = new Mock<IUser>();
        _identityService = new Mock<IIdentityService>();
    }

    [Test]
    public async Task ShouldCallGetUserNameAsyncOnceIfAuthenticated()
    {
        _user.Setup(x => x.Id).Returns(Guid.NewGuid().ToString());

        var requestLogger = new LoggingBehaviour<GetWeatherForecastsQuery>(_logger.Object, _user.Object, _identityService.Object);

        await requestLogger.Process(new GetWeatherForecastsQuery(), new CancellationToken());

        _identityService.Verify(i => i.GetUserNameAsync(It.IsAny<string>()), Times.Once);
    }

    [Test]
    public async Task ShouldNotCallGetUserNameAsyncOnceIfUnauthenticated()
    {
        var requestLogger = new LoggingBehaviour<GetWeatherForecastsQuery>(_logger.Object, _user.Object, _identityService.Object);

        await requestLogger.Process(new GetWeatherForecastsQuery(), new CancellationToken());

        _identityService.Verify(i => i.GetUserNameAsync(It.IsAny<string>()), Times.Never);
    }
}
