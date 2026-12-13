using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("<<<<< МИНИ ИГРЫ >>>>>");
        Console.WriteLine("1) Викторина");
        Console.WriteLine("2) Виселица");
        Console.WriteLine("Выберите игру:");

        string choice = Console.ReadLine();

        if (choice == "1")
        {
            Quiz();
        }

        else if (choice == "2")
        {
            Gallow();
        }

        else
        {
            Console.WriteLine("Такой игры нету");
        }
    }

    static void Quiz()
    {
        string[] question =
        {
            "Столица Франции?",
            "Столица Германии?",
            "Столица Италии?",
            "Столица Испании?",
            "Столица Японии?",
            "Столица Великобритании?",
            "Столица Польши?",
            "Столица России?"
        };

        string[,] variant =
        {
            { "1) Берлин", "2) Париж", "3) Рим", "4) Мадрид" },
            { "1) Варшава", "2) Лондон", "3) Берлин", "4) Прага" },
            { "1) Рим", "2) Париж", "3) Афины", "4) Вена" },
            { "1) Лиссабон", "2) Рим", "3) Мадрид", "4) Берлин" },
            { "1) Пекин", "2) Сеул", "3) Токио", "4) Бангкок" },
            { "1) Дублин", "2) Лондон", "3) Париж", "4) Осло" },
            { "1) Прага", "2) Берлин", "3) Варшава", "4) Вена" },
            { "1) Москва", "2) Минск", "3) Киев", "4) Астана" }
        };

        int[] correct = { 2, 3, 1, 3, 3, 2, 3, 1 };

        int score = 0;

        Console.Clear();

        Console.WriteLine("<<<<< ВИКТОРИНА >>>>>");
        Console.WriteLine("Ответьте на 8 вопросов");
        Console.WriteLine("Когда появиться вопрос");
        Console.WriteLine("Введите номер правильного ответа от 1 до 4");
        Console.WriteLine("Нажмите ENTER чтобы начать игру");

        Console.ReadLine();

        for (int i = 0; i < question.Length; i++)
        {
            Console.Clear();

            Console.WriteLine("Вопрос " + (i + 1));
            Console.WriteLine(question[i]);

            for (int j = 0; j < 4; j++)
            {
                Console.WriteLine(variant[i, j]);
            }

            string answer;

            while (true)
            {
                Console.Write("Ваш ответ: ");
                answer = Console.ReadLine();

                if (answer == "1" || answer == "2" ||
                    answer == "3" || answer == "4")
                {
                    break;
                }

                Console.WriteLine("Введите число от 1 до 4");
            }

            if (answer == correct[i].ToString())
            {
                Console.WriteLine("Верно!");
                score++;
            }

            else
            {
                Console.WriteLine("Неверно!");
                Console.WriteLine("Правильный ответ: " + variant[i, correct[i] - 1]);
            }

            Console.WriteLine("Нажмите ENTER для продолжения");
            Console.ReadLine();
        }

        Console.Clear();

        int percent = score * 100 / question.Length;

        Console.WriteLine("<<<<< РЕЗУЛЬТАТ >>>>>");
        Console.WriteLine("Правильных ответов: " + score + " из " + question.Length);
        Console.WriteLine("Процент правильных ответов: " + percent + "%");

        if (percent < 40)
        {
            Console.WriteLine("Ваш титул: Новичок");
        }

        else if (percent < 70)
        {
            Console.WriteLine("Ваш титул: Знаток");
        }

        else if (percent < 90)
        {
            Console.WriteLine("Ваш титул: Мастер");
        }

        else
        {
            Console.WriteLine("Ваш титул: Гений");
        }
    }

    static void Gallow()
    {
        string[] words =
        {
            "море",
            "песок",
            "птица",
            "программирование",
            "дерево",
            "солнце",
            "команда",
            "фальшивомонетчик"
        };

        string[] gallow =
        {
            "  ______\n  |    |\n  |\n  |\n__|__",
            "  ______\n  |    |\n  |    O\n  |\n__|__",
            "  ______\n  |    |\n  |    O\n  |    |\n__|__",
            "  ______\n  |    |\n  |    O\n  |   /|\n__|__",
            "  ______\n  |    |\n  |    O\n  |   /|\\\n__|__",
            "  ______\n  |    |\n  |    O\n  |   /|\\\n  |   /\n__|__",
            "  ______\n  |    |\n  |    O\n  |   /|\\\n  |   / \\\n__|__"
        };

        Random random = new Random();

        string word = words[random.Next(words.Length)].ToUpper();

        bool[] gues = new bool[word.Length];
        string useLet = " ";

        int error = 0;
        bool win = false;

        Console.Clear();

        Console.WriteLine("<<<<< ВИСЕЛИЦА >>>>>");
        Console.WriteLine("Угадайте загаданное слово по буквам");
        Console.WriteLine("За каждую ошибку будет появляться часть тела");
        Console.WriteLine("Когда человек будет собран до конца, ты проиграешь");
        Console.WriteLine("Нажмите ENTER, чтобы начать");
        Console.ReadLine();

        while (error < 6 && win == false)
        {
            Console.Clear();

            Console.WriteLine(gallow[error]);

            for (int i = 0; i < word.Length; i++)
            {
                if (gues[i] == true)
                {
                    Console.Write(word[i] + " ");
                }

                else
                {
                    Console.Write("_ ");
                }
            }

            Console.WriteLine();
            Console.WriteLine("Использованные буквы: " + useLet);

            string input;
            char let;

            while (true)
            {
                Console.Write("Введите одну русскую букву: ");
                input = Console.ReadLine();

                if (input.Length == 1)
                {
                    let = char.ToUpper(input[0]);

                    if ((let >= 'А' && let <= 'Я') || let == 'Ё')
                    {
                        if (useLet.Contains(let) == false)
                        {
                            break;
                        }

                        else
                        {
                            Console.WriteLine("Эта буква уже была!");
                        }
                    }

                    else
                    {
                        Console.WriteLine("Нужно ввести русскую букву!");
                    }
                }

                else
                {
                    Console.WriteLine("Введите только одну букву!");
                }
            }

            useLet += let + " ";

            bool found = false;

            for (int i = 0; i < word.Length; i++)
            {
                if (word[i] == let)
                {
                    gues[i] = true;
                    found = true;
                }
            }

            if (found == true)
            {
                Console.WriteLine("Такая буква есть!");
            }

            else
            {
                Console.WriteLine("Такой буквы нет!");
                error++;
            }

            win = true;

            for (int i = 0; i < word.Length; i++)
            {
                if (gues[i] == false)
                {
                    win = false;
                }
            }

            Console.WriteLine("Нажмите ENTER для продолжения");
            Console.ReadLine();
        }

        Console.Clear();

        Console.WriteLine(gallow[error]);

        if (win == true)
        {
            Console.WriteLine("Победа!");
        }

        else
        {
            Console.WriteLine("Поражение!");
        }

        Console.WriteLine("Загаданное слово: " + word);
    }
}