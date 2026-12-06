# Қауіпсіздік аудиті

Аудит күні: 2026-12-06. Нәтиже нақты код, xUnit тесттері, Playwright браузер сценарийі, curl HTTP тексеруі және NuGet advisory деректері арқылы алынды.

## Authentication және Authorization

| Шара | Код | Тексеру | Нәтиже |
|---|---|---|---|
| Login Lockout | `Program.cs`, `AccountController.Login` | 5 әрекет, 15 минут және `lockoutOnFailure: true` code review | PASS (конфигурация), толық 5 рет browser әрекеті орындалмады |
| Password policy | `Program.cs`, `RegisterViewModel` | 8 таңба minimum | PASS |
| Cookie қауіпсіздігі | `Program.cs` | HttpOnly, SameSite=Lax, SecurePolicy=SameAsRequest | PASS |
| Admin/Student рөлдері | `SeedData.cs`, `StudentsController.cs` | 52 xUnit және Playwright AccessDenied | PASS |
| Register rollback | `AccountController.cs` | role/unlock failure regression tests | PASS |
| Logout тек POST | `AccountController.Logout` | reflection тесттері | PASS |
| CSRF | POST actions | `ValidateAntiForgeryToken` reflection тесттері және browser form POST | PASS |
| Access Denied | `Account/AccessDenied.cshtml` | Student арқылы Admin Create ашу | PASS |

Register қауіпсіздігі: аккаунт Student рөлі тағайындалғанша lockout күйінде қалады. `AddToRoleAsync` сәтсіз болса `DeleteAsync` орындалады. Delete те сәтсіз болса аккаунт бұғатталған күйде қалып, Critical log жазылады. Бұл жартылай тіркелген аккаунттың кіруіне жол бермейді.

## Validation және overposting

`CreateStudentViewModel` және `EditStudentViewModel` domain model-ді тікелей POST binding-тен қорғайды. Data Annotations `Required`, `StringLength`, `EmailAddress`, `Range` ережелерін береді. Controller `ModelState.IsValid` false болғанда дерекқорға жазбайды. `id != model.Id` Edit әрекетінде BadRequest қайтарады.

## File Upload Security

| Тексеру | Іске асыру | Дәлел |
|---|---|---|
| 2 МБ maximum | `ProfileImageService.MaxFileSize` | unit test және `20-file-size-limit.png` |
| Extension allowlist | `.jpg`, `.jpeg`, `.png` | unit test және `19-invalid-file-extension.png` |
| MIME allowlist | `image/jpeg`, `image/png` | unit test |
| Бинарлық формат | `SKCodec.EncodedFormat` | fake PNG және wrong MIME тесттері |
| Нақты decode | `SKBitmap.Decode` | invalid content rejection |
| Pixel bomb шегі | 8000 dimension, 40 млн pixel | code review |
| Metadata тазарту | SkiaSharp қайта кодтайды | `SavedImage_IsReencoded` |
| Қауіпсіз атау | `Guid.NewGuid():N` | regex unit test |
| Path Traversal | `Path.GetFileName`, full-path containment | unit test |
| HTTP body limit | 3 МБ request, 2 МБ file | regression test, browser error page |
| Directory browsing | қосылмаған | `Program.cs` review |
| Script content | сервис тек decoded JPEG/PNG сақтайды | code review |
| Дерекқор қатесінде cleanup | Create/Edit catch | code review; fault-injection test жоқ |

HTTP request шегі файл шегінен үлкен болуы керек, себебі multipart request ішінде boundary және form metadata бар. 7-апта аудиті 2.2 МБ request limit-тің connection reset тудырғанын анықтап, оны 3 МБ-қа көтерді. Файлдың бизнес шегі өзгерген жоқ.

## Database Security

- EF Core LINQ параметрленген SQL жасайды; raw SQL қолданылмайды.
- Production-та migration автоматты қолданылмайды.
- Pending migration болса startup fail-fast жасайды.
- SQLite connection string environment variable арқылы override етіледі.
- `campus.db`, WAL және SHM файлдары `.gitignore` ішінде.
- Production smoke test бөлек `artifacts/week7-smoke/campus-smoke.db` базасын қолданды.

## Production Security

- `UseExceptionHandler`, HSTS және HTTPS redirection Development-тен тыс іске қосылады.
- Developer Exception Page тек Development-та.
- `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy` HTTP жауапта нақты тексерілді.
- Error view Stack Trace, SQL, absolute path немесе connection string көрсетпейді.
- Logging Production-та Warning деңгейінен басталады.
- Password, cookie, token және connection string log message-теріне берілмейді.
- Құпия параметрлер үшін User Secrets және Environment Variables құжатталған.

Kestrel HTTP smoke кезінде HTTPS порт анықталмағаны туралы warning шықты. Бұл localhost smoke test-тің HTTPS сертификатын қолданбағанын білдіреді. Нақты Production deployment-та IIS/reverse proxy TLS binding міндетті.

## NuGet және лицензия аудиті

Орындалған команда:

```powershell
dotnet list CampusManagementSystem.csproj package --vulnerable --include-transitive --format json
```

2026-12-06 нәтижесінде project үшін vulnerable package entry қайтарылмады. Дәлел: `docs/screenshots/week7/30-security-audit.png`. SkiaSharp 4.148.0 жергілікті package ішіндегі `LICENSE.txt` бойынша MIT лицензиясымен таралады.

EF CLI 10.0.0, runtime packages 10.0.14 екені туралы warning бар. Бұл белгілі vulnerability емес, бірақ құрал мен runtime patch нұсқасын келесі maintenance кезеңінде сәйкестендіру ұсынылады.

## Қалған тәуекелдер

- HTTPS localhost smoke test жасалмады; TLS IIS/reverse proxy deployment-те тексерілуі керек.
- CSP header енгізілмеген; UI inline theme bootstrap script қолданады.
- SQLite бір серверлік instance үшін жеткілікті, көп instance жазуы үшін жарамсыз.
- Upload файлдарын object storage немесе wwwroot-тан бөлек private storage-қа көшіру болашақ жақсарту болып қалады.
- Нақты database fault injection арқылы file cleanup толық интеграциялық тестпен жабылмаған.
