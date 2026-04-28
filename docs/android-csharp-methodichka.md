# Методичка: код, запуск и сборка Android-приложения на C#

## 1. Что это за приложение

`BiyskVkus.Mobile` - Android-приложение на C#/.NET Android для сайта
`https://biysk-vkus22.ru/page41562498.html`.

Приложение не переписывает сайт в нативные экраны. Оно открывает сайт внутри
`WebView`, добавляет splash screen, иконку, прогресс загрузки, кнопку `Назад`,
обработку внешних ссылок и экран ошибки сети.

## 2. Что установить

1. Установите Visual Studio 2022.
2. Откройте `Visual Studio Installer`.
3. Нажмите `Modify` у установленной Visual Studio.
4. Отметьте workload `Mobile development with .NET`.
5. Убедитесь, что вместе с ним установлены:
   - Android SDK;
   - Android Emulator;
   - JDK для Android-разработки;
   - .NET SDK;
   - workload `android`.

Проверка через терминал:

```bash
dotnet --list-sdks
dotnet workload list
```

Если в списке workload нет `android`, установите его:

```bash
dotnet workload install android
```

## 3. Карта проекта

```text
BiyskVkus.sln
BiyskVkus.Mobile/
  BiyskVkus.Mobile.csproj
  AndroidManifest.xml
  MainActivity.cs
  Resources/
    drawable/
      app_icon.xml
      splash_background.xml
    values/
      strings.xml
      styles.xml
    values-v31/
      styles.xml
docs/
  android-csharp-methodichka.md
```

Главные файлы:

- `BiyskVkus.sln` - solution, который открывается в Visual Studio.
- `BiyskVkus.Mobile/BiyskVkus.Mobile.csproj` - настройки Android-проекта.
- `BiyskVkus.Mobile/MainActivity.cs` - основной код приложения.
- `BiyskVkus.Mobile/AndroidManifest.xml` - разрешения и настройки Android.
- `Resources/drawable/app_icon.xml` - векторная иконка приложения.
- `Resources/drawable/splash_background.xml` - splash screen для Android до 12.
- `Resources/values/styles.xml` - основная тема и splash-тема.
- `Resources/values-v31/styles.xml` - splash-тема для Android 12+.
- `Resources/values/strings.xml` - название приложения.

## 4. Разбор кода

### `BiyskVkus.Mobile.csproj`

Этот файл говорит .NET, что проект надо собирать как Android-приложение:

- `TargetFramework` = `net8.0-android`;
- `ApplicationId` = пакет приложения `ru.biyskvkus22.mobile`;
- `ApplicationVersion` и `ApplicationDisplayVersion` = версия приложения;
- `ApplicationIcon` = путь к иконке;
- `AndroidMinSdkVersion` = минимальная версия Android;
- `AndroidTargetSdkVersion` = целевая версия Android.

Версию приложения перед публикацией меняют здесь:

```xml
<ApplicationVersion>2</ApplicationVersion>
<ApplicationDisplayVersion>1.1</ApplicationDisplayVersion>
```

### `MainActivity.cs`

`MainActivity` - первый экран приложения.

Важные части:

- `HomeUrl` - адрес сайта, который открывается при запуске.
- `Theme = "@style/AppTheme.Splash"` - сначала показывается splash screen.
- `SetTheme(Resource.Style.AppTheme)` - после старта включается обычная тема.
- `CreateLayout()` - создает интерфейс из кода: `WebView`, progress bar и экран ошибки.
- `ConfigureWebView()` - включает JavaScript, DOM storage и настройки отображения сайта.
- `LoadSite()` - загружает сайт.
- `OnBackPressed()` - кнопка `Назад` сначала возвращает назад внутри сайта.
- `AppWebViewClient` - контролирует переходы и ошибки загрузки.
- `AppWebChromeClient` - обновляет полосу прогресса.

Чтобы поменять сайт, измените:

```csharp
private const string HomeUrl = "https://biysk-vkus22.ru/page41562498.html";
```

### `AndroidManifest.xml`

Здесь включены разрешения Android:

- `INTERNET` - нужен для загрузки сайта;
- `ACCESS_NETWORK_STATE` - нужен для проверки состояния сети;
- `android:icon="@drawable/app_icon"` - иконка приложения;
- `android:theme="@style/AppTheme"` - базовая тема приложения.

### Ресурсы

`app_icon.xml` - временная векторная иконка. Ее можно заменить на финальный
логотип, когда будет готов брендовый файл.

`splash_background.xml` - фон стартового экрана для Android до 12.

`values-v31/styles.xml` - официальный splash screen для Android 12+:

- `windowSplashScreenBackground` - цвет фона;
- `windowSplashScreenAnimatedIcon` - иконка в центре;
- `postSplashScreenTheme` - тема после splash screen.

## 5. Как открыть в Visual Studio

1. Откройте Visual Studio 2022.
2. Нажмите `Open a project or solution`.
3. Выберите файл `BiyskVkus.sln`.
4. В `Solution Explorer` проверьте, что есть проект `BiyskVkus.Mobile`.
5. В верхней панели выберите:
   - конфигурацию `Debug`;
   - устройство: Android Emulator или подключенный телефон;
   - стартовый проект `BiyskVkus.Mobile`.

Если проект не выбран как стартовый:

1. Нажмите правой кнопкой на `BiyskVkus.Mobile`.
2. Нажмите `Set as Startup Project`.

## 6. Как запустить на эмуляторе

1. В Visual Studio откройте список устройств.
2. Выберите существующий Android Emulator.
3. Если эмулятора нет, откройте `Tools > Android > Android Device Manager`.
4. Создайте устройство, например `Pixel 5` или `Pixel 6`.
5. Нажмите зеленую кнопку запуска.
6. Дождитесь сборки, установки и открытия приложения.

Что проверить:

- появился splash screen с иконкой;
- открылся сайт внутри приложения;
- нет браузерной адресной строки;
- кнопка `Назад` работает внутри истории сайта;
- при отключенном интернете появляется экран `Не удалось открыть сайт`.

## 7. Как запустить на телефоне

1. На телефоне включите режим разработчика.
2. Включите `USB debugging`.
3. Подключите телефон кабелем.
4. Подтвердите RSA-ключ от компьютера на телефоне.
5. В Visual Studio выберите телефон в списке устройств.
6. Нажмите зеленую кнопку запуска.

Проверка через терминал:

```bash
adb devices
```

Телефон должен быть в статусе `device`, не `unauthorized`.

## 8. Запуск через терминал

Сборка Debug:

```bash
dotnet build BiyskVkus.Mobile/BiyskVkus.Mobile.csproj -f net8.0-android -c Debug
```

Запуск на подключенном устройстве:

```bash
dotnet build BiyskVkus.Mobile/BiyskVkus.Mobile.csproj -f net8.0-android -c Debug -t:Run
```

Если открываете весь solution:

```bash
dotnet build BiyskVkus.sln -f net8.0-android -c Debug
```

## 9. Как собрать APK для теста

Debug APK подходит для быстрой проверки на телефоне:

```bash
dotnet build BiyskVkus.Mobile/BiyskVkus.Mobile.csproj -f net8.0-android -c Debug
```

После сборки ищите APK примерно здесь:

```text
BiyskVkus.Mobile/bin/Debug/net8.0-android/
```

Точное имя файла может отличаться в зависимости от версии .NET Android SDK.

Установка APK на телефон:

```bash
adb install -r path/to/app.apk
```

Если Android ругается на подпись старой версии:

```bash
adb uninstall ru.biyskvkus22.mobile
adb install path/to/app.apk
```

## 10. Как собрать Release

Release-сборка:

```bash
dotnet publish BiyskVkus.Mobile/BiyskVkus.Mobile.csproj -f net8.0-android -c Release
```

Артефакты ищите примерно здесь:

```text
BiyskVkus.Mobile/bin/Release/net8.0-android/publish/
```

Для Google Play обычно нужен `.aab`, а для ручной установки можно использовать
`.apk`. Для настоящей публикации понадобится keystore и подпись приложения.

## 11. Подписанная сборка

Создайте keystore один раз:

```bash
keytool -genkeypair -v -keystore biysk-vkus.keystore -alias biysk-vkus -keyalg RSA -keysize 2048 -validity 10000
```

Пример публикации с подписью:

```bash
dotnet publish BiyskVkus.Mobile/BiyskVkus.Mobile.csproj -f net8.0-android -c Release -p:AndroidKeyStore=true -p:AndroidSigningKeyStore=biysk-vkus.keystore -p:AndroidSigningKeyAlias=biysk-vkus
```

Пароли лучше вводить через защищенные настройки Visual Studio или CI/CD secrets,
а не хранить в репозитории.

## 12. Типичные проблемы

### `dotnet: command not found`

Не установлен .NET SDK. Установите Visual Studio workload
`Mobile development with .NET` или отдельный .NET SDK.

### `The Android SDK directory could not be found`

Visual Studio не видит Android SDK. Проверьте:

- `Tools > Options > Xamarin > Android Settings`;
- путь к Android SDK;
- установленный workload `Mobile development with .NET`.

### Устройство не видно

Проверьте:

- включен `USB debugging`;
- телефон подтвердил RSA-ключ;
- команда `adb devices` показывает устройство;
- кабель поддерживает передачу данных.

### Сайт не открывается

Проверьте:

- интернет на телефоне;
- доступность `https://biysk-vkus22.ru/page41562498.html`;
- разрешение `INTERNET` в `AndroidManifest.xml`.

## 13. Чеклист перед передачей APK

- Приложение запускается на реальном телефоне.
- Splash screen показывается при старте.
- Иконка отображается в launcher.
- Сайт открывается внутри приложения.
- Внешние ссылки `tel:` и `mailto:` открывают системные приложения.
- Кнопка `Назад` сначала работает внутри сайта.
- При ошибке сети показывается экран повтора.
- Версия в `BiyskVkus.Mobile.csproj` обновлена.
- Release APK/AAB подписан правильным keystore.

## 14. Что улучшить дальше

- Заменить временную векторную иконку на финальный брендовый логотип.
- Добавить pull-to-refresh.
- Добавить нижнее меню с быстрыми ссылками.
- Добавить нативную кнопку звонка.
- Согласовать с владельцем сайта адаптивную верстку под мобильный экран.
