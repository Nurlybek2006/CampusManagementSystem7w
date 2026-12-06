# 7-апта Debugging есебі

Диагностика үшін code review, `ILogger`, xUnit regression tests, Release build, curl және Playwright қолданылды. Visual Studio breakpoint/watch скриншоты жасалған жоқ.

## BUG-01 — Жартылай тіркелген аккаунт белсенді қалуы мүмкін

1. **Сипаттама:** `AddToRoleAsync` және одан кейінгі `DeleteAsync` қатар сәтсіз болса, құрылған Identity user рөлсіз қалатын және парольмен кіру қаупі бар еді.
2. **Қайталау:** CreateAsync success, AddToRoleAsync failure, DeleteAsync failure нәтижелерін беретін fake UserManager қолдану.
3. **Күтілетін нәтиже:** аяқталмаған аккаунт жүйеге кірмеуі керек.
4. **Бұрынғы нәтиже:** Delete қатесі log-қа жазылғанымен, аккаунт алдын ала бұғатталмаған.
5. **Түпкі себеп:** rollback тек жоюға сүйенді.
6. **Диагностика:** teacher feedback review және controlled UserManager regression test.
7. **Өзгертілген файл:** `Controllers/AccountController.cs`.
8. **Бұрын:** user қалыпты күйде жасалып, role failure-ден кейін ғана delete шақырылды.
9. **Кейін:** user `LockoutEnd = DateTimeOffset.MaxValue` күйінде жасалады; role success-тен кейін ғана unlock жасалады. Failure кезінде delete нәтижесі тексеріледі және Critical log жазылады.
10. **Қайта тест:** `Registration_RoleFailureDeletesLockedAccount` және `Registration_UnlockFailureCleansUpAccount` — PASS.

## BUG-02 — Production startup автоматты миграция орындайтын

1. **Сипаттама:** `SeedData.InitializeAsync` әр ортада `Database.MigrateAsync()` шақырды.
2. **Қайталау:** Production environment-пен қолданбаны pending migration бар базаға іске қосу.
3. **Күтілетін нәтиже:** migration deployment-тің жеке бақыланатын қадамы болуы керек.
4. **Бұрынғы нәтиже:** қосымша startup кезінде схемаға өзгеріс енгізетін.
5. **Түпкі себеп:** environment branch болмады.
6. **Диагностика:** `Program.cs`, `SeedData.cs`, migration command және production deployment review.
7. **Өзгертілген файл:** `Data/SeedData.cs`.
8. **Бұрын:** барлық ортада `MigrateAsync`.
9. **Кейін:** Development-та migrate; Production-та `GetPendingMigrationsAsync`, pending болса fail-fast. Schema дайын болса қажетті Identity рөлдері ғана жасалады, демо студенттер енгізілмейді.
10. **Қайта тест:** pending migration қолданылмайтынын және migrated Production базасында тек рөлдер жасалатынын тексеретін екі SQLite regression test — PASS.

## BUG-03 — Production Error беті Development мәтінін көрсететін

1. **Сипаттама:** стандартты `Error.cshtml` ағылшын тіліндегі Development mode нұсқауын көрсетті.
2. **Қайталау:** `/Home/Error` ашу.
3. **Күтілетін нәтиже:** қазақ тіліндегі жалпы хабарлама және optional Request ID.
4. **Бұрынғы нәтиже:** environment ауыстыру туралы техникалық нұсқау көрінетін.
5. **Түпкі себеп:** template view өзгертілмеген.
6. **Диагностика:** Razor view review және Production browser screenshot.
7. **Өзгертілген файлдар:** `Views/Shared/Error.cshtml`, `HomeController.cs`, `Views/Home/StatusCode.cshtml`, `Program.cs`.
8. **Шешім:** жалпы қазақша error page және 403/404 status-code re-execute қосылды.
9. **Қайта тест:** `27-production-error-page.png`, 404 curl status және status-code unit test — PASS.

## BUG-04 — Үлкен upload validation орнына connection reset тудыратын

1. **Сипаттама:** controller request limit 2,200,000 byte болды; 2 МБ файл multipart overhead-пен осы шекке жақындайтын. 2.8 МБ test файлында браузер `ERR_CONNECTION_RESET` көрсетті.
2. **Қайталау:** Admin Create формасында 2 МБ-тан үлкен файл жіберу.
3. **Күтілетін нәтиже:** «Файлдың өлшемі 2 МБ-тан аспауы керек» validation қатесі.
4. **Бұрынғы нәтиже:** request сервиске жетпей үзіліп, UX қатесі шықты.
5. **Түпкі себеп:** transport limit пен business file limit арасы тым аз.
6. **Диагностика:** Playwright screenshot-ты визуалды тексеру және controller attribute review.
7. **Өзгертілген файл:** `Controllers/StudentsController.cs`.
8. **Бұрын:** `RequestSizeLimit(2_200_000)`.
9. **Кейін:** `RequestSizeLimit(3_000_000)`; `ProfileImageService.MaxFileSize` 2 МБ күйінде қалды.
10. **Қайта тест:** attribute regression tests, 52/52 Release tests және жаңартылған `20-file-size-limit.png` — PASS.

## Қорытынды

Төрт нақты мәселе анықталып, түзетілді. Бұрынғы teacher feedback-тегі DeleteAsync нәтижесін тексеру сақталды және regression test-пен жабылды. Қате түзетулерді жасыру үшін test skip немесе test deletion қолданылған жоқ.
