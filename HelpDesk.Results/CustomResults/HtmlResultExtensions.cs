namespace HelpDesk.Results.CustomResults;

public static class HtmlResultExtensions
{
    public static IResult Html(this IResultExtensions extensions, string html)
    {
        return new HtmlResult(html);
    }
}
