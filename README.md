# Медицинская информационная система

Desktop-прототип МИС на C# WPF с PostgreSQL-схемой. Реализованы рабочие места регистратора, врача и администратора системы, доменная модель, SQL-схема БД, seed-данные, модель безопасности и QA-документация.

## Состав проекта

- `src/MedInfoSystem.App` - WPF desktop-приложение на `net8.0-windows`.
- `src/MedInfoSystem.Core` - доменные сущности, статусы, политики и сервисные контракты.
- `src/MedInfoSystem.Infrastructure` - слой PostgreSQL/Npgsql: подключение, health-check, пациенты, запись на прием, аудит.
- `database` - SQL-схема PostgreSQL и seed-данные.
- `docs` - архитектурные, UI, security, database и QA-документы.
- `deploy/docker-compose.postgres.yml` - локальный PostgreSQL для разработки.

## Требования

- Windows.
- .NET SDK 8.0 или новее.
- Docker Desktop или установленный PostgreSQL 16.

В текущем окружении Codex `dotnet` не найден, поэтому сборка здесь не запускалась.

## Запуск БД через Docker

```powershell
docker compose -f deploy/docker-compose.postgres.yml up -d
```

При первом запуске PostgreSQL автоматически применит:

```text
database/001_initial_schema.sql
database/002_seed_reference_data.sql
```

Seed-пользователь `admin` намеренно заблокирован и содержит placeholder-хеш. Перед реальной эксплуатацией нужно заменить `REPLACE_WITH_ARGON2ID_HASH_BEFORE_ENABLE` на настоящий hash и разблокировать учетную запись.

## Запуск desktop-приложения

```powershell
dotnet restore src/MedInfoSystem.App/MedInfoSystem.App.csproj
dotnet build src/MedInfoSystem.App/MedInfoSystem.App.csproj
dotnet run --project src/MedInfoSystem.App/MedInfoSystem.App.csproj
```

Текущий WPF-интерфейс работает в демонстрационном режиме на `MockMedicalData`, чтобы можно было проверить навигацию и основные сценарии без подключения реальной БД.

## Роли в UI

- Регистратор: обзор, регистратура, карточка пациента, расписание и запись.
- Врач: обзор, кабинет врача, карточка пациента, медицинская запись.
- Администратор: обзор, администрирование, карточка пациента, расписание.

Администратор не получает редактор медицинской записи, потому что по ТЗ он не должен менять врачебные записи без отдельного служебного сценария и аудита.

## Что реализовано на уровне БД

- RBAC: пользователи, роли, права.
- Пациенты и документы.
- Врачи, специальности, кабинеты.
- Расписание, блокировки, слоты.
- Приемы и защита от двойной записи.
- Медицинские записи, корректировки и запрет физического удаления завершенных записей.
- Append-only аудит.

## Следующий технический шаг

Подключить реальные сервисы инфраструктуры к ViewModel вместо `MockMedicalData`, добавить полноценную аутентификацию и хранение строки подключения через DPAPI или Windows Credential Manager.
