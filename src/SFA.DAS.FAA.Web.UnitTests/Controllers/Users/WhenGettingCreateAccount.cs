using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SFA.DAS.FAA.Application.Queries.User.GetCreateAccountInform;
using SFA.DAS.FAA.Web.AppStart;
using SFA.DAS.FAA.Web.Controllers;
using SFA.DAS.FAA.Web.Infrastructure;
using SFA.DAS.FAA.Web.Models.User;
using System.Security.Claims;

namespace SFA.DAS.FAA.Web.UnitTests.Controllers.Users;

public class WhenGettingCreateAccount
{
    [Test, MoqAutoData]
    public async Task Then_View_Is_Returned(
        Guid candidateId,
        GetInformQueryResult queryResult,
        [Frozen] Mock<IMediator> mediator,
        [Greedy] UserController controller)
    {
        controller.ControllerContext = BuildContext(candidateId);
        queryResult.IsAccountCreated = false;
        mediator.Setup(x => x.Send(It.Is<GetInformQuery>(r => r.CandidateId == candidateId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(queryResult);

        var result = await controller.CreateAccount(string.Empty);

        using var scope = new AssertionScope();
        result.Should().NotBeNull();
        var viewResult = result as ViewResult;
        viewResult.Should().NotBeNull();
    }

    [Test, MoqAutoData]
    public async Task Then_If_Account_Is_Already_Created_Redirect_To_Search(
        Guid candidateId,
        GetInformQueryResult queryResult,
        [Frozen] Mock<IMediator> mediator,
        [Greedy] UserController controller)
    {
        controller.ControllerContext = BuildContext(candidateId);
        queryResult.IsAccountCreated = true;
        mediator.Setup(x => x.Send(It.Is<GetInformQuery>(r => r.CandidateId == candidateId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(queryResult);

        var result = await controller.CreateAccount(string.Empty) as RedirectToRouteResult;

        result.Should().NotBeNull();
        result!.RouteName.Should().Be(RouteNames.ServiceStartDefault);
    }

    [Test]
    [MoqInlineAutoData("/apprenticeship/VAC123")]
    [MoqInlineAutoData("/search?keyword=dev&page=2")]
    public async Task Then_Local_ReturnUrl_Is_Cached(
        string returnUrl,
        Guid candidateId,
        GetInformQueryResult queryResult,
        [Frozen] Mock<IMediator> mediator,
        [Frozen] Mock<ICacheStorageService> cache,
        [Greedy] UserController controller)
    {
        controller.ControllerContext = BuildContext(candidateId);
        queryResult.IsAccountCreated = false;
        mediator.Setup(x => x.Send(It.Is<GetInformQuery>(r => r.CandidateId == candidateId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(queryResult);

        var result = await controller.CreateAccount(returnUrl);

        result.Should().BeOfType<ViewResult>();
        cache.Verify(x => x.Set(It.Is<string>(k => IsReturnUrlKey(k)), returnUrl), Times.Once);
    }

    [Test]
    [MoqInlineAutoData("https://hackz.example")]
    [MoqInlineAutoData("http://hackz.example")]
    [MoqInlineAutoData("//hackz.example")]
    [MoqInlineAutoData("/\\hackz.example")]
    [MoqInlineAutoData("javascript:alert(1)")]
    public async Task Then_NonLocal_ReturnUrl_Is_Not_Cached(
        string returnUrl,
        Guid candidateId,
        GetInformQueryResult queryResult,
        [Frozen] Mock<IMediator> mediator,
        [Frozen] Mock<ICacheStorageService> cache,
        [Greedy] UserController controller)
    {
        controller.ControllerContext = BuildContext(candidateId);
        queryResult.IsAccountCreated = false;
        mediator.Setup(x => x.Send(It.Is<GetInformQuery>(r => r.CandidateId == candidateId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(queryResult);

        var result = await controller.CreateAccount(returnUrl);

        result.Should().BeOfType<ViewResult>();
        cache.Verify(x => x.Set(It.Is<string>(k => IsReturnUrlKey(k)), It.IsAny<string>()), Times.Never);
    }

    [Test]
    [MoqInlineAutoData("/apprenticeship/VAC123")]
    [MoqInlineAutoData("/search?keyword=dev&page=2")]
    public async Task Then_Local_Cached_ReturnUrl_Is_Redirected_To(
        string cachedUrl,
        Guid candidateId,
        [Frozen] Mock<ICacheStorageService> cache,
        [Greedy] UserController controller)
    {
        controller.ControllerContext = BuildContext(candidateId);
        cache.Setup(x => x.Get<string>(It.Is<string>(k => IsReturnUrlKey(k)))).ReturnsAsync(cachedUrl);
        var model = new ConfirmAccountDetailsViewModel { JourneyPath = UserJourneyPath.CreateAccount };

        var result = await controller.ConfirmYourAccountDetails(model);

        result.Should().BeOfType<RedirectResult>()
            .Which.Url.Should().Be(cachedUrl);
    }

    [Test]
    [MoqInlineAutoData("https://hackz.example")]
    [MoqInlineAutoData("http://hackz.example")]
    [MoqInlineAutoData("//hackz.example")]
    [MoqInlineAutoData("/\\hackz.example")]
    [MoqInlineAutoData("/\t/hackz.example")]
    [MoqInlineAutoData("javascript:alert(1)")]
    public async Task Then_NonLocal_Cached_ReturnUrl_Redirects_To_ServiceStart(
        string cachedUrl,
        Guid candidateId,
        [Frozen] Mock<ICacheStorageService> cache,
        [Greedy] UserController controller)
    {
        controller.ControllerContext = BuildContext(candidateId);
        cache.Setup(x => x.Get<string>(It.Is<string>(k => IsReturnUrlKey(k)))).ReturnsAsync(cachedUrl);
        var model = new ConfirmAccountDetailsViewModel { JourneyPath = UserJourneyPath.CreateAccount };

        var result = await controller.ConfirmYourAccountDetails(model);

        result.Should().BeOfType<RedirectToRouteResult>()
            .Which.RouteName.Should().Be(RouteNames.ServiceStartDefault);
    }

    [Test, MoqAutoData]
    public async Task Then_No_Cached_ReturnUrl_Redirects_To_ServiceStart(
        Guid candidateId,
        [Frozen] Mock<ICacheStorageService> cache,
        [Greedy] UserController controller)
    {
        controller.ControllerContext = BuildContext(candidateId);
        cache.Setup(x => x.Get<string>(It.Is<string>(k => IsReturnUrlKey(k)))).ReturnsAsync((string?)null);
        var model = new ConfirmAccountDetailsViewModel { JourneyPath = UserJourneyPath.CreateAccount };

        var result = await controller.ConfirmYourAccountDetails(model);

        result.Should().BeOfType<RedirectToRouteResult>()
            .Which.RouteName.Should().Be(RouteNames.ServiceStartDefault);
    }

    [Test, MoqAutoData]
    public async Task Then_Cached_ReturnUrl_Is_Removed_Even_When_Unsafe(
        Guid candidateId,
        [Frozen] Mock<ICacheStorageService> cache,
        [Greedy] UserController controller)
    {
        controller.ControllerContext = BuildContext(candidateId);
        cache.Setup(x => x.Get<string>(It.Is<string>(k => IsReturnUrlKey(k)))).ReturnsAsync("https://hackz.example");
        var model = new ConfirmAccountDetailsViewModel { JourneyPath = UserJourneyPath.CreateAccount };

        await controller.ConfirmYourAccountDetails(model);

        cache.Verify(x => x.Remove(It.Is<string>(k => IsReturnUrlKey(k))), Times.Once);
    }

    private static ControllerContext BuildContext(Guid candidateId) => new()
    {
        HttpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(new List<Claim>
            {
                new(CustomClaims.CandidateId, candidateId.ToString()),
            }))
        }
    };

    private static bool IsReturnUrlKey(string key) =>
        key.EndsWith($"{CacheKeys.CreateAccountReturnUrl}");
}