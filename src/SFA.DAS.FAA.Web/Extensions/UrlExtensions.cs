namespace SFA.DAS.FAA.Web.Extensions;

public static class UrlExtensions
{
    extension(string? url)
    {
        public bool IsSafeReturnUrl() =>
            !string.IsNullOrWhiteSpace(url) &&
            !string.IsNullOrEmpty(url) &&
            url.IsLocalUrl();

        private bool IsLocalUrl()
        {
            if (string.IsNullOrWhiteSpace(url)) return false;

            // Must start with a single '/'
            if (url[0] != '/') return false;

            if (url.Length == 1) return true;

            // Reject "//host" and "/\host" (browsers treat both as protocol-relative)
            if (url[1] == '/' || url[1] == '\\') return false;

            // Reject control characters (tabs/newlines can be stripped by browsers,
            // turning "/\t/hackz.com" into "//hackz.com")
            return url.All(c => !char.IsControl(c));
        }
    }
}