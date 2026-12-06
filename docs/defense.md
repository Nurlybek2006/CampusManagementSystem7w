# 6 минуттық қорғау мәтіні

## 00:00–00:40 — Жобаны таныстыру

«Сәлеметсіз бе. Менің жобам — Campus Management System. Автор — Sarsenbekuly Nurlibek. Бұл ASP.NET Core MVC және .NET 10 негізіндегі студенттерді басқару жүйесі. Негізгі мақсат — Identity арқылы қауіпсіз кіруді, Admin рөліндегі CRUD операцияларын, іздеу мен пагинацияны және аватар жүктеуді бір жүйеде көрсету.»

**Ашу:** Dashboard light mode.  
**Көрсету:** нақты студент, мамандық және avatar count карточкалары.

## 00:40–01:30 — Архитектура және технологиялар

«Жоба MVC қабаттарына бөлінген. Controller HTTP сұрауын қабылдайды, ViewModel input validation пен UI contract береді, Entity Framework Core SQLite дерекқорымен жұмыс істейді. Файл логикасын Controller ішінде қалдырмай, IProfileImageService interface және ProfileImageService implementation арқылы бөлдім. Dependency Injection осы тәуелділіктерді Program.cs ішінде тіркейді.»

**Ашу:** презентацияның архитектура слайды және `docs/architecture.md`.  
**Код:** `Program.cs`, `ApplicationDbContext.cs`, `IProfileImageService.cs`.  
**Шешім:** ViewModel overposting-ті азайтады, interface сервис тестін оқшаулайды.

## 01:30–02:30 — Identity және CRUD

«Identity Register, Login, Logout, lockout және Admin/Student рөлдерін басқарады. Login қатесі нақты email бар-жоғын ашпайтын жалпы хабарлама береді. Student Admin Create бетіне кірсе AccessDenied алады. Register кезінде маңызды rollback бар: аккаунт Student рөлі берілгенге дейін lockout күйінде тұрады. Рөл беру сәтсіз болса DeleteAsync нәтижесі тексеріледі.»

**Ашу:** Login, Student Access Denied, Admin Students.  
**Код:** `AccountController.Register`, `StudentsController` authorize attributes.  
**Демо:** Admin арқылы Create формасын және student details көрсету.

## 02:30–03:30 — Іздеу, пагинация және аватар

«Index сұрауы read-only болғандықтан AsNoTracking қолданады. Іздеу сөзі Trim жасалып, FirstName, LastName және Specialty бойынша Where орындалады. CountAsync total page есептейді. OrderBy ID нәтижені тұрақтандырады, Skip пен Take әр бетке бес жазба береді. Search pagination link-терінде сақталады.»

«Avatar сервис extension мен MIME-ға ғана сенбейді. SKCodec нақты форматты тексереді, суретті декодтап қайта кодтайды, pixel limit қолданады және Guid атауын жасайды. Жаңа файл DB save сәтсіз болса тазаланады.»

**Ашу:** search specialty page 2 және avatar profile.  
**Код:** `StudentsController.Index`, `ProfileImageService.SaveAsync`.

## 03:30–04:30 — Тестілеу және Debugging

«Release режимінде 52 автоматтандырылған тесттің 52-сі өтті. 50 функционалдық сценарий құжатталды: 35 PASS, 15 NOT TESTED, FAIL жоқ. Орындалмаған талаптарды PASS деп көрсетпедім. Playwright 22 UI күйін тексеріп, барлығы 30 нақты screenshot жасалды.»

«Төрт нақты мәселе түзетілді. Біріншісі — role және delete қатар сәтсіз болса partial account белсенді қалуы мүмкін еді; енді ол алдын ала locked. Екіншісі — Production startup migration жасайтын; енді pending migration fail-fast. Үшіншісі — Error view Development мәтінін көрсететін. Төртіншісі — 2 МБ upload transport limit connection reset тудыратын; request limit 3 МБ болып, business limit 2 МБ қалды.»

**Ашу:** automated test screenshot және debugging слайды.  
**Код:** regression tests пен түзетілген controller lines.

## 04:30–05:30 — Production, қауіпсіздік және Publish

«Production-та ExceptionHandler, HSTS, HTTPS redirection, secure cookie және security headers бар. Secret appsettings ішінде сақталмайды: Development-та User Secrets, Production-та Environment Variables қолданылады. NuGet audit белгілі vulnerable package таппады.»

«Release build пен publish сәтті өтті. Publish artifact бөлек SQLite базасымен Production/Kestrel режимінде іске қосылды. Home, CSS, JavaScript, Register, Login, Admin Create, Search және 404 тексерілді. IIS бұл компьютерде жоқ, сондықтан IIS іске қосылды деп айтпаймын; оның толық hosting нұсқаулығын дайындадым.»

**Ашу:** Production running, publish және security audit screenshots.  
**Код:** `Program.cs`, `appsettings.Production.json`, `SeedData.cs`.

## 05:30–06:00 — Қорытынды

«Қорытындысында жоба Release режимінде ескертусіз жиналады, 52 тесттен өтеді және publish бумасынан Production режимінде іске қосылады. Backup/Rollback және IIS нұсқаулығы дайын. Қалған шектеулер — нақты IIS/TLS, full backup restore rehearsal және full Production Edit/Delete smoke. Болашақта avatar storage-ты release бумасынан бөлек persistent storage-қа ауыстырар едім.»

**Соңғы экран:** қорытынды слайд және `docs/audit-report.md`.
