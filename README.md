# Последняя жемчужина ⚓

Морская пошаговая дуэль с капитаном на C# и Windows Forms. У каждого по 6 HP. Пули наносят урон, а жемчужина при выстреле в себя сохраняет ход.

![Каюта капитана](Game/Assets/scene.jpg)

## Как запустить на Windows x64

1. Нажми **Code → Download ZIP** и распакуй весь архив.
2. Для запуска готовой игры открой `Published/Pearl.exe`. Понадобится .NET Desktop Runtime 8 x64.
3. Чтобы изучить или изменить код, открой `Pearl.sln` в Visual Studio 2022 с компонентом «Разработка классических приложений .NET» и .NET 8. Нажми **F5**.

## Где что находится

- [Правила и замена графики](README.txt)
- [Игрок и предметы](Game/Models.cs)
- [Барабан, смена ходов и бот](Game/GameEngine.cs)
- [Рекорды](Game/ScoreRepository.cs)
- [Интерфейс](Game/MainForm.cs)

Для проверки логики на Windows, macOS или Linux установи .NET 8 SDK и выполни в корне проекта `dotnet run --project Checks`.
