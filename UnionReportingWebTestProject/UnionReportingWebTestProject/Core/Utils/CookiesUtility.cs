using OpenQA.Selenium;

namespace UnionReportingWebTestProject.Core.Utils;

public static class CookiesUtility
{
    public static Cookie GetCookie(string tokenKey, string token, string domain, string path, DateTime? expires)
    {
        return new Cookie
        (
            tokenKey,
            token,
            domain,
            path,
            expires
        );
    }
}