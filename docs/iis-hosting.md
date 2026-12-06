# IIS арқылы жариялау нұсқаулығы

## Нақты күй

Осы компьютерде W3SVC/WAS қызметтері, `C:\Windows\System32\inetsrv` runtime файлдары және ANCM registry entry анықталмады. Сондықтан IIS Website, Application Pool және HTTPS binding нақты жасалған жоқ. Нақты балама ретінде publish бумасы Kestrel арқылы Production режимінде тексерілді.

## Негізгі ұғымдар

**IIS** — Windows web server, binding, TLS, process isolation және reverse proxy қызметтерін береді.  
**Kestrel** — ASP.NET Core қолданбасының ішкі cross-platform web server-і.  
**ASP.NET Core Module (ANCM)** — IIS сұрауын Kestrel процесіне жібереді және process lifecycle-ды басқарады.  
**Hosting Bundle** — .NET runtime, ASP.NET Core runtime және IIS ANCM модулін орнатады.

## Орнату

1. Windows Features ішінен Internet Information Services, Web Management Tools және қажетті World Wide Web Services компоненттерін қосыңыз.
2. Microsoft ресми арнасынан .NET 10 Hosting Bundle орнатыңыз.
3. IIS Manager ашылатынын және `aspnetcorev2.dll` барын тексеріңіз.
4. Орнатудан кейін IIS service restart немесе сервер reboot жасаңыз.

Бұл қадамдар әкімшілік құқықты талап етеді; осы жұмыста орындалмады.

## Release жинағы

```powershell
dotnet publish CampusManagementSystem.csproj -c Release -o C:\Deploy\CampusManagementSystem\releases\<VERSION>
```

Database пен upload бумасын release directory ішіне байламаған дұрыс. Persistent data path release ауысқанда сақталуы керек.

## Application Pool

1. IIS Manager → Application Pools → Add Application Pool.
2. Атауы: `CampusManagementSystem`.
3. .NET CLR version: **No Managed Code**.
4. Managed pipeline: Integrated.
5. Жеке low-privilege Application Pool Identity қолданыңыз.

No Managed Code .NET жоқ деген сөз емес; ASP.NET Core runtime Kestrel процесінде орындалады.

## Website және Physical Path

1. Sites → Add Website.
2. Site name: `CampusManagementSystem`.
3. Application Pool: жаңа pool.
4. Physical Path: нақты version release бумасы немесе stable current symlink/junction.
5. Binding: бос порт немесе host name.
6. Production-та HTTPS binding және жарамды certificate міндетті.

## Рұқсаттар

- Release файлына Application Pool Identity үшін Read/Execute.
- SQLite database directory үшін Modify.
- Upload directory үшін Modify.
- Log directory қолданылса, тек сол directory үшін Modify.
- `Everyone: Full Control` беруге болмайды.

## Environment Variables

IIS Configuration Editor немесе deployment mechanism арқылы:

- `ASPNETCORE_ENVIRONMENT=Production`
- `DOTNET_ENVIRONMENT=Production`
- `ConnectionStrings__DefaultConnection=<protected value>`
- Бір реттік admin provisioning қажет болса `SeedAdmin__...` мәндері.

Secret-ті `web.config` ішінде ашық сақтау ұсынылмайды.

## Миграциялар

Website start алдында backup алып, release source арқылы:

```powershell
dotnet ef database update --project CampusManagementSystem.csproj --configuration Release
```

Production application pending migration болса startup-ты тоқтатады. IIS process әр restart кезінде migration қолданбайды.

## web.config және ANCM

Publish жасағанда Web SDK `web.config` генерациялайды. Онда `processPath="dotnet"`, негізгі DLL arguments және `AspNetCoreModuleV2` болуы мүмкін. stdout logging тек диагностика кезінде қысқа уақыт қосылып, writable protected log path қолданылуы тиіс.

## HTTPS

1. Server certificate import немесе ACME арқылы беру.
2. Site Bindings → https → certificate таңдау.
3. HTTP-тан HTTPS redirect тексеру.
4. HSTS тек HTTPS дұрыс жұмыс істегеннен кейін қолданылады.

## Журналдар

- Windows Event Viewer → Application.
- IIS access logs.
- ANCM stdout log тек уақытша.
- Application console/logger output.
- Secret және password log-қа шықпауын тексеру.

## HTTP 500.30 диагностикасы

- Process startup exception.
- Pending migration fail-fast.
- Қате connection string немесе database permission.
- Missing runtime/Hosting Bundle.
- Invalid environment variable.

Event Viewer және ANCM log-тан root cause табыңыз; Production user-ге stack trace көрсетпеңіз.

## HTTP 502.5 диагностикасы

- Kestrel process іске қосылмады немесе тез тоқтады.
- DLL/runtime mismatch.
- Port/process launch мәселесі.
- Application Pool identity execute/read permission жоқ.

## Smoke Test және Rollback

Deployment аяқталған соң `docs/deployment.md` checklist орындаңыз. Қате болса сайтты тоқтатып, бұрынғы release path-қа ауысыңыз. Schema backward-compatible болмаса database және upload backup-ты бірге қалпына келтіріңіз.
