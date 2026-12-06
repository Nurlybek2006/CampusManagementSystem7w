# 7-апта қорытынды аудиті

**Жоба:** Campus Management System  
**Автор:** Sarsenbekuly Nurlibek  
**SDK:** .NET 10.0.401  
**Аудит күні:** 2026-12-06

Белгілеу: `[x]` — нақты расталған, `[ ]` — орындалмаған немесе толық тексерілмеген.

## Жоба және функционалдар

- [x] Жоба атауы және автор барлық негізгі құжатта дұрыс.
- [x] Target framework `net10.0`.
- [x] MVC, ViewModel, Service және DbContext архитектурасы сақталған.
- [ ] Full CRUD Production smoke толық емес: Create/Read тексерілді, Edit/Delete save тексерілмеді.
- [x] Identity Register/Login және Admin/Student role enforcement browser-де тексерілді.
- [x] Data Annotations, ModelState және ViewModel бар.
- [x] Іздеу FirstName, LastName, Specialty бойынша.
- [x] Пагинация әр бетке 5, boundary clamp және search preservation.
- [x] ProfileImageService JPEG/PNG, 2 МБ, decode, re-encode және safe path тексерулерінен өтті.
- [ ] Avatar update пен old-file cleanup end-to-end орындалмады.
- [x] Dashboard нақты DbContext count қолданады.
- [x] Light/Dark және 390×844 responsive view тексерілді.

## Бұрынғы кемшіліктер

- [x] AddToRoleAsync failure regression test бар.
- [x] DeleteAsync failure нәтижесі өңделеді және Critical log жазылады.
- [x] Partial account алдын ала locked күйде жасалады.
- [x] README/testing screenshot count — 30, файлдармен сәйкес.
- [x] 6-апта screenshots сақталған.

## Тестілеу және Debugging

- [x] 50 functional scenario құжатталған.
- [x] T01–T10 жеке статусы берілген.
- [x] 52 automated test Release-та PASS.
- [x] Playwright 1/1 suite PASS, 22 UI state.
- [x] 30 жаңа screenshot бар.
- [x] Төрт нақты жаңа bug root cause және fix-пен құжатталған.
- [x] Tests/logs/HTTP/browser арқылы diagnostics жасалды.
- [ ] Visual Studio Breakpoint/Watch қолданылған жоқ.
- [x] Fix regression tests және browser rerun арқылы тексерілді.

## Production және қауіпсіздік

- [x] Development/Production branches және `appsettings.Production.json` бар.
- [x] Production-та Developer Exception Page жоқ; ExceptionHandler, HSTS, HTTPS redirection бар.
- [x] Generic қазақша Error және 403/404 view бар.
- [x] HttpOnly/SameSite cookie және security headers бар.
- [x] Secret source code/appsettings ішінде жоқ; User Secrets/Environment Variables құжатталған.
- [x] Production demo seed өшірулі.
- [x] NuGet vulnerability audit белгілі осалдық таппады.
- [x] SkiaSharp MIT license тексерілді.
- [x] `.gitignore` bin/obj/IDE/test/publish/log/secret/database/upload artifacts қамтиды.
- [ ] HTTPS localhost certificate smoke орындалмады.

## Database және Deployment

- [x] Бұрынғы migration сақталған және list command-та көрінді.
- [x] Temp SQLite базаға migration қолданылды.
- [x] Production auto migration алынып, pending migration fail-fast тесті қосылды.
- [x] Database/upload/config/release backup жоспары дайын.
- [x] Rollback жоспары дайын.
- [x] Release build: 0 warning, 0 error.
- [x] Release tests: 52 PASS.
- [x] Publish бумасы және `web.config` жасалды.
- [x] Publish artifact бөлек Production/Kestrel процесінде іске қосылды.
- [x] HTTP smoke және security headers тексерілді.
- [ ] Full backup/restore rehearsal орындалмады.
- [ ] IIS Website/Application Pool орындалмады; IIS/ANCM табылмады.
- [x] IIS hosting нұсқаулығы дайын.

## Құжаттар және қорғау

- [x] README жаңартылды.
- [x] architecture.md және 5 Mermaid диаграммасы бар.
- [x] testing.md 50 scenario және metrics қамтиды.
- [x] security.md, debugging.md, deployment.md, iis-hosting.md дайын.
- [x] week7-questions.md: 10 жауап және 3 рефлексия.
- [x] defense.md шамамен 6 минуттық жоспар.
- [x] defense-questions.md: 55 сұрақ-жауап.
- [x] 7 slide PPTX дайын.
- [x] 30 screenshot link-тері нақты.
- [ ] GitHub repository link және commit ID жоқ; `.git` бұл бумамен берілмеген және commit/push рұқсат етілмеген.

## Бағалау критерийлері бойынша алдын ала аудит

| Критерий | Max | Дәлелденген негіз | Алдын ала |
|---|---:|---|---:|
| Негізгі функциялар | 20 | Identity, search, pagination, upload; full Production Edit/Delete жоқ | 17 |
| Test plan және нәтиже | 20 | 50 scenario, 52 automated, 30 evidence | 19 |
| Debugging | 15 | 4 bug, root cause, regression; IDE debugger жоқ | 14 |
| Production және security | 15 | config, headers, error, secrets, audit; TLS жоқ | 13 |
| Publish/server | 10 | Release + Kestrel smoke; IIS жоқ | 8 |
| README/repository | 10 | толық docs; Git тарихы/remote жоқ | 8 |
| Қорғау | 10 | PPTX, script, 55 Q&A; нақты қорғау әлі өткен жоқ | бағаланбаған |

Қорғауға дейін дәлелденген техникалық subtotal: **79/90**. Қорғаудың 10 балын алдын ала алынған балл ретінде қоспаймыз.

## Мұғалімге тапсырар алдында

1. Temporary smoke admin және `artifacts/` тест базасын production credential ретінде қолданбау.
2. Local User Secrets арқылы өз test admin account-ыңызды дайындау.
3. `dotnet test -c Release` және `dotnet publish` қайта орындау.
4. Full Edit/Delete, Logout, duplicate email, weak password және lockout browser сценарийлерін аяқтау.
5. Backup/restore rehearsal орындау.
6. Мүмкін болса IIS Hosting Bundle орнатып, HTTPS site smoke жасау.
7. PPTX пен барлық screenshot ашылуын тексеру.
8. Жаңа жеке GitHub repository жасап, local git config қолдану; commit/push-ты өзіңіз орындау.

## Git күйі

Жұмыс бумасында `.git` жоқ. Сондықтан Git history secret audit, remote URL және commit SHA тексерілмеді. Жалған URL немесе commit ID жасалған жоқ.
