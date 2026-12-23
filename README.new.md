# Dz1Oris

Учебный репозиторий по дисциплине «ОРИС»: практические работы по C#/.NET — от вёрстки на HTML/CSS и собственного HTTP-сервера на `HttpListener` до мини-ORM, cookie-аутентификации и сетевой игры «Точка» на .NET MAUI.

## Содержание

- [Стек](#стек)
- [Соответствие практикам](#соответствие-практикам)
- [Быстрый старт: HTTP-сервер](#быстрый-старт-http-сервер)
- [Маршруты HTTP-сервера](#маршруты-http-сервера)
- [Тесты](#тесты)
- [DotAndGame («Точка»)](#dotandgame-точка)
- [XProtocol](#xprotocol)
- [Известные ограничения и замечания](#известные-ограничения-и-замечания)

## Стек

- **Платформа:** .NET 8 (`net8.0`) для HTTP-сервера, .NET 9 (`net9.0`) для DotAndGame и XProtocol
- **Клиент:** .NET MAUI (`net9.0-android`, `net9.0-ios`, `net9.0-maccatalyst`, `net9.0-windows10.0.19041.0`)
- **HTTP-сервер:** `HttpListener`, собственный фреймворк с атрибутами маршрутизации и Chain of Responsibility
- **База данных:** ADO.NET (`Microsoft.Data.SqlClient`), собственный мини-ORM
- **Почта:** MailKit / MimeKit
- **Парсинг HTML:** HtmlAgilityPack
- **Тесты:** MSTest

## Соответствие практикам

| № | Практика | Где лежит | Статус и описание |
|---|---|---|---|
| 1 | HTML и CSS. «Страница поиска» + «Документация» (Satisfactory / HTMLKnowledge) | `Homework1/SearchEngine/SearchEngine.html`, `Homework1/Satisfactory/satisfactory.html` | ✅ Страница поиска и страница Satisfactory Wiki. CSS встроен в `<style>` внутри HTML |
| 2 | HttpListener. Практика 1. HTTP-сервер на C#, настройки, прослушивание, страница поиска | `homework2/` (`HttpServer (1).cs`, `Program.cs`, `Settings.cs`, `settings.json`, `SearchEn.html`) | ✅ Чтение `settings.json`, `HttpListener`, бесконечный цикл `GetContextAsync()`, возврат страницы поиска |
| 3 | HttpListener. Практика 2. Статические файлы, заголовки, MIME-типы, 404. Вёрстка Steam / Rockstar | `homework3/frameworks/core/HttpServer.cs`, `homework3/static/` (`SteamLog.html`, `404.html`, `SearchEn.html`) | ✅ Статика из `/static`, `switch` по MIME-типам, страница 404. Вёрстка Steam (Rockstar отсутствует) |
| 4 | HttpListener. Практика 3. Chain of Responsibility: `StaticFilesHandler`, `NotFoundHandler`, рефакторинг | `homework4/frameworks/Handlers/` (`Handlers.cs`, `StaticFileHandler.cs`, `ControllerHandler.cs`), `HttpServer.cs` | ⚠️ Цепочка `StaticFileHandler → ControllerHandler` есть, но `NotFoundHandler` не выделен: 404 выставляется прямо в обработчиках |
| 5 | HttpListener. Практика 4. Маршрутизация, контроллеры, атрибуты, Query и Body, отправка письма | `homework4` (атрибуты `HttpController`, `GET`, `POST`, `FormData`), `Homework5/MyHttpServer/Controlers/SendController.cs`, `SteamController.cs` | ✅ Маршрутизация по атрибутам, параметры из query/URL/тела формы. Отправка письма через MailKit с вложением `ServerZip.zip` |
| 6 | HttpListener. Практика 5. `BaseController`, `IHttpResult`, `HtmlResult`, `JsonResult` | `Homework8/MyHttpServer/frameworks/ControllerBase.cs`, `HttpResponses/IHttpResponseTypeResult.cs`, `HtmlResult.cs`, `JsonResult.cs`; `StatusResult` — в `Controlnaya/` | ✅ Есть (`ControllerBase`, `IHttpResponseTypeResult`). ⚠️ `JsonResult` не применяет переданный `statusCode` к ответу |
| 7 | HttpListener. Практика 6. Выделение Framework в библиотеку классов, HTML-шаблонизатор (условия, циклы) | `Homework6/MiniTemplateEngine/HtmlTemplateRenderer.cs`, `HttpTemplateRenderTestUnit/HtmlTemplateRenderTests.cs` | ⚠️ Шаблонизатор ✅: `${...}`, `$foreach/$endforeach`, `$if/$else/$endif`, вложенность, `&&`/`||`, сравнения. HTTP-фреймворк в отдельную библиотеку классов не вынесен — лежит внутри `MyHttpServer` |
| 8 | HttpListener. Практика 7. MSTest, покрытие фреймворка и шаблонизатора | `Homework8/MyHttpServer.UnitTests/`, `Homework8/HttpTemplateRenderTestUnit/` | ✅ MSTest-тесты для `HttpServer`, `ControllerHandler`, `StaticFileHandler`, атрибутов и настроек; ~74 теста шаблонизатора |
| 9 | HttpListener. Практика 8. ADO.NET, мини-ORM: универсальные INSERT/UPDATE/DELETE + тесты | `Homework8/MiniHttpServer.ORM/` (`IOrmContext.cs`, `OrmContext.cs`), `Homework8/MyHttpServer.UnitTests/OrmTest.cs` | ✅ `SqlConnection`/`SqlCommand`, параметризованные запросы, `GetAllAsync/InsertAsync/UpdateAsync/DeleteAsync`, валидация имён таблиц, интеграционные тесты |
| 10 | HttpListener. Практика 9. Cookie, сеансы, аутентификация, `[Authorize]` | `Homework8/MyHttpServer/Controlers/CookieController.cs`, `AuthController.cs`, `UserController.cs`; `frameworks/Аttributes/AuthorizeAttribute.cs`; `Services/Authentication/UserSessionService.cs` | ✅ Cookie set/get/delete, сессии в памяти с истечением, вход/выход, `[Authorize]` на `UserController.Profile`, проверка `sessionId` в `ControllerHandler` |
| 11 | DotAndGame. Практика 1. Игра «Точка», клиент .NET MAUI / Windows Forms | `Homework12/GameAndDot/` (`MainPage.xaml.cs`, `Graphics/GameFieldDrawable.cs`), `Homework12/DotAndGame.Shared/` (`Player.cs`, `GamePoint.cs`, `GameMessage.cs`) | ✅ Игра «Точка» на .NET MAUI: поле, точки, игроки, ввод касанием. `Homework11` — более ранняя версия (TCP-чат), не игра |
| 12 | DotAndGame. Практика 2. Сетевое взаимодействие через Sockets | `Homework11/GameAndDot.Server/`, `Homework11/GameAndDot/Services/TcpChatClient.cs`; `Homework12/GameAndDot.Server/` (`ServerObject.cs`, `ClientObject.cs`, `GameState.cs`), `Homework12/GameAndDot/Services/TcpChatClient.cs` | ✅ `TcpListener`/`TcpClient`, `NetworkStream`, broadcast, MAUI- и консольный клиенты. В `Homework12` поверх TCP передаётся JSON (`GameMessage`) |
| 13 | DotAndGame. Практика 3. Собственный сетевой протокол XProtocol | `TCPProtocol-master/` (`XProtocol/`, `TCPClient/`, `TCPServer/`, `Test/`) | ⚠️ XProtocol реализован отдельным проектом (`XPacket`, сериализация `XField`, шифрование Rijndael, `XPacketTypeManager`, handshake), но не подключён к `Homework11`/`Homework12`: игра использует JSON поверх TCP |

> `Controlnaya/` — дополнительная контрольная работа (заявки, контроллер `applications`, `GET/POST/PUT`, `StatusResult`, тесты `ApplicationStoreTests`), в список практик не входит.

## Быстрый старт: HTTP-сервер

Актуальная и наиболее полная версия сервера — `Homework8` (там есть ORM, cookie, сессии, `[Authorize]` и шаблонизатор).

Требуется .NET 8 SDK.

```bash
cd Homework8/MyHttpServer
dotnet run
```

При запуске введите `start`. Сервер начнёт слушать адрес из `settings.json`:

```json
{
  "Host": "127.0.0.1",
  "Port": "8888",
  "Path": ""
}
```

Для остановки введите `exit`.

Открыть в браузере: `http://127.0.0.1:8888/SearchEn.html`.

### Как запустить другие версии

```bash
# Практика 1
cd homework2
dotnet run

# Практика 2
cd homework3
dotnet run

# Практика 3–4
cd homework4
dotnet run

# Практика 4–5 (почта, Steam, контроллеры)
cd Homework5/MyHttpServer
dotnet run

# ORM + cookie + сессии + тесты (аналог Homework7)
cd Homework8/MyHttpServer
dotnet run
```

## Маршруты HTTP-сервера

Примеры для `Homework8` (порт по умолчанию `8888`):

| Метод | Маршрут | Назначение |
|---|---|---|
| `GET` | `/SearchEn.html`, `/SteamLog.html`, `/404.html` | Статические файлы из `static/` |
| `GET` | `/auth/login` | HTML-форма входа (`SteamLog.html`) |
| `POST` | `/auth/login` | Проверка логина/пароля, создание сессии и cookie `sessionId` |
| `POST` | `/auth/logout` | Завершение сессии и удаление cookie |
| `GET` | `/auth/html`, `/auth/json` | Примеры `HtmlResult` и `JsonResult` |
| `GET` | `/cookie/set`, `/cookie/get`, `/cookie/delete` | Работа с cookie |
| `GET` | `/user/list` | Список пользователей из БД через ORM и HTML-шаблон |
| `GET` | `/user/insert?id=...&name=...&email=...&age=...` | Добавление пользователя через ORM |
| `GET` | `/user/update?id=...&name=...&email=...&age=...` | Обновление пользователя |
| `GET` | `/user/delete?id=...` | Удаление пользователя |
| `GET` | `/user/profile` | Личный кабинет, требует `[Authorize]` (cookie `sessionId`) |
| `GET` | `/home-work/send?to=...` | Отправка письма через MailKit |
| `GET` | `/steam/send?to=...&hero=...` | Сбор карточек Steam и отправка письма |

Тестовые логин и пароль для `/auth/login` заданы в `Homework8/MyHttpServer/Controlers/AuthController.cs`.

### Примеры запросов

```bash
# Вход (сохраняем cookie в cookie.txt)
curl -c cookie.txt -X POST "http://127.0.0.1:8888/auth/login" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  --data "login=student&password=test123"

# Защищённый маршрут с полученной cookie
curl -b cookie.txt "http://127.0.0.1:8888/user/profile"

# Работа с cookie
curl -c cookie.txt "http://127.0.0.1:8888/cookie/set"
curl -b cookie.txt "http://127.0.0.1:8888/cookie/get"
```

## Тесты

MSTest-проекты:

- `Homework8/MyHttpServer.UnitTests/MyHttpServer.UnitTests.csproj` — HTTP-фреймворк, контроллеры, статические файлы, атрибуты, настройки, ORM
- `Homework8/HttpTemplateRenderTestUnit/HttpTemplateRenderTestUnit.csproj` — HTML-шаблонизатор
- `Homework12/DotAndGame.Server.UnitTests/DotAndGame.Server.UnitTests.csproj` — `GameState`

```bash
dotnet test Homework8/MyHttpServer.UnitTests/MyHttpServer.UnitTests.csproj
dotnet test Homework8/HttpTemplateRenderTestUnit/HttpTemplateRenderTestUnit.csproj
dotnet test Homework12/DotAndGame.Server.UnitTests/DotAndGame.Server.UnitTests.csproj
```

Интеграционные тесты ORM (`OrmTest.cs`) требуют доступный SQL Server. Строка подключения берётся из переменной окружения `ORM_TEST_CONNECTION`, иначе используется значение по умолчанию из теста:

```bash
set ORM_TEST_CONNECTION=Server=localhost,1433;Database=OrisDb;User Id=sa;Password=<password>;Encrypt=True;TrustServerCertificate=True;
```

Таблица `Users` должна существовать (тесты создают и удаляют собственную `TestUsers`).

## DotAndGame («Точка»)

Актуальная версия игры — `Homework12`.

Состав решения `Homework12/DotAndGame.sln`:

- `DotAndGame.Shared` — общие модели: `GameMessage`, `Player`, `GamePoint`
- `GameAndDot.Server` — TCP-сервер (`TcpListener`, порт `8888`), состояние игры `GameState`, цвета игроков, рассылка обновлений
- `GameAndDot` — клиент .NET MAUI: поле (`GameFieldDrawable`), список игроков, ввод касанием
- `GameAndDot.Client.Console` — консольный клиент
- `DotAndGame.Server.UnitTests` — MSTest-тесты `GameState`

Запуск сервера:

```bash
cd Homework12/GameAndDot.Server
dotnet run
```

Запуск MAUI-клиента: открыть `Homework12/DotAndGame.sln` в Visual Studio 2022 с установленной нагрузкой «Разработка классических приложений .NET Multi-platform App UI» и запустить проект `GameAndDot` (Windows / Android). Требуется .NET 9 SDK.

Протокол взаимодействия — построчные JSON-сообщения `GameMessage` поверх TCP:

| `Type` | Назначение |
|---|---|
| `Join` | Клиент → сервер: подключение, имя игрока |
| `Players` | Сервер → клиент: список игроков и их цветов |
| `GameState` | Сервер → клиент: начальное состояние (игроки + точки) |
| `PlacePoint` | Клиент → сервер: постановка точки (`X`, `Y` в диапазоне `0..1`) |
| `PointAdded` | Сервер → клиент: добавленная точка |
| `Error` | Сервер → клиент: ошибка (например, превышен лимит игроков) |

`Homework11` — ранняя версия DotAndGame: TCP-чат с MAUI-клиентом, сервером и консольным клиентом (полезен как отдельный пример работы с `TcpClient`/`TcpListener`).

## XProtocol

`TCPProtocol-master/` — отдельный проект с собственным сетевым протоколом:

- `XProtocol` — пакеты `XPacket`, сериализация полей через `[XField]`, шифрование (`RijndaelHandler`, `XProtocolEncryptor`), типы пакетов (`XPacketTypeManager`), handshake
- `TCPClient/XClient.cs` — TCP-клиент с очередью отправки пакетов
- `TCPServer/XServer.cs` — TCP-сервер
- `Test` — пример формирования, шифрования и разбора пакета

Проект не подключён к `Homework11`/`Homework12`: в игре «Точка» используется JSON поверх TCP. XProtocol можно рассматривать как самостоятельную реализацию практики 3.

## Известные ограничения и замечания

- `NotFoundHandler` не выделен в отдельный обработчик цепочки; в `ControllerHandler` ветка `Successor` выставляет 404 напрямую и не передаёт запрос дальше.
- HTTP-фреймворк (`frameworks/`) не вынесен в отдельную библиотеку классов — все проекты `MyHttpServer` являются исполняемыми (`Exe`).
- В `Homework6` есть только решение с `MiniTemplateEngine` и тестами; `Homework6/MyHttpServer/MyHttpServer.csproj` не входит в `Homework6.sln` и ссылается на отсутствующий там `MiniHttpServer.ORM`.
- В `Homework7/MyHttpServer.sln` и `Homework8/MyHttpServer.sln` присутствует проект `MiniTemplateEngine.Tests`, каталог которого в репозитории отсутствует. Если Visual Studio не находит проект, удалите его из решения или выберите запуск нужных проектов через `dotnet test`.
- `HtmlTemplateRenderer.RenderFromFile` и `RenderToFile` не реализованы (`NotImplementedException`); используется `RenderFromString`.
- `JsonResult` сохраняет `statusCode`, но не выставляет `Response.StatusCode`, поэтому, например, неверный вход в `AuthController` фактически возвращает HTTP 200.
- В `AuthControllreTest.cs` лежит копия тестов `StaticFileHandlerTests`, а не тесты авторизации; тестов на cookie, сессии и `[Authorize]` нет.
- В исходниках захардкожены пароль SMTP и строка подключения SQL Server. Перед публикацией или сдачей проекта их следует вынести в конфигурацию/переменные окружения и перевыпустить.
- Имена некоторых папок/файлов содержат опечатки и смешение регистра: `Controlers`, `Temlates`, `Аttributes` (с кириллической `А`), `homework2..4` vs `Homework5..12`. Учитывайте это при навигации по репозиторию.
- Вёрстка для практик 1–2 использует встроенный CSS; отдельных `.css`-файлов нет.
- `README` описывает актуальное состояние ветки `main`; локальная копия репозитория может быть старше — выполните `git pull`.
