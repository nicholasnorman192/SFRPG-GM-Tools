using GmTools.Application.Common.Behaviors;
using GmTools.Application.Common.Interfaces;
using GmTools.Core.Charters.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace GmTools.UnitTests.Common.Behaviors;

public class RequestLoggerTests
{
	private Mock<ILogger<GetChartersForUserRequest>> logger = null!;
	private Mock<IUser> user = null!;
	private Mock<IIdentityService> identityService = null!;

	[SetUp]
	public void Setup()
	{
		logger = new Mock<ILogger<GetChartersForUserRequest>>();
		user = new Mock<IUser>();
		identityService = new Mock<IIdentityService>();
	}

	[Test]
	public async Task ShouldCallGetUserNameAsyncOnceIfAuthenticated()
	{
		user.Setup(x => x.ID).Returns(Guid.NewGuid().ToString());

		var requestLogger = new LoggingBehaviour<GetChartersForUserRequest>(logger.Object, user.Object, identityService.Object);

		await requestLogger.Process(new GetChartersForUserRequest(user.Object.ID!), new CancellationToken());

		identityService.Verify(i => i.GetUserNameAsync(It.IsAny<string>()), Times.Once);
	}

	[Test]
	public async Task ShouldNotCallGetUserNameAsyncOnceIfUnauthenticated()
	{
		var requestLogger = new LoggingBehaviour<GetChartersForUserRequest>(logger.Object, user.Object, identityService.Object);

		await requestLogger.Process(new GetChartersForUserRequest(user.Object.ID!), new CancellationToken());

		identityService.Verify(i => i.GetUserNameAsync(It.IsAny<string>()), Times.Never);
	}
}
