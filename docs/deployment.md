# Deployment, Backup және Rollback

## Нақты орындалған нәтиже

- `dotnet build -c Release`: SUCCESS, 0 warning, 0 error.
- `dotnet test -c Release`: 52 PASS, 0 FAIL, 0 SKIPPED.
- `dotnet publish CampusManagementSystem.csproj -c Release -o ./publish`: SUCCESS.
- Publish бумасында негізгі DLL, deps/runtimeconfig, `appsettings.Production.json`, `wwwroot`, dependencies және `web.config` бар.
- Құпия конфигурация, development database және нақты upload файлдары publish-ке көшірілген жоқ.
- Release бөлек Production/Kestrel процесінде, бөлек SQLite базасымен іске қосылды.
- HTTP smoke: Home 200, CSS 200, JS 200, Students 200, 404 route 404; Register, Login, Admin Create, Search және security headers тексерілді.
- IIS қызметі, WAS және `inetsrv`/ANCM артефактілері табылмады. IIS іске қосылды деп есептелмейді.

## Release дайындау

```powershell
dotnet restore
dotnet build CampusManagementSystem.slnx -c Release
dotnet test CampusManagementSystem.slnx -c Release
dotnet publish CampusManagementSystem.csproj -c Release -o ./publish
```

Publish ішіне `campus.db`, `.db-wal`, `.db-shm`, upload user files, `.pfx`, `.key` немесе User Secrets кірмеуі тиіс.

## SQLite backup

1. Қосымшаны тоқтатыңыз немесе write traffic-ті блоктаңыз.
2. Дерекқор path мәнін environment configuration-нан анықтаңыз; мәнді log-қа шығармаңыз.
3. WAL режимі қолданылса, checkpoint жасаңыз немесе SQLite online backup API/CLI қолданыңыз.
4. `.db`, қажет болса `.db-wal` және `.db-shm` бір consistent set ретінде көшіріңіз.
5. Backup copy-ні бөлек уақытша path-та `PRAGMA integrity_check;` арқылы тексеріңіз.
6. Backup-қа timestamp және қолданба release version metadata қосыңыз.

Қолданыстағы development `campus.db` бұл жұмыс барысында жойылған немесе өзгертілген жоқ.

## Avatar backup

`wwwroot/uploads/students/` бумасын дерекқор backup-пен бір release point ретінде көшіріңіз. Файл атаулары Guid болғанымен, URL path Student.ProfileImagePath ішінде сақталады. Restore кезінде database пен upload snapshot бір уақытқа тиесілі болуы керек.

## Құпия конфигурация

- Development: User Secrets.
- Production: IIS configuration editor, protected environment variables немесе deployment secret store.
- Backup құпия мәннің өзін ашық файлға көшірмеуі тиіс; secret store reference және қалпына келтіру процедурасын ғана құжаттаңыз.

## Migration deployment тәртібі

1. Қолданбаны тоқтату немесе maintenance mode қосу.
2. Database және upload backup алу.
3. Backup integrity тексеру.
4. `dotnet ef migrations list` арқылы pending migration анықтау.
5. Release artifact пен migration source бір commit/version екенін растау.
6. `dotnet ef database update --configuration Release` орындау.
7. Schema және `__EFMigrationsHistory` тексеру.
8. Жаңа release-ті іске қосу.
9. Smoke test орындау.
10. Қате болса rollback іске қосу.

Production startup pending migration тапса, автоматты migrate жасамай fail-fast болады.

## Production іске қосу

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Production"
$env:DOTNET_ENVIRONMENT = "Production"
$env:ConnectionStrings__DefaultConnection = "<CONNECTION_STRING>"
Set-Location .\publish
dotnet CampusManagementSystem.dll
```

Алғашқы admin provisioning қажет болса, `SeedAdmin__CreateOnStartup`, email және strong password бір рет environment арқылы беріледі. Provisioning аяқталған соң flag пен уақытша secret-ті алып тастаңыз.

## Smoke Test checklist

- Home және static assets 200.
- Database connection және Dashboard count.
- Register, Login, Logout.
- Admin/Student authorization.
- Student Create, Details, Edit, Delete.
- Search, pagination және empty state.
- Valid avatar және үш invalid file category.
- `nosniff`, frame deny және referrer policy headers.
- 404 және generic Production error page.
- Light/Dark және mobile viewport.

Осы жұмыста Delete, full Edit save және нақты unhandled exception injection толық Production smoke-та орындалмады; оларды release acceptance алдында қайталау керек.

## Сәтсіз deployment белгілері

- Process start failure немесе HTTP 500.30.
- Pending migration fail-fast.
- Health/main page 5xx.
- Static assets 404.
- Database write failure.
- Login/role failure.
- Error rate немесе Critical logs өсуі.

## Rollback

1. Жаңа release процесін тоқтату.
2. Write traffic-ті тоқтатылған күйде сақтау.
3. Migration backward-compatible болса, бұрынғы release-ті іске қосу мүмкіндігін бағалау.
4. Сәйкес емес schema болса, тексерілген pre-deployment database backup-ты қалпына келтіру.
5. Сол timestamp upload backup-ын қалпына келтіру.
6. Бұрынғы environment configuration reference-терін қалпына келтіру.
7. Бұрынғы release бумасын іске қосу.
8. Database integrity және негізгі smoke test орындау.
9. Incident log пен root cause құжаттау.

Code rollback пен database rollback бір-біріне сәйкес болуы міндетті. Жаңа schema-ға ескі binary-ді соқыр іске қосуға болмайды.

## Орындау дәлелдері

- `24-release-build-success.png`
- `25-release-publish-success.png`
- `26-production-running.png`
- `28-production-smoke-test.png`
- `29-database-migrations.png`

Барлығы `docs/screenshots/week7/` ішінде.
