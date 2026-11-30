using Microsoft.AspNetCore.WebUtilities;
using SFA.DAS.FAA.Domain.Interfaces;

namespace SFA.DAS.FAA.Domain.User;

public class GetCandidatePostcodeAddressApiRequest(string postcode) : IGetApiRequest
{
    public string GetUrl => QueryHelpers.AddQueryString("users/create-account/postcode-address", "postcode", postcode);
}
