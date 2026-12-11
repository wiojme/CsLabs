using System;

internal static class CharacterMenu
{
    public static void Run(Character character)
    {
        PrintCharacter(character);

        while (true)
        {
            PrintMenu();
            string? choice = Console.ReadLine();

            if (choice == null || choice == "0")
            {
                return;
            }

            try
            {
                ExecuteChoice(character, choice);
            }
            catch (Exception exception) when (exception is ArgumentException or
                InvalidOperationException or OverflowException)
            {
                Console.WriteLine($"Ошибка: {exception.Message}");
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1. Информация о персонаже");
        Console.WriteLine("2. Получить урон");
        Console.WriteLine("3. Восстановить здоровье");
        Console.WriteLine("4. Получить опыт");
        Console.WriteLine("5. Повысить уровень");
        Console.WriteLine("6. Получить золото");
        Console.WriteLine("7. Потратить золото");
        Console.WriteLine("0. Выход");
        Console.Write("Выберите действие: ");
    }

    private static void ExecuteChoice(Character character, string choice)
    {
        switch (choice)
        {
            case "1":
                PrintCharacter(character);
                break;
            case "2":
                if (TryReadAmount(out int damage))
                {
                    character.TakeDamage(damage);
                    Console.WriteLine($"Здоровье: {character.Health}/{character.MaxHealth}");
                }
                break;
            case "3":
                if (TryReadAmount(out int healing))
                {
                    character.Heal(healing);
                    Console.WriteLine($"Здоровье: {character.Health}/{character.MaxHealth}");
                }
                break;
            case "4":
                if (TryReadAmount(out int experience))
                {
                    character.GainExperience(experience);
                    Console.WriteLine($"Опыт: {character.Experience}");
                }
                break;
            case "5":
                character.LevelUp();
                Console.WriteLine($"Уровень: {character.Level}");
                break;
            case "6":
                if (TryReadAmount(out int receivedGold))
                {
                    character.GainGold(receivedGold);
                    Console.WriteLine($"Золото: {character.Gold}");
                }
                break;
            case "7":
                if (TryReadAmount(out int spentGold))
                {
                    character.SpendGold(spentGold);
                    Console.WriteLine($"Золото: {character.Gold}");
                }
                break;
            default:
                Console.WriteLine("Неверный пункт меню.");
                break;
        }
    }

    private static bool TryReadAmount(out int amount)
    {
        Console.Write("Введите количество: ");

        if (int.TryParse(Console.ReadLine(), out amount))
        {
            return true;
        }

        Console.WriteLine("Ошибка: введите целое число.");
        return false;
    }

    private static void PrintCharacter(Character character)
    {
        Console.WriteLine($"Имя: {character.Name}");
        Console.WriteLine($"Класс: {character.CharacterClass}");
        Console.WriteLine($"Уровень: {character.Level}");
        Console.WriteLine($"Опыт: {character.Experience}");
        Console.WriteLine($"Здоровье: {character.Health}/{character.MaxHealth}");
        Console.WriteLine($"Золото: {character.Gold}");
        Console.WriteLine($"Сила: {character.Strength}");
        Console.WriteLine($"Защита: {character.Defense}");
    }
}
