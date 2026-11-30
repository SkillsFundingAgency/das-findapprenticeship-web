using Microsoft.AspNetCore.WebUtilities;
using SFA.DAS.FAA.Domain.Interfaces;

namespace SFA.DAS.FAA.Domain.LocationsBySearch;

public class GetLocationsBySearchApiRequest(string searchTerm) : IGetApiRequest
{
    public string GetUrl => QueryHelpers.AddQueryString("locations/searchbylocation", "searchTerm", searchTerm);
}