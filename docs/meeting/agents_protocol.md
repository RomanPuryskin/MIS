# Протокол большого технического собрания

Дата: 11.06.2026  
Тема: реализация медицинской информационной системы как C# desktop-приложения с PostgreSQL.

## Участники и зоны ответственности

| Участник | Зона | Результат |
|---|---|---|
| Архитектор | Общая архитектура | WPF + Core + Infrastructure + PostgreSQL, MVVM, RBAC, аудит |
| Инженер БД | PostgreSQL | `database/001_initial_schema.sql`, `database/002_seed_reference_data.sql`, `docs/database/schema.md` |
| UI/UX инженер | Desktop UI | WPF-shell, ViewModel, экраны регистратора, врача и администратора |
| Доменный инженер | Core | Сущности пациентов, расписаний, приемов, медзаписей, пользователей и аудита |
| Security-инженер | Безопасность | Матрица прав, правила паролей, сессий, аудита и immutable медзаписей |
| QA-инженер | Приемка | Acceptance checklist, smoke-тесты и risk register |
| Координатор | Интеграция | Нормализация кодировки, PostgreSQL-инфраструктура, README, запуск |

## Принятые решения

- Desktop UI реализуется на WPF `net8.0-windows`.
- Внутри desktop-приложения используется MVVM без тяжелых внешних UI-фреймворков.
- Доменный слой не зависит от UI, PostgreSQL и Npgsql.
- PostgreSQL-схема создается SQL-скриптами в схеме `mis`.
- Двойная запись на слот запрещается не только в UI, но и ограничениями БД.
- Аудит хранится append-only, update/delete запрещены триггером.
- Завершенная медицинская запись не редактируется напрямую; исправления идут через отдельную корректировку.
- Администратор не получает экран редактирования медицинской записи.
- Seed-пользователь `admin` заблокирован до замены placeholder-хеша.

## Что реализовано

- ТЗ в `tz_medical_information_system.md`.
- WPF desktop app в `src/MedInfoSystem.App`.
- Core domain model в `src/MedInfoSystem.Core`.
- PostgreSQL/Npgsql infrastructure в `src/MedInfoSystem.Infrastructure`.
- SQL schema и seed в `database`.
- Документы UI, security, database, domain и QA в `docs`.
- Docker Compose для PostgreSQL в `deploy/docker-compose.postgres.yml`.

## Ограничение окружения

В текущем окружении отсутствует `dotnet`, поэтому фактическая сборка и запуск не выполнялись. Проведены доступные проверки: XML-валидность XAML, поиск битой кодировки, отсутствие `TODO/FIXME` и явных `NotImplemented`.
