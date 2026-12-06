# 7-апта бақылау сұрақтары

## 10 бақылау сұрағы

1. **Ә — `dotnet publish -c Release`.** Команда қолданбаны Release режимінде серверге жеткізуге қажет DLL, configuration, static assets және runtime metadata файлдарымен дайындайды.
2. **Ә — `ExceptionHandler` қолданып, толық мәліметті журналға жазу.** Production пайдаланушысы жалпы хабарлама көреді, ал техникалық root cause server log-та қалады.
3. **А — ASP.NET Core Module.** ANCM IIS пен Kestrel process арасындағы reverse proxy және process management байланысын атқарады.
4. **Ә — Breakpoint.** Debugger орындауды белгіленген source line-да тоқтатып, Locals, Watch және Call Stack зерттеуге мүмкіндік береді.
5. **Ә — Git репозиторийіндегі appsettings.json ішінде.** Бұл құпия сақтауға болмайтын орын. Development-та User Secrets, Production-та protected environment configuration керек.
6. **А — No Managed Code.** ASP.NET Core CLR-ды IIS worker process ішінде емес, бөлек Kestrel process ішінде қолданады.
7. **А — Резервтік көшірме және миграция жоспары.** Schema өзгерісі алдында consistent backup пен rollback path data loss тәуекелін азайтады.
8. **А — `ILogger<T>`.** Structured events, warning, error және critical жағдайларды application logging pipeline-ға береді.
9. **Ә — Таза ортада негізгі Smoke Test сценарийлерін орындау.** Source tree-дегі `dotnet run` емес, дәл publish artifact жұмыс істейтінін дәлелдейді.
10. **Ә — Rollback жоспары.** Сәтсіз release-тен бұрынғы compatible code, database және upload snapshot-қа қайту тәртібін анықтайды.

## Рефлексия

### 1. Неліктен Debug режимінде жұмыс істейтін жоба Production-ға дайын емес?

Debug build developer диагностикасына оңтайланған; Release build compiler optimization және deployable output қолданады. Бірақ build configuration мен environment бір нәрсе емес. Development environment Developer Exception Page, verbose log, demo seed және User Secrets қолдануы мүмкін. Production environment stack trace-ті жасырып, ExceptionHandler, HSTS, HTTPS, protected secrets, controlled migration және stable data path қолдануы тиіс.

Бұл жобада Release build жеке publish бумасынан Production environment-пен іске қосылды. Pending migration автоматты қолданылмайды, demo students production-ға кірмейді, log level Warning және generic error page қолданылады. IIS/TLS нақты тексерілмегендіктен, жоба local Production smoke деңгейінде дайын, public hosting толық аяқталған жоқ.

### 2. Startup кезінде автоматты migration қаупі қандай?

Бірнеше instance қатар іске қосылса migration lock немесе race пайда болуы мүмкін. Ұзақ schema өзгерісі startup timeout пен downtime тудырады. Migration жартылай сәтсіз болса application binary мен schema үйлеспейді. Backup алынбауы data loss қаупін арттырады. Rollback кей migration үшін автоматты емес.

Сондықтан Campus Management System Production-та pending migration болса fail-fast жасайды. Deployment pipeline алдымен traffic-ті тоқтатып, SQLite backup алып, migration-ды жеке орындайды, schema тексергеннен кейін ғана жаңа release-ті іске қосады.

### 3. Қай шешімді болашақта өзгертер едім?

Аватарларды `wwwroot` ішіндегі local disk-тен бөлек persistent storage-қа көшіремін. Қазіргі сервис decode/re-encode, Guid және traversal қауіпсіздігін дұрыс орындайды, бірақ release directory мен user data lifecycle байланысып қалады. Бірнеше server instance local file-ды бөлісе алмайды.

Жаңа шешім `IProfileImageService` interface-ін сақтап, storage implementation-ды disk, network share немесе object storage ретінде ауыстыруға мүмкіндік береді. Артықшылығы — release update кезінде файл жоғалмайды, backup және scaling жеңілдейді. Кемшілігі — credential, network failure, lifecycle және cost complexity қосылады. Осы шағын оқу жобасы үшін қазіргі local storage қарапайым әрі жеткілікті, сондықтан өзгеріс кейінгі scale талабына қалдырылды.
