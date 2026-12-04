using MediatR;
using SFA.DAS.FAA.Domain.Interfaces;
using SFA.DAS.FAA.Domain.User;

namespace SFA.DAS.FAA.Application.Queries.User.GetCandidatePostcodeAddress;

public class GetCandidatePostcodeAddressQueryHandler(IApiClient apiClient) : IRequestHandler<GetCandidatePostcodeAddressQuery, GetCandidatePostcodeAddressQueryResult>
{
    public async Task<GetCandidatePostcodeAddressQueryResult> Handle(GetCandidatePostcodeAddressQuery request, CancellationToken cancellationToken)
    {
        return await apiClient.Get<GetCandidatePostcodeAddressApiResponse>(new GetCandidatePostcodeAddressApiRequest(request.Postcode));
    }
}
