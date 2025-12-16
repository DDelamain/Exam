class Program
{
    static List<string> languages = new List<string>();
    static List<Dictionary<string, List<string>>> dictionaries = new List<Dictionary<string, List<string>>>();

    static string fileName = "my_dictionary.txt";

    static void Main(string[] args)
    {
        LoadFromFile(); 

        while (true)
        {
            ShowMenu();
            string choice = Console.ReadLine();

            if (choice == "1") CreateDictionary();
            else if (choice == "2") AddWord();
            else if (choice == "3") ReplaceWord();
            else if (choice == "4") ReplaceTranslation();
            else if (choice == "5") DeleteWord();
            else if (choice == "6") DeleteTranslation();
            else if (choice == "7") FindTranslation();
            else if (choice == "8") ExportDictionary();
            else if (choice == "0")
            {
                SaveToFile();
                Console.WriteLine("До свидания!");
                break;
            }
            else
            {
                Console.WriteLine("Неверный пункт меню. Попробуйте ещё раз.");
            }
        }
    }

    static void ShowMenu()
    {
        Console.WriteLine("\n=== МЕНЮ СЛОВАРЯ ===");
        Console.WriteLine("1. Создать словарь");
        Console.WriteLine("2. Добавить слово и перевод");
        Console.WriteLine("3. Заменить слово");
        Console.WriteLine("4. Заменить перевод");
        Console.WriteLine("5. Удалить слово");
        Console.WriteLine("6. Удалить перевод");
        Console.WriteLine("7. Искать перевод слова");
        Console.WriteLine("8. Экспортировать словарь в файл");
        Console.WriteLine("0. Выход");
        Console.Write("Выберите пункт: ");
    }

    static int ChooseDictionary()
    {
        if (languages.Count == 0)
        {
            Console.WriteLine("Нет ни одного словаря.");
            return -1;
        }

        Console.WriteLine("\nДоступные словари:");
        for (int i = 0; i < languages.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {languages[i]}");
        }

        Console.Write("Выберите номер словаря: ");
        if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= languages.Count)
        {
            return num - 1; 
        }

        Console.WriteLine("Неверный номер.");
        return -1;
    }

    static void CreateDictionary()
    {
        Console.Write("Введите название языка (например, английский): ");
        string lang = Console.ReadLine().Trim();

        if (languages.Contains(lang))
        {
            Console.WriteLine("Словарь с таким названием уже существует.");
            return;
        }

        languages.Add(lang);
        dictionaries.Add(new Dictionary<string, List<string>>());
        Console.WriteLine($"Словарь '{lang}' успешно создан!");
    }

    static void AddWord()
    {
        int index = ChooseDictionary();
        if (index == -1) return;

        Console.Write("Введите слово: ");
        string word = Console.ReadLine().Trim();

        if (dictionaries[index].ContainsKey(word))
        {
            Console.WriteLine("Такое слово уже есть. Добавляем ещё один перевод.");
        }

        Console.Write("Введите перевод: ");
        string trans = Console.ReadLine().Trim();

        if (!dictionaries[index].ContainsKey(word))
        {
            dictionaries[index][word] = new List<string>();
        }

        dictionaries[index][word].Add(trans);
        Console.WriteLine("Перевод добавлен!");
    }

    static void ReplaceWord()
    {
        int index = ChooseDictionary();
        if (index == -1) return;

        Console.Write("Введите старое слово: ");
        string oldWord = Console.ReadLine().Trim();

        if (!dictionaries[index].ContainsKey(oldWord))
        {
            Console.WriteLine("Такого слова нет.");
            return;
        }

        Console.Write("Введите новое слово: ");
        string newWord = Console.ReadLine().Trim();

        if (dictionaries[index].ContainsKey(newWord))
        {
            Console.WriteLine("Слово с таким названием уже существует.");
            return;
        }

        dictionaries[index][newWord] = dictionaries[index][oldWord];
        dictionaries[index].Remove(oldWord);

        Console.WriteLine("Слово успешно заменено!");
    }

    static void ReplaceTranslation()
    {
        int index = ChooseDictionary();
        if (index == -1) return;

        Console.Write("Введите слово: ");
        string word = Console.ReadLine().Trim();

        if (!dictionaries[index].ContainsKey(word))
        {
            Console.WriteLine("Слово не найдено.");
            return;
        }

        var translations = dictionaries[index][word];
        if (translations.Count == 0)
        {
            Console.WriteLine("У слова нет переводов.");
            return;
        }

        Console.WriteLine("Текущие переводы:");
        for (int i = 0; i < translations.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {translations[i]}");
        }

        Console.Write("Какой перевод заменить (номер): ");
        if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= translations.Count)
        {
            Console.Write("Введите новый перевод: ");
            string newTrans = Console.ReadLine().Trim();
            translations[num - 1] = newTrans;
            Console.WriteLine("Перевод заменён!");
        }
        else
        {
            Console.WriteLine("Неверный номер.");
        }
    }

    static void DeleteWord()
    {
        int index = ChooseDictionary();
        if (index == -1) return;

        Console.Write("Введите слово для удаления: ");
        string word = Console.ReadLine().Trim();

        if (dictionaries[index].Remove(word))
        {
            Console.WriteLine("Слово и все его переводы удалены.");
        }
        else
        {
            Console.WriteLine("Слово не найдено.");
        }
    }

    static void DeleteTranslation()
    {
        int index = ChooseDictionary();
        if (index == -1) return;

        Console.Write("Введите слово: ");
        string word = Console.ReadLine().Trim();

        if (!dictionaries[index].ContainsKey(word))
        {
            Console.WriteLine("Слово не найдено.");
            return;
        }

        var translations = dictionaries[index][word];
        if (translations.Count == 0)
        {
            Console.WriteLine("Нет переводов.");
            return;
        }

        Console.WriteLine("Текущие переводы:");
        for (int i = 0; i < translations.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {translations[i]}");
        }

        Console.Write("Какой перевод удалить (номер): ");
        if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= translations.Count)
        {
            translations.RemoveAt(num - 1);
            Console.WriteLine("Перевод удалён.");
            if (translations.Count == 0)
            {
                dictionaries[index].Remove(word);
                Console.WriteLine("Слово тоже удалено, так как у него больше нет переводов.");
            }
        }
        else
        {
            Console.WriteLine("Неверный номер.");
        }
    }

    static void FindTranslation()
    {
        int index = ChooseDictionary();
        if (index == -1) return;

        Console.Write("Введите слово для поиска: ");
        string word = Console.ReadLine().Trim();

        if (dictionaries[index].ContainsKey(word))
        {
            Console.WriteLine("Переводы:");
            foreach (string t in dictionaries[index][word])
            {
                Console.WriteLine("- " + t);
            }
        }
        else
        {
            Console.WriteLine("Слово не найдено.");
        }
    }

    static void ExportDictionary()
    {
        int index = ChooseDictionary();
        if (index == -1) return;

        Console.Write("Введите имя файла для экспорта (например, english.txt): ");
        string exportFile = Console.ReadLine().Trim();

        using (StreamWriter writer = new StreamWriter(exportFile))
        {
            writer.WriteLine($"Словарь: {languages[index]}");
            writer.WriteLine("==============================");

            foreach (var pair in dictionaries[index])
            {
                writer.Write(pair.Key + " : ");
                for (int i = 0; i < pair.Value.Count; i++)
                {
                    writer.Write(pair.Value[i]);
                    if (i < pair.Value.Count - 1) writer.Write(", ");
                }
                writer.WriteLine();
            }
        }

        Console.WriteLine($"Словарь экспортирован в файл {exportFile}");
    }

    static void SaveToFile()
    {
        using (StreamWriter writer = new StreamWriter(fileName))
        {
            for (int i = 0; i < languages.Count; i++)
            {
                writer.WriteLine($"[DICT]{languages[i]}");
                foreach (var pair in dictionaries[i])
                {
                    writer.Write(pair.Key + "|");
                    for (int j = 0; j < pair.Value.Count; j++)
                    {
                        writer.Write(pair.Value[j]);
                        if (j < pair.Value.Count - 1) writer.Write(";");
                    }
                    writer.WriteLine();
                }
                writer.WriteLine("[END]");
            }
        }
    }

    static void LoadFromFile()
    {
        if (!File.Exists(fileName)) return;

        using (StreamReader reader = new StreamReader(fileName))
        {
            string line;
            Dictionary<string, List<string>> currentDict = null;

            while ((line = reader.ReadLine()) != null)
            {
                if (line.StartsWith("[DICT]"))
                {
                    string lang = line.Substring(6);
                    languages.Add(lang);
                    currentDict = new Dictionary<string, List<string>>();
                    dictionaries.Add(currentDict);
                }
                else if (line == "[END]")
                {
                    currentDict = null;
                }
                else if (currentDict != null)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 2)
                    {
                        string word = parts[0];
                        string[] trans = parts[1].Split(';');
                        currentDict[word] = new List<string>(trans);
                    }
                }
            }
        }
    }
}
