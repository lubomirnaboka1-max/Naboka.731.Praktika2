# Сайт авіакомпанії — варіант 20
.NET 8, Razor Pages, EF Core, SQLite, Identity.
Розпакуйте архів. Запустіть Start.bat. Потрібен .NET 8 SDK та інтернет для першого відновлення NuGet. База airline.db створюється автоматично через EnsureCreated; SQL Server не потрібен. Адреса http://localhost:5050. Не закривайте консоль.
Для адміністратора у терміналі проєкту: dotnet user-secrets set Seed:AdminEmail admin@example.test та dotnet user-secrets set Seed:AdminPassword "YourOwnStrongPassword1!" (замініть пароль власним). Перезапустіть сайт. Звичайний користувач реєструється через меню.
Ця версія використовує SQLite та EnsureCreated замість міграцій SQL Server, тому відрізняється від вимог практикуму щодо міграцій. Збірку в цьому середовищі не перевірено. Bootstrap через CDN.

Вхід і реєстрація: власні сторінки /Account/Login та /Account/Register. Нові користувачі отримують роль User.
