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
