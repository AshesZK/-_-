# Biysk Vkus Android

Android-приложение на C#/.NET Android для сайта `https://biysk-vkus22.ru/page41562498.html`.

Проект сделан как аккуратная мобильная оболочка: сайт открывается внутри `WebView`, переходы по `http`/`https` остаются в приложении, а внешние схемы (`tel:`, `mailto:` и похожие) открываются системными приложениями. При ошибке загрузки пользователь видит понятное сообщение и кнопку повтора.

## Что внутри

- `BiyskVkus.Mobile/` - Android-приложение на C#.
- `BiyskVkus.Mobile/MainActivity.cs` - основной экран, настройка `WebView`, обработка ошибок и кнопка повтора.
- `docs/android-csharp-methodichka.md` - методичка: куда нажимать в IDE, как собрать APK и как проверить приложение.

## Быстрый запуск

Нужны Android SDK и .NET SDK с workload `android`.

```bash
dotnet workload install android
dotnet build BiyskVkus.Mobile/BiyskVkus.Mobile.csproj -f net8.0-android
dotnet publish BiyskVkus.Mobile/BiyskVkus.Mobile.csproj -f net8.0-android -c Release
```

Подробная инструкция лежит в `docs/android-csharp-methodichka.md`.