# Campus Management System архитектурасы

## Негізгі компоненттер

Жоба ASP.NET Core MVC үлгісін сақтайды. `StudentsController`, `AccountController` және `HomeController` HTTP сұрауларын қабылдайды. `Student` және `ApplicationUser` domain model ретінде дерекқор құрылымын көрсетеді. Razor Views пайдаланушы интерфейсін жасайды. `CreateStudentViewModel`, `EditStudentViewModel` және `StudentIndexViewModel` UI-ға қажет деректерді domain model-ден бөледі, overposting қаупін азайтады.

`ApplicationDbContext` `IdentityDbContext<ApplicationUser>` класынан туындайды және Identity кестелерімен бірге `Students` кестесін басқарады. Entity Framework Core SQLite provider арқылы SQL сұрауларын параметрлейді. LINQ іздеуде `Where`, тұрақты реттеуде `OrderBy`, пагинацияда `Skip` және `Take`, read-only query-де `AsNoTracking` қолданады.

`IProfileImageService` файл сақтау келісімін анықтайды. `ProfileImageService` extension, MIME, нақты encoded format, pixel count және 2 МБ шегін тексеріп, суретті SkiaSharp арқылы қайта кодтайды. Қауіпсіз Guid атауы жасалады. Controller дерекқор қатесінде жаңа файлды тазалайды және жаңа аватар сәтті сақталғаннан кейін ғана ескісін жояды.

`Program.cs` Dependency Injection контейнеріне DbContext, Identity, MVC және файл сервисін тіркейді. Middleware реті: exception/status handling, security headers, HTTPS, static files, routing, authentication, authorization және endpoint mapping. `ILogger<T>` Identity, файл және дерекқор қателерін техникалық журналға жазады.

## MVC архитектурасы

```mermaid
flowchart LR
    U[Браузер] --> R[Routing және Middleware]
    R --> C[Controller]
    C --> VM[ViewModel]
    C --> S[Service Layer]
    C --> D[ApplicationDbContext]
    D --> DB[(SQLite)]
    S --> F[(uploads students)]
    C --> V[Razor View]
    V --> U
```

Controller model binding нәтижесін ViewModel-ге жинайды, `ModelState.IsValid` тексереді, сервис пен DbContext-ті DI арқылы алады. View domain операция орындамайды; тек дайын model-ді көрсетеді.

## Authentication және Authorization процесі

```mermaid
sequenceDiagram
    participant B as Браузер
    participant A as AccountController
    participant I as ASP.NET Core Identity
    participant C as Cookie
    B->>A: Login POST және AntiForgery token
    A->>I: PasswordSignInAsync lockoutOnFailure=true
    alt Дұрыс дерек
        I-->>C: Auth cookie
        C-->>B: Redirect
    else Қате дерек
        I-->>A: Failed немесе LockedOut
        A-->>B: Жалпы қауіпсіз хабарлама
    end
    B->>A: Admin action
    A->>I: Authorize Roles=Admin
    I-->>B: 200 немесе AccessDenied
```

Register кезінде жаңа аккаунт бастапқыда максималды LockoutEnd мәнімен жасалады. Student рөлі сәтті берілгеннен кейін ғана lockout алынады. Рөл беру немесе unlock сәтсіз болса, cleanup жасалады; Delete сәтсіз болса аккаунт бұғатталған күйде қалады және Critical log жазылады.

## Іздеу және пагинация процесі

```mermaid
flowchart TD
    Q[searchString және pageNumber] --> T[Trim және бос мәнді null ету]
    T --> W{Search бар ма?}
    W -- Иә --> L[FirstName, LastName, Specialty бойынша Where]
    W -- Жоқ --> N[Барлық жазба]
    L --> C[CountAsync]
    N --> C
    C --> P[pageNumber шекарасын 1..TotalPages арасына қысу]
    P --> O[OrderBy Id]
    O --> S[Skip]
    S --> K[Take 5]
    K --> M[StudentIndexViewModel]
    M --> V[Index View]
```

`AsNoTracking` read-only тізімнің tracking overhead-ын азайтады. `OrderBy(Id)` жазбалардың беттер арасында қайталануын немесе тұрақсыз орын ауыстыруын болдырмайды. Іздеу параметрі pagination link-теріне қайта беріледі.

## Қауіпсіз аватар жүктеу процесі

```mermaid
flowchart TD
    F[IFormFile] --> Z{Length 1..2 МБ}
    Z -- Жоқ --> E[Validation error]
    Z -- Иә --> X{jpg jpeg png және MIME сәйкес пе?}
    X -- Жоқ --> E
    X -- Иә --> D[SKCodec арқылы decode]
    D --> P{Encoded format және pixel limit дұрыс па?}
    P -- Жоқ --> E
    P -- Иә --> R[Суретті қайта кодтау]
    R --> G[Guid файл атауы]
    G --> W[Safe path ішінде сақтау]
    W --> DB[Student.ProfileImagePath сақтау]
    DB -->|DB қатесі| C[Жаңа файлды тазалау]
    DB -->|Edit сәтті| O[Ескі файлды жою]
```

HTTP body limit 3 МБ, ал бизнес ереже 2 МБ. Айырма multipart metadata overhead-ын өткізу үшін қажет; нақты файл шегін сервис тексереді.

## Production жариялау архитектурасы

```mermaid
flowchart LR
    Client[HTTPS клиент] --> IIS[IIS және TLS binding]
    IIS --> ANCM[ASP.NET Core Module]
    ANCM --> K[Kestrel process]
    K --> MVC[ASP.NET Core MVC]
    MVC --> DB[(Persistent SQLite)]
    MVC --> UP[(Persistent uploads)]
    LOG[Server logs] --- K
```

Бұл диаграмма — жоспарланған IIS архитектурасы. Осы компьютерде IIS қызметі мен ANCM табылмағандықтан нақты IIS Website іске қосылған жоқ. Нақты орындалған балама: publish бумасы Production environment және бөлек SQLite дерекқорымен Kestrel арқылы іске қосылды.

## Development және Production

Development режимінде Developer Exception Page, автоматты development migration, User Secrets және опциямен демо деректер қолданылады. Production режимінде `ExceptionHandler`, HSTS, HTTPS redirection, warning-level logging және environment variables қолданылады. Production startup pending migration тапса, оны автоматты қолданбайды; анық exception арқылы deployment-ті тоқтатады.

IIS — Windows web server және reverse proxy. Kestrel — ASP.NET Core қолданбасының cross-platform web server-і. ANCM IIS сұрауларын Kestrel процесіне жібереді және процесті басқарады.

## Separation of Concerns

- Controller HTTP, authorization және orchestration үшін жауап береді.
- ViewModel input/output contract қызметін атқарады.
- Service файл қауіпсіздігі мен сақтау логикасын иеленеді.
- DbContext persistence және query қабатын басқарады.
- View тек UI көрсетеді.
- Configuration environment-specific мәндерді кодтан бөледі.
