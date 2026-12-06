# Қорғауға арналған сұрақтар мен жауаптар

1. **ASP.NET Core MVC деген не?** Model, View және Controller міндеттерін бөліп, web қолданба жасауға арналған .NET framework үлгісі.
2. **MVC қалай жұмыс істейді?** Routing Controller action таңдайды, action Model/Service-пен жұмыс істеп ViewModel береді, Razor View HTML қайтарады.
3. **Controller қызметі қандай?** HTTP input, authorization, validation, orchestration және IActionResult басқарады. Бұл жобада `StudentsController` CRUD пен search-ті басқарады.
4. **Domain Model деген не?** Бизнес дерек пен persistence құрылымын көрсететін class. Мысалы, `Student`.
5. **ViewModel не үшін қажет?** View-ға керек өрістерді ғана береді, validation және overposting қорғанысын күшейтеді.
6. **Service Layer деген не?** Controller-ден domain/technical логиканы бөледі. `ProfileImageService` файл қауіпсіздігін иеленеді.
7. **Interface не үшін қолданылады?** Contract анықтайды, implementation ауыстыру мен unit test stub қолдануды жеңілдетеді.
8. **Dependency Injection қалай жұмыс істейді?** `Program.cs` service-терді тіркейді, framework constructor параметрлері арқылы дайын instance береді.
9. **Entity Framework Core деген не?** .NET ORM; entity, LINQ query, change tracking және migration арқылы database-пен жұмыс істейді.
10. **DbContext қызметі қандай?** Database session және unit-of-work тәрізді қызмет атқарады. `ApplicationDbContext` Identity мен Students кестелерін біріктіреді.
11. **Migration деген не?** Model schema өзгерісін versioned database operation-ға айналдыратын файлдар жиыны.
12. **LINQ деген не?** C# ішінде strongly typed query жазу тілі. Мұнда Where, OrderBy, Skip, Take қолданылады.
13. **AsNoTracking не үшін?** Read-only query entity-лерін change tracker-ге қоспай, memory және CPU шығынын азайтады.
14. **Where қалай жұмыс істейді?** Predicate шартына сәйкес rows-ты database query деңгейінде сүзеді.
15. **OrderBy не үшін?** Пагинация алдында deterministic order береді; онсыз page арасында row қайталануы мүмкін.
16. **Skip және Take айырмасы?** Skip алдыңғы rows-ты өткізіп жібереді, Take ағымдағы page size санын алады.
17. **Пагинация қалай есептеледі?** `ceil(totalCount / 5.0)`, page number 1 мен соңғы page арасына clamp жасалады.
18. **Authentication және Authorization айырмасы?** Authentication кім екенін, Authorization не істеуге рұқсаты барын анықтайды.
19. **Identity қалай жұмыс істейді?** User, password hash, role, claim, lockout және auth cookie сақтау мен тексеруді басқарады.
20. **Login Lockout деген не?** Қайталанған қате password әрекетінен кейін аккаунтты уақытша бұғаттау. Мұнда 5 әрекет және 15 минут.
21. **AddToRoleAsync не істейді?** User мен role байланысын сақтайды және `IdentityResult` қайтарады.
22. **DeleteAsync нәтижесін неге тексеру керек?** Cleanup те сәтсіз болуы мүмкін; оны елемеу partial account қалдырады.
23. **CSRF деген не?** Пайдаланушы cookie-сін пайдаланып бөтен сайттан state-changing request жіберу шабуылы.
24. **AntiForgery қалай қорғайды?** Form token мен cookie token сәйкестігін тексереді; POST action-дарда `ValidateAntiForgeryToken` бар.
25. **Overposting деген не?** Клиент UI-де жоқ entity properties-ті POST арқылы өзгертуге тырысады. ViewModel оны шектейді.
26. **IFormFile деген не?** Multipart upload ішіндегі файл metadata және stream-ін көрсететін ASP.NET Core abstraction.
27. **MIME-ға неге сенуге болмайды?** Оны клиент өзі жібереді; сондықтан extension, encoded format және decode бірге тексеріледі.
28. **Бинарлық сигнатура деген не?** Файл басындағы форматты анықтайтын byte құрылымы; Skia codec осы нақты форматты оқиды.
29. **Guid файл атауы не үшін?** Collision, қауіпті user filename және path manipulation тәуекелін азайтады.
30. **Path Traversal деген не?** `../` арқылы рұқсат етілген directory-ден шығуға талпыныс. `Path.GetFileName` және full-path check қорғайды.
31. **Суретті неге қайта кодтаймыз?** Нақты decode-ты дәлелдейді және бастапқы metadata/қосымша payload-ты алып тастайды.
32. **Debug және Release айырмасы?** Debug диагностикаға, Release optimization және deployment output-қа бағытталған.
33. **Development және Production айырмасы?** Environment behavior: exception page, logging, secrets, demo data, migration және security policy өзгереді.
34. **Breakpoint деген не?** Debugger орындауды белгілі line-да тоқтатады. Осы audit-та breakpoint емес, logs/tests/browser қолданылды.
35. **ILogger қандай қызмет атқарады?** Structured technical events-ті деңгейімен provider-лерге жібереді.
36. **ExceptionHandler не үшін?** Unhandled exception-ды ұстап, пайдаланушыға safe error page, серверге technical log береді.
37. **HTTPS пен HSTS не істейді?** HTTPS traffic-ті шифрлайды; HSTS browser-ге келесі request-терде HTTPS қолдануды міндеттейді.
38. **Security headers қандай?** `nosniff` MIME sniffing-ті, `DENY` frame embedding-ті шектейді; Referrer Policy referrer дерегін басқарады.
39. **dotnet publish не істейді?** Application DLL, dependencies, static assets және hosting metadata-ны deployable directory-ге жинайды.
40. **IIS, Kestrel және ANCM айырмасы?** IIS сыртқы server/reverse proxy, Kestrel application server, ANCM олардың bridge және process manager-і.
41. **Backup және Rollback деген не?** Backup — data copy; Rollback — code, schema және files-ты бұрынғы compatible күйге қайтару процедурасы.
42. **Smoke Test деген не?** Release-тің негізгі критикалық функциялары тез жұмыс істейтінін тексеретін шағын test set.
43. **User Secrets және Environment Variables не үшін?** Құпия мәнді source code пен Git-тен бөледі. User Secrets development-қа, environment production-ға ыңғайлы.
44. **Middleware реті неге маңызды?** Exception/security middleware request pipeline-ды орап тұруы, auth routing-тен кейін және endpoint-тен бұрын орындалуы керек.
45. **Unit Test пен Integration Test айырмасы?** Unit бір class-ты stub/fake-пен, integration бірнеше real component-ті бірге тексереді.
46. **WebApplicationFactory не үшін?** ASP.NET Core app-ты in-memory test host-та көтеріп, HTTP integration test жүргізеді. Бұл жобада толық factory suite қосылмады.
47. **Production DB-ге тест дерегі неге кірмеуі керек?** Real data integrity, privacy және report accuracy бұзылады. Demo seed тек Development-та.
48. **wwwroot тәуекелі қандай?** Файлдар public static URL арқылы ашылады. Сондықтан тек қайта кодталған image сақталып, script қабылданбайды.
49. **Қандай нақты bugs түзетілді?** Partial Identity account, auto Production migration, unsafe default error content және multipart request-limit reset.
50. **Қандай шешімді өзгертер едіңіз?** `IProfileImageService` interface-ін сақтап, avatar-ды release directory-ден бөлек persistent/object storage-қа көшіремін.
51. **Неге Production startup pending migration кезінде тоқтайды?** Schema мен binary сәйкес болмаса application-ды жартылай жұмыс істеткеннен гөрі deployment қатесін ерте көрсету қауіпсіз.
52. **Request limit неге 3 МБ, file limit 2 МБ?** Multipart body файлдан бөлек headers, field және boundary қамтиды; сервис нақты 2 МБ business rule қолданады.
53. **SQLite қашан жеткіліксіз?** Бірнеше instance, жоғары write concurrency немесе remote database қажет болғанда PostgreSQL/SQL Server орынды.
54. **Тест нәтижесі қандай?** Release-та 52/52 automated PASS; 50 functional scenario ішінде 35 PASS, 15 NOT TESTED, 0 FAIL.
55. **IIS нақты іске қосылды ма?** Жоқ. Бұл компьютерде IIS/ANCM анықталмады; publish Kestrel Production режимінде тексерілді және IIS guide дайындалды.
