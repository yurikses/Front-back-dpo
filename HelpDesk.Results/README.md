# Практическая работа 7-8. HelpDesk.Results

## Проверочные маршруты

- `/` - HTML-страница через собственный `HtmlResult`.
- `/about/text` - простой текст через `Results.Text()`.
- `/about/content` - текст через `Results.Content()` с явным `Content-Type`.
- `/api/tickets` - список заявок через JSON.
- `/api/tickets/1` - найденная заявка через `Results.Ok()`.
- `/api/tickets/999` - 404 через `Results.NotFound()`.
- `/api/tickets/create?title=Printer&priority=2` - создание заявки через `Results.Created()`.
- `/api/tickets/create?priority=2` - 400 через `Results.BadRequest()`.
- `/status/unauthorized` - 401 через `Results.Unauthorized()`.
- `/status/forbidden` - 403 через `Results.StatusCode(403)`.
- `/status/custom/418` - произвольный статус 418 через `Results.StatusCode()`.
- `/redirect/old-tickets` - локальная переадресация на `/api/tickets`.
- `/redirect/ticket/1` - переадресация на именованный маршрут `ticket-details`.
- `/files/readme` - скачивание `wwwroot/files/readme.txt` через `Results.File()`.
- `/throw` - намеренное исключение для проверки middleware.
- `/unknown` - 404 с понятным JSON через `UseStatusCodePagesWithReExecute()`.

## Порядок middleware

В начале pipeline подключается обработка исключений: в Development используется `UseDeveloperExceptionPage()`, в Production - `UseExceptionHandler("/error/exception")`. После этого подключен `UseStatusCodePagesWithReExecute("/error/status/{0}")`, чтобы штатные HTTP-ошибки вроде 404, 401, 403 и 418 получали понятное тело ответа.

`UseExceptionHandler` и `UseStatusCodePagesWithReExecute` должны находиться до endpoint, потому что они обрабатывают результат дальнейшего выполнения pipeline.

## Исключения и HTTP-ошибки

Исключение - это аварийная ситуация внутри кода, например `/throw`. В Production оно превращается в безопасный ответ 500 без stack trace. HTTP-ошибка может быть штатным результатом запроса: не найден id, нет авторизации, запрещен доступ или маршрут отсутствует.

## Results API

`Results.Text()` возвращает простой текст, `Results.Content()` позволяет явно задать тип содержимого, `Results.Json()` и `Results.Ok()` возвращают JSON-данные, `Results.File()` отдает файл с корректным `Content-Type` и именем загрузки. `Results.BadRequest()`, `Results.NotFound()`, `Results.Unauthorized()` и `Results.StatusCode()` задают нужные HTTP-коды.

## Собственный IResult

`HtmlResult` реализует `IResult`, задает `Content-Type: text/html; charset=utf-8` и записывает HTML в ответ. Extension method `Html(this IResultExtensions, string html)` позволяет вызывать его как `Results.Extensions.Html(...)`.
