using System.Net;
using Signal.Bot.Exceptions;
using Signal.Bot.IntegrationTests.Utils;
using WireMock.Matchers;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Signal.Bot.IntegrationTests.Extensions;

public class RegistrationTests : IntegrationTestBase
{
    [Fact(Timeout = 5000)]
    public async Task RegisterNumber_WithCaptcha_ShouldSendVerificationCode()
    {
        // Arrange
        const string captchaToken = "signal-hcaptcha.xxxxx.registration.yyyyy";

        _mockServer
            .Given(Request.Create()
                .WithPath(MockPath($"/v1/register/{BotNumber}"))
                .UsingPost()
                .WithBody(new JsonMatcher(new
                {
                    captcha = captchaToken,
                    use_voice = false
                })))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.Created)
                .WithHeader("Content-Type", "application/json")
                .WithBody("{}"));

        // Act
        await _client.RegisterNumberAsync(captcha: captchaToken, useVoice: false,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 5000)]
    public async Task VerifyRegistration_WithCode_ShouldComplete()
    {
        // Arrange
        const string verificationCode = "123456";
        const string pin = "1234";

        _mockServer
            .Given(Request.Create()
                .WithPath(MockPath($"/v1/register/{BotNumber}/verify/{verificationCode}"))
                .UsingPost()
                .WithBody(new JsonMatcher(new { pin })))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.Created));

        // Act
        await _client.VerifyNumberAsync(verificationCode, pin,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert: the server answers 201 without a body
        Assert.Single(_mockServer.LogEntries);
    }

    [Theory(Timeout = 5000)]
    [InlineData("123456")]
    [InlineData("not-a-captcha")]
    public async Task RegisterNumber_InvalidCaptcha_ShouldThrowRequestException(string invalidCaptcha)
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(MockPath($"/v1/register/{BotNumber}"))
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.BadRequest)
                .WithBodyAsJson(new { error = "Invalid captcha" }));

        // Act
        var exception = await Assert.ThrowsAsync<RequestException>(() =>
            _client.RegisterNumberAsync(invalidCaptcha, cancellationToken: TestContext.Current.CancellationToken));

        // Assert
        Assert.Multiple(
            () => Assert.Equal(HttpStatusCode.BadRequest, exception.HttpStatusCode),
            () => Assert.Equal("Invalid captcha", exception.Message),
            () => Assert.Single(_mockServer.LogEntries));
    }

    [Fact(Timeout = 5000)]
    public async Task UnregisterDevice_ShouldSucceed()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(MockPath($"/v1/unregister/{BotNumber}"))
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK));

        // Act
        await _client.UnregisterDeviceAsync(cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }
}

