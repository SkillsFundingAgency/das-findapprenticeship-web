using MediatR;
using SFA.DAS.FAA.Domain.Interfaces;
using SFA.DAS.FAA.Domain.User;

namespace SFA.DAS.FAA.Application.Queries.User.GetAddressesByPostcode;

public class GetAddressesByPostcodeQueryHandler(IApiClient apiClient) : IRequestHandler<GetAddressesByPostcodeQuery, GetAddressesByPostcodeQueryResult>
{
    public async Task<GetAddressesByPostcodeQueryResult> Handle(GetAddressesByPostcodeQuery query, CancellationToken cancellationToken)
    {
        var request = new GetAddressesByPostcodeApiRequest(query.CandidateId, query.Postcode);
        var results = await apiClient.Get<GetAddressesByPostcodeApiResponse>(request);

        return results;
    }
}
