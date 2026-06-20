# Лабораторная работа 13

## Маска ввода и валидация Email

Выполнил: Кунёв Антон

### Описание

Проект сделан на Windows Forms (.NET Framework) с использованием Entity Framework.
В работе используется база данных `User_Data` с таблицами `Users` и `Roles`.

В приложении реализовано:

- вывод пользователей в `DataGridView`;
- форма добавления нового пользователя;
- выбор роли через `ComboBox`;
- выбор пола через `RadioButton`;
- маска ввода телефона `+7 (000) 000-00-00`;
- проверка Email через регулярное выражение;
- проверка совпадения пароля и повтора пароля;
- сохранение нового пользователя в базу данных.

### Состав проекта

- `LabWork13.slnx` - файл решения;
- `LabWork13_Kunev_Anton` - проект Windows Forms;
- `User_Data.sql` - скрипт для создания базы данных;
- `DBContext` - классы модели Entity Framework;
- `MainForm` - форма со списком пользователей;
- `FormAddUsers` - форма добавления пользователя.

### Как запустить

1. Открыть SQL Server Management Studio.
2. Подключиться к серверу `localhost\SQLEXPRESS` через проверку подлинности Windows.
3. Выполнить скрипт `User_Data.sql`.
4. Открыть решение `LabWork13.slnx` в Visual Studio.
5. Проверить строку подключения в `App.config`.
6. Запустить проект.

Строка подключения настроена на локальный SQL Server Express:

```xml
data source=localhost\SQLEXPRESS;initial catalog=User_Data;integrated security=True;encrypt=False
```

