<div align="center">

# 🍷 KVINT — Backend API

**REST API для мобильного приложения и веб-интерфейса магазина вин и коньяков Молдовы**

[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-8.0-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/)
[![Entity Framework](https://img.shields.io/badge/EF_Core-8.0-512BD4?style=flat-square&logo=dotnet)](https://docs.microsoft.com/ef/)
[![SQL Server](https://img.shields.io/badge/SQL_Server-2022-CC2927?style=flat-square&logo=microsoftsqlserver)](https://www.microsoft.com/sql-server)
[![JWT](https://img.shields.io/badge/JWT-Auth-000000?style=flat-square&logo=jsonwebtokens)](https://jwt.io/)
[![Swagger](https://img.shields.io/badge/Swagger-UI-85EA2D?style=flat-square&logo=swagger)](https://swagger.io/)

</div>

---

## Архитектура

Проект построен по принципам **Clean Architecture** и разделён на четыре слоя:

```
KVINT/
├── KVINT.Core/              # Сущности, DTO, интерфейсы — нет зависимостей
├── KVINT.Infrastructure/    # EF Core, репозитории, JWT, seed-данные
├── KVINT.Services/          # Бизнес-логика, реализация сервисов
└── KVINT.API/               # Контроллеры, middleware, миграции, конфигурация
```

Зависимости направлены только внутрь: `API → Services → Infrastructure → Core`. Бизнес-логика не знает о базе данных; база данных не знает о HTTP.

---

## Стек технологий

| Слой | Технология |
|------|-----------|
| Фреймворк | ASP.NET Core 8 |
| База данных | SQL Server + Entity Framework Core 8 |
| Аутентификация | ASP.NET Identity + JWT Bearer |
| Документация | Swagger / OpenAPI |
| Паттерн доступа к данным | Repository + Unit of Work |
| Архитектура | Clean Architecture |

---

## API — список эндпоинтов

### Auth
| Метод | Маршрут | Описание |
|-------|---------|----------|
| `POST` | `/api/Auth/register` | Регистрация нового покупателя |
| `POST` | `/api/Auth/login` | Вход, получение JWT-токена |
| `GET` | `/api/Auth/me` | Текущий пользователь (требует токен) |

### Каталог
| Метод | Маршрут | Описание |
|-------|---------|----------|
| `GET` | `/api/Product` | Список продуктов (с фильтрами) |
| `GET` | `/api/Product/{id}` | Карточка продукта |
| `POST` | `/api/Product` | Создать продукт (Admin) |
| `PUT` | `/api/Product/{id}` | Обновить продукт (Admin) |
| `DELETE` | `/api/Product/{id}` | Удалить продукт (Admin) |
| `GET` | `/api/Category` | Дерево категорий |
| `GET` | `/api/ProductVariant/{productId}` | Варианты (объём, год) |
| `POST` | `/api/ProductImage` | Загрузить изображение (Admin) |

### Корзина и заказы
| Метод | Маршрут | Описание |
|-------|---------|----------|
| `GET` | `/api/Cart` | Корзина текущего пользователя |
| `POST` | `/api/Cart/add` | Добавить товар в корзину |
| `DELETE` | `/api/Cart/remove/{itemId}` | Удалить позицию |
| `POST` | `/api/Order` | Оформить заказ |
| `GET` | `/api/Order` | История заказов |
| `GET` | `/api/Order/{id}` | Детали заказа |

### Прочее
| Маршрут | Описание |
|---------|----------|
| `/api/Favorite` | Избранное (toggle) |
| `/api/ProductReview` | Отзывы |
| `/api/Notification` | Уведомления |
| `/api/SupportTicket` | Тикеты поддержки |
| `/api/StoreLocation` | Точки самовывоза |
| `/api/Payment` | Платежи |
| `/api/CustomerAddress` | Адреса доставки |

---

## Запуск

### Требования
- .NET 8 SDK
- SQL Server (или SQL Server Express)

### Шаги

**1. Клонировать репозиторий**
```bash
git clone https://github.com/ТВОЙ_ЛОГИН/kvint-backend.git
cd kvint-backend
```

**2. Настроить строку подключения**

Отредактируй `KVINT.API/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=ИМЯ_СЕРВЕРА;Database=KvintDataBase;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

**3. Настроить JWT**

Отредактируй `KVINT.API/appsettings.Development.json`:
```json
{
  "JwtSettings": {
    "SecretKey": "МИНИМУМ_32_СИМВОЛА_СЛУЧАЙНОЙ_СТРОКИ",
    "Issuer": "https://kvint.md",
    "Audience": "https://kvint.md",
    "TokenLifetimeMinutes": 1440
  }
}
```

**4. Запустить**
```bash
cd KVINT.API
dotnet run
```

При первом запуске автоматически применяются миграции и создаётся администратор:
- Email: `admin@kvint.md`
- Пароль: `Admin123!`

**5. Swagger UI**

Откройте в браузере: `https://localhost:{PORT}/swagger`

---

## Структура базы данных

Основные сущности и их связи:

```
Customer ──< Order ──< OrderItem >── Product
    │                                   │
    ├──< Cart ──< CartItem >────────────┤
    │                                   │
    ├──< Favorite ──< FavoriteItem >────┤
    │                                   │
    └──< CustomerAddress            └── ProductVariant
                                    └── ProductImage
                                    └── ProductReview
```

---

## Безопасность

- Пароли хэшируются через ASP.NET Identity (PBKDF2 + соль)
- JWT-токены имеют срок жизни 24 часа
- Роли: `Admin`, `Customer`, `Moderator`
- Эндпоинты администратора защищены атрибутом `[Authorize(Roles = "Admin")]`
- Глобальный `ExceptionMiddleware` перехватывает ошибки — стектрейс не утекает в ответ

---

<div align="center">

Дипломный проект · 2026

</div>
