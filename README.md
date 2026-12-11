# КонтрОрдер — система учёта заказов контроллеров

Курс: Б1.В.ДЭ.01.02.02 · КГЭУ  
Студент: Абдуллина Айсылу Фанисовна · Группа: ТРИС-1-23  
Тема: «Разработка системы учёта заказов контроллеров на предприятии (КонтрОрдер)»  
Заказчик предметной области: АО «НИЦ „Инкомсистем“», производственный участок.

## Назначение
Система регистрирует и сопровождает заказы на контроллеры: менеджер создаёт заказ, начальник участка назначает инженера, инженер меняет состояние назначенного заказа.

## Стек и структура
- Frontend: Vue 3, Vue Router, Vite.
- Backend: ASP.NET Core Web API (.NET 8), EF Core, PostgreSQL.
- `frontend/` — клиент; `backend/` — API; `db/` — SQL-схема; `docs/` — архитектура, требования, API и отчёты.

## Требования
- .NET 8 SDK, Node.js 20+, npm.
- PostgreSQL 14+.
- Доступные локальные порты 5000 и 5173.

## Запуск локального стенда

### 1. База данных
Создайте PostgreSQL базу `kontrorder`. Настройте секрет подключения (не сохраняйте пароль в Git):
```bash
cd backend
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=kontrorder;Username=postgres;Password=YOUR_PASSWORD"
dotnet user-secrets set "Jwt:Key" "CHANGE-THIS-TO-A-RANDOM-SECRET-OF-AT-LEAST-32-BYTES"
```
При старте API EF Core применит миграции, затем DbSeeder добавит демонстрационные записи, если таблицы пусты.

### 2. Backend
Для локальной разработки задайте отдельный JWT-ключ через User Secrets.
```bash
cd backend
dotnet restore
dotnet run
```
API: http://localhost:5000 · Swagger (Development): http://localhost:5000/swagger.

### 3. Frontend
```bash
cd frontend
npm install
# скопируйте .env.example в .env; по умолчанию VITE_USE_MOCK=false
npm run dev
```
Клиент: http://localhost:5173.

## Демонстрационные учётные записи
При первой инициализации пустой БД создаются следующие пользователи. Для всех пароль: `Demo123!`.

| Роль | Email |
|---|---|
| Менеджер | l.mustafina@incomsystem.local |
| Начальник участка | r.fattakhov@incomsystem.local |
| Инженер | r.akhmetov@incomsystem.local |
| Инженер | g.safina@incomsystem.local |
| Инженер | t.khairullin@incomsystem.local |

## Реализованный функционал
- Вход по email/паролю, выдача JWT на 8 часов.
- Проверка ролей на сервере: Manager — создание заказа; Chief — назначение исполнителя; Engineer — изменение статуса.
- Просмотр списка заказов; инженеру показываются только назначенные ему записи.
- Валидация полей и бизнес-переходов статусов; ответы 400/401/403/404/409.
- Mock/API режим конфигурируется через `VITE_USE_MOCK`; полноценные роли доступны в API-режиме.

## Лабораторные работы

1. [Лабораторная работа №1 — Анализ предметной области и формирование требований](docs/reports/lab-01.md)
2. [Лабораторная работа №2 — Архитектура системы и модель данных](docs/reports/lab-02.md)
3. [Лабораторная работа №3 — Vue 3: создание каркаса и экранов](docs/reports/lab-03.md)
4. [Лабораторная работа №4 — Vue 3: компоненты и маршрутизация](docs/reports/lab-04.md)
5. [Лабораторная работа №5 — Формы, список заказов и локальное состояние](docs/reports/lab-05.md)
6. [Лабораторная работа №6 — Клиент API, mock-режим и обработка ошибок](docs/reports/lab-06.md)
7. [Лабораторная работа №7 — ASP.NET Core: серверный Web API](docs/reports/lab-07.md)
8. [Лабораторная работа №8 — REST API и бизнес-правила заказов](docs/reports/lab-08.md)
9. [Лабораторная работа №9 — PostgreSQL и SQL-запросы](docs/reports/lab-09.md)
10. [Лабораторная работа №10 — Entity Framework Core и сохранение данных](docs/reports/lab-10.md)
11. [Лабораторная работа №11 — Аутентификация и разграничение прав](docs/reports/lab-11.md)
12. [Лабораторная работа №12 — Интеграция и тестирование](docs/reports/lab-12.md)
13. [Лабораторная работа №13 — Предзащита](docs/reports/lab-13.md)

### Материалы ЛР13
- [Методичка ЛР13 — Предзащита](https://martitrofan.github.io/ris-web-labs-2026/#/labs/13/method)
- [Пояснительная записка курсовой работы](docs/kursovaya-zapiska.md)
- [Приёмочная проверка трёх критериев ЛР1](docs/acceptance-check.md)
- [Журнал дефектов](docs/known-defects.md)
- [Чек-лист предзащиты и демо на 7 минут](docs/predefense-check.md)
