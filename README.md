# Campus Management System

**Автор:** Sarsenbekuly Nurlibek  
**Платформа:** ASP.NET Core MVC, .NET 10  
**Қорытынды кезең:** 7-апта Capstone Project

Campus Management System студент жазбаларын басқаруға арналған оқу жобасы. Жүйеде ASP.NET Core Identity арқылы тіркелу мен кіру, Admin және Student рөлдері, студенттер CRUD операциялары, үш өріс бойынша іздеу, бес жазбалық пагинация, қауіпсіз аватар жүктеу және нақты дерекқор статистикасы бар Dashboard іске асырылған.

## 1–6 апталарда жасалған мүмкіндіктер

- MVC құрылымы: Controller, Model, View және strongly typed ViewModel.
- Entity Framework Core және SQLite.
- ASP.NET Core Identity, Login Lockout және рөлдік авторизация.
- Admin үшін Create, Edit және Delete, барлық пайдаланушыға Index және Details.
- FirstName, LastName және Specialty бойынша іздеу.
- `AsNoTracking`, `OrderBy`, `Skip`, `Take`, `CountAsync`, `ToListAsync` қолданылған пагинация.
- JPEG/PNG аватарын 2 МБ шегімен жүктеу, форматты декодтау және қайта кодтау.
- Light/Dark режимі, responsive Professional SaaS Dashboard интерфейсі.

## 7-аптада орындалған жұмыстар

- Development және Production логикасы ажыратылды.
- Production конфигурациясы мен қауіпсіз cookie/header параметрлері қосылды.
- Production-та автоматты миграция тоқтатылып, pending migration кезінде fail-fast тексеруі енгізілді.
- Identity рөлдерін алдын ала миграцияланған Production дерекқорында қауіпсіз дайындау сақталды.
- Рөл тағайындау сәтсіз болса, жартылай тіркелген аккаунт бұғатталған күйде қалатын rollback логикасы жасалды.
- 403/404/500 қате беттері қазақ тіліне бейімделді; Stack Trace көрсетілмейді.
- 2 МБ файл үшін multipart request limit қатесі түзетілді.
- Regression тесттері қосылды: жалпы 52 тест, Release нәтижесі 52 PASS.
- Release build, publish және жеке Production/Kestrel smoke test орындалды.
- 30 жаңа нақты скриншот, архитектура, қауіпсіздік, deployment және қорғау құжаттары дайындалды.

## Технологиялар мен тәуелділіктер

- .NET SDK 10.0.401, target framework `net10.0`.
- ASP.NET Core MVC және Identity.
- Entity Framework Core 10.0.14, SQLite provider 10.0.14.
- SkiaSharp 4.148.0 және Windows native assets.
- xUnit 2.9.3, Microsoft.NET.Test.Sdk 18.0.1, EF Core InMemory 10.0.15.
- Bootstrap, jQuery validation және vanilla JavaScript.

SkiaSharp пакетінің жергілікті `LICENSE.txt` файлы MIT лицензиясын көрсетеді. `dotnet list ... --vulnerable --include-transitive` аудитінде белгілі осал пакет анықталған жоқ.

## Архитектура

- `Controllers` HTTP сұрауын қабылдап, authorization, validation және redirect нәтижесін басқарады.
- `Models` дерекқор entity-лерін, `ViewModels` форма мен UI деректерін бөлек ұстайды.
- `ApplicationDbContext` Identity және Student кестелерін EF Core арқылы басқарады.
- `IProfileImageService` пен `ProfileImageService` файл тексеру және сақтау логикасын Controller-ден бөледі.
- `Program.cs` Dependency Injection, middleware және орталар конфигурациясын жинайды.

Толық сипаттама және бес Mermaid диаграммасы: [docs/architecture.md](docs/architecture.md).

## Жүйелік талаптар

- Windows, Linux немесе macOS.
- .NET 10 SDK.
- SQLite қолдануға жеткілікті жергілікті файл рұқсаты.
- Production үшін HTTPS termination немесе сертификаты бар reverse proxy/IIS.

## Development режимінде іске қосу

```powershell
dotnet restore
dotnet ef database update
dotnet run
```

Development демо деректері `appsettings.Development.json` ішіндегі `SeedDemoData` арқылы басқарылады. Әкімші деректерін репозиторийге жазбай, User Secrets арқылы беріңіз:

```powershell
dotnet user-secrets set "SeedAdmin:Email" "<ADMIN_EMAIL>"
dotnet user-secrets set "SeedAdmin:Password" "<STRONG_PASSWORD>"
```

## Дерекқор және миграциялар

Қолданыстағы provider — SQLite, connection string кілті — `ConnectionStrings:DefaultConnection`. Миграциялар тізімі:

```powershell
dotnet ef migrations list
dotnet ef database update
```

`20261202185124_AddStudentProfileImage` миграциясы сақталған. Production-та қосымша миграцияны өзі қолданбайды. Deployment алдында backup жасап, миграцияны жеке командамен орындау қажет.

## Production конфигурациясы

Құпия мәндер Environment Variables арқылы беріледі:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Production"
$env:DOTNET_ENVIRONMENT = "Production"
$env:ConnectionStrings__DefaultConnection = "<PRODUCTION_CONNECTION_STRING>"
```

Әкімшіні алғашқы рет автоматты дайындау тек бақыланатын бір реттік deployment кезінде қосылады:

```powershell
$env:SeedAdmin__CreateOnStartup = "true"
$env:SeedAdmin__Email = "<ADMIN_EMAIL>"
$env:SeedAdmin__Password = "<STRONG_PASSWORD>"
```

Аккаунт жасалғаннан кейін `SeedAdmin__CreateOnStartup` мәнін алып тастаңыз. Құпия мәндерді `appsettings*.json`, README, скриншот немесе Git-ке қоспаңыз.

## Тесттер

```powershell
dotnet test
dotnet test -c Release
```

Соңғы нақты нәтиже: **52 PASS, 0 FAIL, 0 SKIPPED**. Функционалдық 50 сценарийдің орындалғаны мен орындалмағаны [docs/testing.md](docs/testing.md) ішінде бөлек көрсетілген. TRX файлдары `CampusManagementSystem.Tests/TestResults` ішінде жасалып, `.gitignore` арқылы репозиторийден шығарылған.

## Release және Publish

```powershell
dotnet build -c Release
dotnet test -c Release
dotnet publish CampusManagementSystem.csproj -c Release -o ./publish
```

Publish бумасынан іске қосу:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Production"
$env:ConnectionStrings__DefaultConnection = "<CONNECTION_STRING>"
Set-Location .\publish
dotnet CampusManagementSystem.dll
```

Release жинағы Kestrel арқылы жеке Production процесінде `http://127.0.0.1:5099` мекенжайында нақты тексерілді. Бұл интернетке жарияланған сайт емес. IIS бұл компьютерде анықталмады; толық нұсқаулық [docs/iis-hosting.md](docs/iis-hosting.md) ішінде.

## Backup және Rollback

SQLite дерекқорын, `wwwroot/uploads/students` бумасын, бұрынғы release нұсқасын және сервер конфигурациясын бірге сақтау қажет. WAL режимінде `.db-wal` және `.db-shm` файлдарын ескеріңіз немесе қосымшаны тоқтатып consistent copy алыңыз. Қадамдық жоспар: [docs/deployment.md](docs/deployment.md).

## Қауіпсіздік шаралары

- Login Lockout, POST Logout, AntiForgery және role-based authorization.
- ViewModel арқылы overposting қорғанысы және server-side validation.
- JPEG/PNG extension, MIME, декодтау, формат сәйкестігі, пиксель және өлшем шектері.
- Guid файл атауы, қайта кодтау, path traversal қорғанысы және `nosniff`.
- ExceptionHandler, HSTS, HTTPS redirection, secure cookie параметрлері.
- Production құпияларын environment арқылы беру және логтарға құпия мән жазбау.

Толық матрица: [docs/security.md](docs/security.md).

## Скриншоттар мен қорғау материалдары

- 6-апта суреттері: `docs/screenshots/`.
- 7-аптадағы 30 нақты сурет: [docs/screenshots/week7](docs/screenshots/week7/).
- Презентация: `docs/presentation/Campus-Management-System-Nurlibek-Week7.pptx`.
- 6 минуттық мәтін: [docs/defense.md](docs/defense.md).
- 40-тан көп сұрақ-жауап: [docs/defense-questions.md](docs/defense-questions.md).

## Қалған шектеулер

- IIS орнатылмағандықтан, IIS сайт пен Application Pool нақты іске қосылған жоқ.
- Нақты exception тудыратын уақытша endpoint соңғы кодқа қосылған жоқ; Production error page конфигурациясы мен қауіпсіз мәтіні тексерілді.
- Backup/Restore жоспары дайын, бірақ толық restore rehearsal орындалған жоқ.
- Identity аккаунттарын Admin арқылы басқаруға арналған жеке UI бұл жобаның ағымдағы scope-ында жоқ.
- Git тарихы бұл бумамен бірге берілмеген; commit, push және remote өзгертілген жоқ.

## Қорытынды

Жоба Release режимінде ескертусіз жиналады, 52 автоматтандырылған тесттен өтеді, publish бумасынан Production/Kestrel режимінде іске қосылады. Нақты орындалған және тек құжатталған талаптар [docs/audit-report.md](docs/audit-report.md) ішінде ажыратылған.
