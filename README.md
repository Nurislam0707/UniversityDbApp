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
