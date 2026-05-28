using HelpDesk.Results.CustomResults;
using HelpDesk.Results.Services;
using System.Net.Mime;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ITicketRepository, InMemoryTicketRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/error/exception");
}

app.UseStatusCodePagesWithReExecute("/error/status/{0}");

app.MapGet("/", () => Results.Extensions.Html("""
    <html>
      <head><title>HelpDesk.Results</title></head>
      <body>
        <h1>HelpDesk.Results</h1>
        <p>Учебный сервис заявок для проверки обработки ошибок и Results API.</p>
        <ul>
          <li><a href="/about/text">/about/text</a></li>
          <li><a href="/about/content">/about/content</a></li>
          <li><a href="/api/tickets">/api/tickets</a></li>
          <li><a href="/api/tickets/1">/api/tickets/1</a></li>
          <li><a href="/api/tickets/999">/api/tickets/999</a></li>
          <li><a href="/api/tickets/create?title=Printer&amp;priority=2">/api/tickets/create?title=Printer&amp;priority=2</a></li>
          <li><a href="/status/unauthorized">/status/unauthorized</a></li>
          <li><a href="/status/forbidden">/status/forbidden</a></li>
          <li><a href="/status/custom/418">/status/custom/418</a></li>
          <li><a href="/redirect/old-tickets">/redirect/old-tickets</a></li>
          <li><a href="/redirect/ticket/1">/redirect/ticket/1</a></li>
          <li><a href="/files/readme">/files/readme</a></li>
          <li><a href="/throw">/throw</a></li>
          <li><a href="/unknown">/unknown</a></li>
        </ul>
      </body>
    </html>
    """));

app.MapGet("/about/text", () =>
    Results.Text("HelpDesk.Results returns plain text through Results.Text()."));

app.MapGet("/about/content", () =>
    Results.Content(
        "HelpDesk.Results returns explicit text/plain content with UTF-8 charset.",
        "text/plain; charset=utf-8"));

app.MapGet("/api/tickets", (ITicketRepository repository) =>
    Results.Json(repository.GetAll()));

app.MapGet("/api/tickets/{id:int}", (int id, ITicketRepository repository) =>
{
    var ticket = repository.GetById(id);

    return ticket is null
        ? Results.NotFound(new { message = $"Ticket {id} not found." })
        : Results.Ok(ticket);
}).WithName("ticket-details");

app.MapGet("/api/tickets/create", (string? title, int priority, ITicketRepository repository) =>
{
    if (string.IsNullOrWhiteSpace(title))
    {
        return Results.BadRequest(new { message = "Query parameter 'title' is required." });
    }

    if (priority is < 1 or > 5)
    {
        return Results.BadRequest(new { message = "Priority must be between 1 and 5." });
    }

    var ticket = repository.Create(title, priority);
    return Results.Created($"/api/tickets/{ticket.Id}", ticket);
});

app.MapGet("/status/unauthorized", () => Results.Unauthorized());

app.MapGet("/status/forbidden", () => Results.StatusCode(StatusCodes.Status403Forbidden));

app.MapGet("/status/custom/{code:int}", (int code) => Results.StatusCode(code));

app.MapGet("/redirect/old-tickets", () => Results.LocalRedirect("/api/tickets"));

app.MapGet("/redirect/ticket/{id:int}", (int id) =>
    Results.RedirectToRoute("ticket-details", new { id }));

app.MapGet("/files/readme", (IWebHostEnvironment environment) =>
{
    var webRoot = environment.WebRootPath
        ?? Path.Combine(environment.ContentRootPath, "wwwroot");
    var readmePath = Path.Combine(webRoot, "files", "readme.txt");

    return Results.File(
        readmePath,
        MediaTypeNames.Text.Plain,
        "helpdesk-readme.txt");
});

app.MapGet("/throw", () =>
{
    throw new InvalidOperationException("Intentional exception for middleware testing.");
});

app.MapGet("/error/exception", () =>
    Results.Json(
        new { status = 500, message = "Server error. The request could not be completed." },
        statusCode: StatusCodes.Status500InternalServerError));

app.MapGet("/error/status/{code:int}", (int code) =>
{
    var message = code switch
    {
        StatusCodes.Status400BadRequest => "Bad request.",
        StatusCodes.Status401Unauthorized => "Authentication is required.",
        StatusCodes.Status403Forbidden => "Access is forbidden.",
        StatusCodes.Status404NotFound => "The requested resource was not found.",
        StatusCodes.Status418ImATeapot => "Custom status 418 returned by Results.StatusCode().",
        _ => $"HTTP error {code}."
    };

    return Results.Json(new { status = code, message }, statusCode: code);
});

app.Run();
