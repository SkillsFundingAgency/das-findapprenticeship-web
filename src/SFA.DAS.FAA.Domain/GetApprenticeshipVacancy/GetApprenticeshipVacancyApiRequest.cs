using System.Web;
using Microsoft.AspNetCore.WebUtilities;
using SFA.DAS.FAA.Domain.Interfaces;

namespace SFA.DAS.FAA.Domain.GetApprenticeshipVacancy;

public class GetApprenticeshipVacancyApiRequest(string vacancyReference, string? candidateId) : IGetApiRequest
{
    public string GetUrl => QueryHelpers.AddQueryString($"vacancies/{HttpUtility.UrlEncode(vacancyReference)}", "candidateId", candidateId ?? string.Empty);
}