# UniversityDbApp — 3-апта зертханалық жұмыс

Мақсат: EF Core Code-First арқылы MS SQL Server-де `Departments` және `Teachers` кестелерін құру, олардың арасында 1:N байланысын орнату.

## Қажетті құралдар
- .NET 8 SDK
- SQL Server (Windows Authentication қосылған)
- VS Code
- `dotnet-ef` құралы

## Іске қосу (VS Code терминалы)
```powershell
cd UniversityDbApp
dotnet restore
dotnet tool install --global dotnet-ef --version 8.0.11
# Егер бұрын орнатылған болса: dotnet tool update --global dotnet-ef --version 8.0.11
dotnet ef migrations add InitialDb
dotnet ef database update
dotnet run
```

Егер SQL Server `SQLEXPRESS` инстансында болса, `appsettings.json` ішіндегі Server мәнін `localhost\\SQLEXPRESS` деп өзгертіңіз (JSON ішінде екі кері слэш қажет). LocalDB болса: `(localdb)\\MSSQLLocalDB`.

Браузерде `/departments` және `/teachers` маршруттары арқылы кесте деректерін көруге болады.

## Тексеру (SSMS)
```sql
USE UniversityDb;
SELECT * FROM Departments;
SELECT * FROM Teachers;
SELECT * FROM __EFMigrationsHistory;
```

Миграциядан кейін екі кесте және сыртқы кілт жасалуы тиіс. GitHub репозиторий сілтемесін және SSMS-тегі кестелердің скриншоттарын тапсырмаға тіркеңіз.

## Бақылау сұрақтары
1. Б — ORM объектілерді реляциялық кестелерге сәйкестендіреді.
2. А — DbContext.
3. А — Add-Migration (CLI баламасы: dotnet ef migrations add).
4. Б — Update-Database (CLI: dotnet ef database update).
5. Б — Connection Strings және жүйелік баптаулар.

## 5-апта. ASP.NET Core Identity және рөлдік авторизация

### Жұмыстың мақсаты

ASP.NET Core Identity арқылы пайдаланушыларды тіркеу,
жүйеге кіру, жүйеден шығу және рөлдер бойынша
қолжетімділікті басқару.

### Қолданылған технологиялар

- C#
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core 8.0.11
- ASP.NET Core Identity 8.0.11
- Microsoft SQL Server 2025
- SQL Server Management Studio
- Razor Views
- Git және GitHub

### Орындалған жұмыстар

- ApplicationUser моделі құрылды.
- AppDbContext IdentityDbContext негізінде жаңартылды.
- AddIdentity миграциясы жасалды.
- Admin және Student рөлдері құрылды.
- Admin аккаунты User Secrets арқылы бапталды.
- Тіркелу және авторизация жүйесі жасалды.
- Жаңа пайдаланушыға Student рөлі беріледі.
- Студенттер тізімі жасалды.
- Студентті жою тек Admin рөліне рұқсат етілді.
- Серверлік рөлдік қорғаныс тексерілді.

### Рөлдік рұқсаттар

| Мүмкіндік | Қонақ | Student | Admin |
|---|---|---|---|
| Студенттер тізімін көру | Жоқ | Иә | Иә |
| Студентті жою | Жоқ | Жоқ | Иә |

### Жобаны іске қосу

```powershell
dotnet restore
dotnet ef database update
```

Admin аккаунтын баптау:

```powershell
dotnet user-secrets init
dotnet user-secrets set "Admin:Email" "admin@university.kz"
dotnet user-secrets set "Admin:FirstName" "System"
dotnet user-secrets set "Admin:LastName" "Administrator"

$password = Read-Host "Admin password" -AsSecureString
dotnet user-secrets set "Admin:Password" ([System.Net.NetworkCredential]::new("", $password).Password)
Remove-Variable password
```

Құпиясөз кемінде 8 таңбадан тұруы, бас және кіші
әріптерді, санды және арнайы таңбаны қамтуы керек.

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:DOTNET_ENVIRONMENT = "Development"
dotnet run --no-launch-profile
```

### Негізгі маршруттар

- /Account/Register — тіркелу
- /Account/Login — жүйеге кіру
- /Account/Logout — жүйеден шығу (POST)
- /Students — студенттер тізімі
- /Students/Delete — студентті жою (POST, Admin)
- /Account/AccessDenied — рұқсат берілмеген бет

### Тестілеу нәтижелері

- Студентті тіркеу — сәтті.
- Student рөлін автоматты беру — сәтті.
- Жүйеге кіру және шығу — сәтті.
- Student арқылы жою сұранысы — бұғатталды.
- Admin арқылы студентті жою — сәтті.
- Қонақ пайдаланушы Login бетіне бағытталды.

### Кездескен мәселе және шешімі

Admin аккаунтын құру кезінде құпиясөзде сан
болмағандықтан Identity қате шығарды.
Құпиясөз қауіпсіздік талаптарына сәйкес жаңартылып,
Admin аккаунты сәтті құрылды.

### GitHub

https://github.com/Nurislam0707/UniversityDbApp
## Week 5 - Security corrections

- Added [Authorize] to TeachersController.
- Protected /teachers and /departments using RequireAuthorization().
- Anonymous users cannot access protected routes.

### Regression and security tests

| Test | Result |
|---|---|
| Anonymous GET /teachers | PASS |
| Anonymous GET /departments | PASS |
| Anonymous GET /Teachers/Create | PASS |
| Anonymous POST /Teachers/Create | PASS |
| Authenticated GET /teachers | PASS |
| Authenticated GET /departments | PASS |
| Authenticated GET /Teachers/Create | PASS |
| Authenticated teacher creation | PASS |
| Teacher saved to database | PASS |
| Student registration and login | PASS |
| Student delete button hidden | PASS |
| Student direct POST Delete denied | PASS |
| Admin login | PASS |
| Admin student deletion | PASS |

All listed regression tests passed.
Teacher creation requires authentication.
Student deletion requires the Admin role.

## 6-апта. Іздеу, пагинация және қауіпсіз файл жүктеу

### Жұмыстың мақсаты

ASP.NET Core MVC веб-қосымшасында студенттерді іздеу,
деректерді беттерге бөлу және профиль суреттерін
қауіпсіз жүктеу мүмкіндіктерін жүзеге асыру.

### Қолданылған технологиялар

- C#
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core 8.0.11
- ASP.NET Core Identity
- Microsoft SQL Server 2025
- Razor Views
- HTML және CSS
- LINQ
- IFormFile
- Git және GitHub

### Орындалған жұмыстар

- Student моделі құрылды.
- Students кестесі деректер базасына қосылды.
- ProfileImagePath өрісі қосылды.
- AddStudentProfiles миграциясы жасалды.
- Student және ApplicationUser байланысы орнатылды.
- Студенттерді аты, тегі және мамандығы бойынша іздеу жасалды.
- Іздеу мәтіні Trim арқылы өңделеді.
- AsNoTracking арқылы оқу сұраныстары оңтайландырылды.
- OrderBy, Skip және Take арқылы пагинация жасалды.
- Әр бетте 5 студент көрсетіледі.
- Беттер ауысқанда іздеу параметрі сақталады.
- Студент қосу формасы жасалды.
- Профиль суретін жүктеу мүмкіндігі қосылды.
- Суреті жоқ студенттерге стандартты аватар көрсетіледі.
- Файлдарды тексеру үшін ProfileImageService құрылды.
- Суреттерді көрсету үшін ProfileImagesController құрылды.
- Admin және Student рөлдерінің қолжетімділігі сақталды.

### Файл жүктеу қауіпсіздігі

- Тек JPG, JPEG және PNG форматтарына рұқсат беріледі.
- Файлдың максималды көлемі 2 МБ.
- Файл кеңейтімі сервер жағында тексеріледі.
- MIME түрі тексеріледі.
- Файлдың бастапқы байттары тексеріледі.
- Файл атауы GUID арқылы автоматты түрде жасалады.
- Суреттер wwwroot папкасынан тыс сақталады.
- Суреттер App_Data/uploads/students папкасына жүктеледі.
- Деректер базасында файлдың салыстырмалы жолы сақталады.
- Қате файл кезінде ModelState арқылы хабарлама көрсетіледі.
- Жарамсыз файл кезінде студент жазбасы сақталмайды.
- Профиль суреттері авторизацияланған контроллер арқылы көрсетіледі.
- App_Data папкасы .gitignore файлына қосылды.

### Рөлдік рұқсаттар

| Мүмкіндік | Қонақ | Student | Admin |
|---|---|---|---|
| Тіркелу | Иә | Иә | Иә |
| Студенттер тізімін көру | Жоқ | Иә | Иә |
| Студенттерді іздеу | Жоқ | Иә | Иә |
| Пагинацияны пайдалану | Жоқ | Иә | Иә |
| Профиль суретін көру | Жоқ | Иә | Иә |
| Студент қосу | Жоқ | Жоқ | Иә |
| Студентті жою | Жоқ | Жоқ | Иә |

### Деректер базасының миграциялары

1. 20261114055454_InitialDb
2. 20261128061701_AddIdentity
3. 20261205111751_AddStudentProfiles

### Жобаны іске қосу

Репозиторийді жүктеу:

```powershell
git clone https://github.com/Nurislam0707/UniversityDbApp.git
cd UniversityDbApp
```

UniversityDbApp.csproj орналасқан папкада:

```powershell
dotnet restore
dotnet ef database update
dotnet build
```

Admin аккаунтын README файлындағы 5-апта бөлімінде
көрсетілген User Secrets нұсқаулығы арқылы баптау қажет.

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:DOTNET_ENVIRONMENT = "Development"
dotnet run --no-launch-profile
```

Жоба мекенжайы:

http://localhost:5000

Жаңа миграция жасаудың қажеті жоқ.
Дайын миграциялар репозиторийде сақталады.

### Негізгі маршруттар

| Маршрут | Қызметі |
|---|---|
| /Account/Register | Тіркелу |
| /Account/Login | Жүйеге кіру |
| /Students | Студенттер тізімі |
| /Students?searchString=Аян | Студентті іздеу |
| /Students?page=2 | Екінші бет |
| /Students/Create | Студент қосу (Admin) |
| /Students/Delete | Студентті жою (POST, Admin) |
| /ProfileImages/Show/13 | Профиль суретін көрсету |
| /Account/AccessDenied | Рұқсат берілмеген бет |

### Тестілеу нәтижелері

| Тест | Нәтиже |
|---|---|
| Студентті аты бойынша іздеу | PASS |
| Мамандығы бойынша іздеу | PASS |
| Іздеу нәтижесі табылмауы | PASS |
| Пагинация | PASS |
| Бет ауысқанда іздеу мәтінінің сақталуы | PASS |
| Жарамды PNG суретін жүктеу | PASS |
| Суретті деректер базасымен байланыстыру | PASS |
| Профиль суретін көрсету | PASS |
| Стандартты аватарды көрсету | PASS |
| Қате форматтағы файлды қабылдамау | PASS |
| Қате файл кезінде студенттің сақталмауы | PASS |
| 2 МБ-тан үлкен файлды жүктеу | NOT TESTED |
| Admin арқылы студент қосу | PASS |
| Student үшін қосу батырмасының жасырылуы | PASS |
| Student үшін жою батырмасының жасырылуы | PASS |
| Student арқылы Create бетіне кіру | DENIED |
| Қонақ арқылы Students бетіне кіру | DENIED |
| Қонақ арқылы Create бетіне кіру | DENIED |
| Қонақ арқылы профиль суретін ашу | DENIED |
| Миграциялардың қолданылуы | PASS |
| App_Data папкасының Git-тен қорғалуы | PASS |

### SQL Server арқылы тексеру

```sql
USE UniversityDb;

SELECT Id, FirstName, LastName, Specialty, ProfileImagePath
FROM Students;

SELECT COUNT(*) AS TotalStudents
FROM Students;

SELECT * FROM __EFMigrationsHistory;
```

### Кездескен мәселе және шешімі

Мәселе: пайдаланушы жүктеген файлды бастапқы атауымен
сақтау файл атауларының қайталануына және қауіпсіздік
мәселелеріне алып келуі мүмкін.

Шешімі: файл атауын GUID арқылы генерациялау,
файл кеңейтімін, MIME түрін, бастапқы байттарын және
көлемін сервер жағында тексеру жүзеге асырылды.

Файлдар wwwroot папкасынан тыс сақталып,
авторизацияланған контроллер арқылы көрсетіледі.

### Рефлексия

HTML accept атрибуты файл таңдауды шектейді,
бірақ серверлік тексеруді алмастырмайды.

OrderBy қолданылмаған жағдайда пагинация кезінде
деректер қайталануы немесе кейбір жазбалар
көрсетілмей қалуы мүмкін.

Файлдарды ашық папкада сақтау қауіпсіздік тәуекелін
арттырады. Сондықтан жеке сақтау папкасы қолданылды.

### Тестілеу шектеулері

2 МБ көлем шектеуі кодта жүзеге асырылған,
бірақ үлкен файлмен практикалық тест аяқталмаған.
Жаңа POST маршруттарының барлық қауіпсіздік
сценарийлері толық регрессиялық тестілеуден өтпеген.

### GitHub репозиторийі

https://github.com/Nurislam0707/UniversityDbApp
