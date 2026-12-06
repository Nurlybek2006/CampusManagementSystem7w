# Тестілеу есебі

## 6-апта нәтижесін сақтау

6-аптада іздеу, пагинация, avatar upload және Identity security үшін xUnit тесттері болған. Бұрынғы screenshots жойылған жоқ. 7-апта regression tests сол бір `CampusManagementSystem.Tests` жобасына қосылды; екінші test project жасалған жоқ.

## 7-апта қорытындысы

| Көрсеткіш | Нақты нәтиже |
|---|---:|
| Функционалдық сценарий | 50 |
| PASS | 35 |
| FAIL | 0 |
| NOT TESTED | 15 |
| Автоматтандырылған test case | 52 |
| Автоматтандырылған PASS | 52 |
| Skipped | 0 |
| Playwright suite | 1/1 PASS, 22 UI state |
| Жаңа нақты скриншот | 30 |
| Release xUnit ұзақтығы | 1 с |
| Playwright ұзақтығы | 8.1 с |

Release командасы:

```powershell
dotnet test CampusManagementSystem.slnx -c Release --no-build
```

Нәтиже: **52 passed, 0 failed, 0 skipped**. TRX: `CampusManagementSystem.Tests/TestResults/week7-release.trx` (Git-ке қосылмайды). Дәлел: [23-automated-test-results.png](screenshots/week7/23-automated-test-results.png).

## 50 функционалдық сценарий

Әр жолда бастапқы шарт пен қысқа қадам, күтілетін және нақты нәтиже, әдіс пен дәлел берілген.

| ID | Тест және бастапқы шарт/қадам | Күтілетін нәтиже | Нақты нәтиже және күй | Әдіс/дәлел |
|---|---|---|---|---|
| T01 | Таза email; Register формасын дұрыс дерекпен жіберу | User құрылады, кіреді | Құрылды, Dashboard ашылды — **PASS** | Playwright, `03-register-success.png` |
| T02 | Login; қате password жіберу | Кіруге тыйым | Жалпы қате хабарлама — **PASS** | Playwright, `05-invalid-login.png` |
| T03 | Student login; `/Students/Create` ашу | Access Denied | Қолжетімділік берілмеді — **PASS** | Playwright, `07-student-access-denied.png` |
| T04 | Admin; student қосу және кейін өзгерту | Екі өзгеріс DB-де | Create тексерілді, Edit save орындалмады — **NOT TESTED** | `08`, `09` screenshots |
| T05 | Seed records; аты және specialty іздеу | Сәйкес rows | Екі іздеу де дұрыс — **PASS** | xUnit + `11`, `12` |
| T06 | Search нәтижесі 5-тен көп; page 2 | Search сақталады | Query сақталды — **PASS** | xUnit + `16-search-pagination.png` |
| T07 | Admin Create; valid PNG upload | Avatar көрінеді | Қайта кодталып көрсетілді — **PASS** | xUnit + `17`, `18` |
| T08 | Admin Create; `.txt` upload | Қабылданбайды | Validation error — **PASS** | `19-invalid-file-extension.png` |
| T09 | Production; unhandled exception туғызу | Stack Trace жоқ | Generic view қауіпсіз, бірақ нақты exception injection жасалмады — **NOT TESTED** | `27-production-error-page.png` |
| T10 | Publish пен бөлек Production DB | Home және DB ашылады | Kestrel smoke сәтті — **PASS** | `25`, `26`, `28` |
| T11 | Дұрыс Admin login | Кіреді | Redirect және admin navigation — **PASS** | curl + `04-login-success.png` |
| T12 | Auth session; Logout POST | Session аяқталады | Attribute тексерілді, end-to-end logout жасалмады — **NOT TESTED** | xUnit reflection |
| T13 | Бар email-мен Register | Duplicate error | Бұл run-да қайталанбады — **NOT TESTED** | Code review |
| T14 | Әлсіз password | Identity validation | Browser run жоқ — **NOT TESTED** | Config review |
| T15 | 5 қате login | 15 минут lockout | Config және flag бар, толық цикл орындалмады — **NOT TESTED** | Program/Controller review |
| T16 | Anonymous `/Students/Create` | Login redirect | `[Authorize]` және middleware дұрыс — **PASS** | xUnit reflection/code review |
| T17 | Admin Identity account-ын жою | Тыйым | Account management UI жоқ — **NOT TESTED** | Scope limitation |
| T18 | Admin арқылы Student Identity account-ын жою | Рұқсат | Account management UI жоқ — **NOT TESTED** | Scope limitation |
| T19 | Existing Student Details | Дұрыс profile | Дұрыс — **PASS** | xUnit + `18-student-profile.png` |
| T20 | Create бос fields | Validation error | Required errors — **PASS** | Playwright `10-validation-error.png` |
| T21 | LastName іздеу | Match | Unit data-да табылды — **PASS** | xUnit Search theory |
| T22 | Search term айналасында spaces | Trim | Дұрыс match — **PASS** | xUnit Search theory |
| T23 | Бос search | Барлық records | 20/20 unit data — **PASS** | xUnit |
| T24 | Match жоқ | Empty State | Көрсетілді — **PASS** | xUnit + `13-empty-search.png` |
| T25 | Көп record | Page-де max 5 | 5 row — **PASS** | xUnit + pagination screenshots |
| T26 | pageNumber 0 және -12 | Page 1 | Clamp 1 — **PASS** | xUnit theory |
| T27 | pageNumber 999 | Соңғы page | Clamp last — **PASS** | xUnit theory |
| T28 | Pagination | Stable order | ID бойынша тұрақты — **PASS** | xUnit |
| T29 | 2 МБ-тан үлкен file | Validation error | Қазақша error — **PASS** | regression + `20-file-size-limit.png` |
| T30 | Fake `.png` | Reject | Decode failed — **PASS** | xUnit + `21-invalid-image-content.png` |
| T31 | PNG data, JPEG MIME | Reject | Reject — **PASS** | xUnit |
| T32 | Empty upload | Reject | Reject — **PASS** | xUnit |
| T33 | `../../evil.png` filename | Guid safe name | Regex match — **PASS** | xUnit |
| T34 | Existing avatar; new valid avatar | New shown, old deleted | UI cycle орындалмады — **NOT TESTED** | Code review |
| T35 | Edit without new avatar | Old remains | Save cycle орындалмады — **NOT TESTED** | Code review |
| T36 | Invalid file + valid student fields | Student not saved | UI error бар, DB absence жеке тексерілмеді — **NOT TESTED** | Browser screenshot |
| T37 | POST without CSRF | Request rejected | Attribute бар, raw negative HTTP test жоқ — **NOT TESTED** | Reflection tests |
| T38 | AddToRoleAsync failure | Locked cleanup | Locked user delete жасалды — **PASS** | Week7 regression test |
| T39 | Cleanup DeleteAsync failure | Log және blocked account | Delete result өңделді, user locked — **PASS** | Week7 regression test |
| T40 | Fresh SQLite migration | Tables created | Isolated DB migration + roles — **PASS** | SQLite regression + `29` |
| T41 | DB failure after new avatar | New file removed | Fault injection жасалмады — **NOT TESTED** | Code review |
| T42 | Traversal delete path | Outside file safe | Safe file remained — **PASS** | xUnit |
| T43 | Light/Dark toggle | Theme changes/persists | Екі theme жұмыс істейді — **PASS** | `01`, `02` |
| T44 | 390×844 viewport | Responsive UI | Sidebar collapsed, content fits — **PASS** | `22-mobile-responsive.png` |
| T45 | Dashboard және isolated DB | Counts match | DB records-пен count өзгерді — **PASS** | Browser screenshots |
| T46 | Full Production CRUD | CRUD complete | Production Create/Read бар, Edit/Delete жоқ — **NOT TESTED** | Smoke limitation |
| T47 | Production HTTP response | Security headers | nosniff, DENY, referrer policy — **PASS** | curl headers |
| T48 | Backup және Restore | Data recovered | Жоспар дайын, rehearsal жоқ — **NOT TESTED** | `deployment.md` |
| T49 | Publish static assets | CSS/JS 200 | 200/200 — **PASS** | curl + smoke evidence |
| T50 | Unknown URL | Қазақша 404, status 404 | 404 status және view — **PASS** | curl + status tests |

## Автоматтандырылған тесттер құрамы

- `StudentControllerTests`: search, trim, empty state, pagination boundary, stable sort, authorization/antiforgery және request-size regression.
- `ProfileImageServiceTests`: valid JPEG/PNG, size, extension, MIME, fake content, empty file, Guid, re-encode, delete және traversal.
- `IdentitySecurityTests`: Logout/Register/Login HTTP және antiforgery attributes.
- `Week7RegressionTests`: Production migration policy, Production roles/no demo data, status pages және registration rollback.

Тест database-тері InMemory немесе temp SQLite path қолданады. Upload tests жеке temp directory қолданады. Нақты `campus.db` тестте қолданылмайды.

## Browser және HTTP дәлелі

Playwright 1.57 + installed Chrome арқылы бір serial suite ішінде 22 distinct UI state тексерілді. Kestrel Production smoke curl арқылы Home, static assets, Register, invalid login, Admin login, Create, Search, 404 және headers тексерді. 30 файлдың әрқайсысы бөлек көрініс немесе нақты command output; бір сурет бірнеше атпен көшірілмеді.

**Соңғы UI түзетуі (SVG навигация):** навигациядағы Unicode glyph белгішелері inline SVG-ге ауыстырылғаннан кейін тек жеңіл тексеру жасалды: Release build (0 warning, 0 error), publish қайта жасалды, Production/Kestrel шағын smoke (Home, CSS, JS, Students — 200; SVG белгішелер HTML-де бар). `01-dashboard-light.png`, `02-dashboard-dark.png`, `22-mobile-responsive.png` нақты Chrome арқылы қайта түсірілді; скриншоттар саны 30 болып қалды. 52/52 xUnit және 1/1 Playwright нәтижесі — SVG өзгерісіне дейінгі алдыңғы сессия нәтижесі, олар қайта орындалған жоқ.

## Белгілі шектеулер

FAIL жоқ, бірақ NOT TESTED сценарийлері PASS деп жасанды белгіленген жоқ. IIS, breakpoint/watch, full backup restore, нақты exception injection және толық Production CRUD орындалмаған.
