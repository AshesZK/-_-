# Методичка: перенос сайта в Android-приложение на C#

## 1. Что получится

Проект `BiyskVkus.Mobile` открывает сайт `https://biysk-vkus22.ru/page41562498.html`
внутри Android-приложения через `WebView`.

Такой подход подходит, если надо быстро сделать мобильную версию сайта без
полного переписывания страниц на нативные экраны.

## 2. Что установить

1. Установите Visual Studio 2022.
2. В установщике Visual Studio отметьте workload `Mobile development with .NET`.
3. Убедитесь, что вместе с workload установлены:
   - Android SDK;
   - Android Emulator;
   - .NET SDK с workload `android`.
   - JDK, который Visual Studio предлагает для Android-разработки.

Проверка в терминале:

```bash
dotnet --list-sdks
dotnet workload list
```

Если `android` workload не установлен:

```bash
dotnet workload install android
```

## 3. Как открыть проект

1. Откройте Visual Studio.
2. Нажмите `Open a project or solution`.
3. Выберите файл `BiyskVkus.sln`.
4. Вверху выберите проект запуска `BiyskVkus.Mobile`.
5. В списке устройств выберите Android-эмулятор или подключенный телефон.

## 4. Как запустить

В Visual Studio:

1. Нажмите зеленую кнопку запуска.
2. Дождитесь установки приложения на устройство.
3. Проверьте, что открылась страница сайта.
4. Нажмите `Назад`: если внутри сайта есть история переходов, приложение
   вернется на предыдущую страницу, а не закроется сразу.

Через терминал:

```bash
dotnet build BiyskVkus.sln -f net8.0-android
dotnet run --project BiyskVkus.Mobile/BiyskVkus.Mobile.csproj -f net8.0-android
```

## 5. Где что менять

- `BiyskVkus.Mobile/MainActivity.cs` - основная логика приложения.
- `HomeUrl` - адрес сайта, который открывается при старте.
- `Resources/drawable/app_icon.xml` - векторная иконка приложения.
- `Resources/drawable/splash_background.xml` - фон стартового экрана.
- `Resources/values/styles.xml` - темы обычного экрана и splash screen.
- `AndroidManifest.xml` - разрешения Android, включая доступ в интернет.
- `Resources/values/strings.xml` - название приложения.
- `BiyskVkus.Mobile.csproj` - настройки сборки Android-проекта.

## 6. Зачем нужен каждый важный фрагмент

### `WebView`

`WebView` показывает сайт внутри приложения. Пользователь не уходит в Chrome.

### `JavaScriptEnabled`

Многие современные сайты используют JavaScript для меню, форм, корзины и
анимаций. Без этой настройки часть сайта может не работать.

### `DomStorageEnabled`

Разрешает сайту использовать localStorage/sessionStorage. Это часто нужно для
корзины, формы заказа и сохранения состояния интерфейса.

### `OnBackPressed`

Делает кнопку `Назад` удобной: сначала возвращает пользователя на предыдущую
страницу сайта, и только потом закрывает приложение.

### `WebViewClient`

Оставляет переходы по страницам сайта внутри приложения и показывает понятную
ошибку, если страницу не удалось загрузить.

## 7. Как собрать APK

Debug APK:

```bash
dotnet build BiyskVkus.Mobile/BiyskVkus.Mobile.csproj -f net8.0-android -c Debug
```

Release APK:

```bash
dotnet publish BiyskVkus.Mobile/BiyskVkus.Mobile.csproj -f net8.0-android -c Release
```

Для публикации в Google Play понадобится подписанный `aab`/`apk`, keystore и
настройки подписи в Visual Studio или через параметры `dotnet publish`.

## 8. Что улучшить дальше

- Заменить временную векторную иконку на финальный брендовый логотип.
- Добавить pull-to-refresh.
- Добавить нижнее меню с быстрыми ссылками.
- Согласовать с владельцем сайта адаптивную верстку под мобильный экран.
