# Практическая работа 6. CampusHub.ConfigCenter

## Проверочные маршруты

- `/` - стартовая HTML-страница со ссылками.
- `/config/raw` - чтение значений через `IConfiguration`.
- `/config/section/portal` - чтение секции `Portal` через `GetSection()`.
- `/config/tree?section=Portal` - рекурсивный вывод секции через `GetChildren()`.
- `/config/connection` - строка `DefaultConnection` через `GetConnectionString()`.
- `/config/providers` - реальные провайдеры из `IConfigurationRoot.Providers`.
- `/config/custom` - значения из собственного `TextConfigurationProvider`.
- `/config/bind` - привязка секции `Portal` к `PortalOptions` через `Bind()`.
- `/config/options` - значения из `IOptions<PortalOptions>` и `IOptions<NotificationOptions>`.
- `/config/effective` - итоговые конфликтующие значения и пояснение приоритета.

## Порядок источников конфигурации

В `Program.cs` источники подключены в таком порядке:

1. `appsettings.json`.
2. `appsettings.{Environment}.json`.
3. `portal.xml`.
4. `notifications.ini`.
5. `customsettings.txt` через собственный `AddTextFile()`.
6. `AddInMemoryCollection()`.
7. `AddEnvironmentVariables()`.
8. `AddCommandLine(args)`.

Если один и тот же ключ встречается в нескольких источниках, итоговым становится значение из источника, добавленного позже.

## Конфликты ключей

- `Portal:Title` есть в `appsettings.json`, `appsettings.Development.json` и `commandLineArgs`. При запуске через профиль `http` побеждает command line: `CampusHub CLI Portal`.
- `Portal:SupportEmail` есть в `appsettings.json` и в переменной среды `Portal__SupportEmail`. Побеждает переменная среды: `env-support@campushub.local`.
- `Notifications:Sender` есть в `notifications.ini` и in-memory коллекции. Побеждает in-memory значение: `memory-notify@campushub.local`.

## Bind/Get и IOptions

`Bind()` и `Get<T>()` создают объект из текущего снимка секции конфигурации в месте вызова. `IOptions<T>` регистрируется в DI через `Configure<T>()` и позволяет получать типизированные настройки в endpoint, сервисах и middleware.

## Собственный провайдер

`customsettings.txt` хранит пары строк: первая строка - ключ конфигурации, следующая строка - значение. `TextConfigurationProvider` читает файл, собирает словарь ключей и передает его в стандартный механизм `IConfiguration`.

## Заголовки middleware

`PortalHeaderMiddleware` получает `IOptions<PortalOptions>` и добавляет к каждому ответу заголовки `X-Portal-Title` и `X-Portal-Semester`.
