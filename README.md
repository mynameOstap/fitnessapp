# FitnessApp

Веб-додаток для планування тренувань і відстеження прогресу. Курсова робота, варіант 4.

## Можливості

- реєстрація, вхід і профіль: стать, вік, вага, зріст;
- бібліотека тренувань: кардіо, силові, йога;
- індивідуальні програми: складені вручну або підібрані під ціль;
- журнал тренувань, розрахунок калорій, історія ваги;
- нагадування за розкладом і сповіщення;
- досягнення, рейтинг, челенджі;
- звіти: прогрес користувача, найпопулярніші тренування, середня активність;
- адмін-панель для тренувань, вправ і челенджів.

## Технології

| Частина | Стек |
|---|---|
| Сервер | ASP.NET Core Web API (.NET 10), Entity Framework Core, SQLite, JWT |
| Клієнт | React, TypeScript, Vite, React Router, Recharts |
| Тести | xUnit |

## Запуск

Потрібні [.NET SDK 10](https://dotnet.microsoft.com/download) і [Node.js 24](https://nodejs.org).

1. Завантаж проєкт:

   ```powershell
   git clone https://github.com/mynameOstap/fitnessapp.git
   cd fitnessapp
   ```

2. Запусти сервер:

   ```powershell
   dotnet run --project server/FitnessApp.Api
   ```

   База `fitness.db` створиться і заповниться початковими даними сама.

3. В окремому терміналі запусти клієнт:

   ```powershell
   npm install --prefix client
   npm run dev --prefix client
   ```

4. Відкрий http://localhost:5173.

Сервер працює на порту 5091. Опис API у форматі OpenAPI: http://localhost:5091/openapi/v1.json.

### Адміністратор

Обліковий запис створюється під час першого запуску. Email і пароль записані в `server/FitnessApp.Api/appsettings.Development.json`, у розділі `Admin`. Вони призначені лише для локальної розробки.

### Налаштування поза режимом розробки

| Змінна середовища | Призначення |
|---|---|
| `Jwt__Key` | ключ підпису токенів, щонайменше 32 символи, обов'язковий |
| `Admin__Email`, `Admin__Password` | обліковий запис адміністратора |
| `ConnectionStrings__Default` | розташування бази SQLite |

## Тести

```powershell
dotnet test
```

## Структура

```text
client/src
  api          запити до сервера і типи
  components   спільні компоненти
  hooks        спільна логіка сторінок
  pages        сторінки, admin – адмін-панель
server/FitnessApp.Api
  Background   фонова розсилка нагадувань
  Contracts    запити й відповіді API
  Controllers  REST-ендпоінти
  Data         контекст бази, міграції, початкові дані
  Models       сутності
  Patterns     патерни GoF
  Services     бізнес-логіка
server/FitnessApp.Tests
docs           діаграми
```

## Патерни GoF

| Патерн | Де |
|---|---|
| Factory Method | [Patterns/Factories](server/FitnessApp.Api/Patterns/Factories) |
| Builder | [Patterns/Builders](server/FitnessApp.Api/Patterns/Builders) |
| Strategy | [Patterns/Strategies](server/FitnessApp.Api/Patterns/Strategies) |
| Observer | [Patterns/Observers](server/FitnessApp.Api/Patterns/Observers) |
| Template Method | [Patterns/Reports](server/FitnessApp.Api/Patterns/Reports) |

## Документація

- [Use Case діаграма](docs/use-cases.md)
- [Діаграми класів](docs/class-diagram.md)
