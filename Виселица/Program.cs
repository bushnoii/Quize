using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Виселица
{
    internal class Program
    {
        static void PrintTitle(char border, string title = "викторина!")
        {
            title = title.ToUpper();
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < title.Length + 2; j++)
                {
                    if (i != 1)
                    {
                        Console.Write(border);
                    }
                    else
                    {
                        Console.Write($"{border}{title}{border}");
                        break;
                    }
                }
                Console.WriteLine();
            }
        }
        static void Main(string[] args)
        {
            string[] questions = { "В какой галерее находится «Мона Лиза»?", "В какой стране находится Сиднейский оперный театр?",
            "Сколько сердец у осьминога?", "Столица России?", "Кто написал картинку Звёздная ночь?"};
            string[,] answers = {
                {"1) Эрмитаж", "2) Лувр", "3) Британский музей", "4) Музей Орсе" },
                {"1) Австралия", "2) Америка", "3) Франция", "4) Польша" },
                {"1) 1", "2) 8", "3) 3", "4) 2" },
                {"1) Санкт-Петербург", "2) Казань", "3) Калининград", "4) Москва" },
                {"1) Айвазовский", "2) Ван Гог", "3) Микеланджело", "4) Леонардо Да Винчи" }
            };
            int[] correct = { 2, 1, 3, 4, 2 };
            int count = 0;
            string answeruser = "";
            string[] titule = { "Новичок", "Знаток", "Мастер", "Гений" };
            int[] tituleprocent = { 0, 40, 70, 90 };
            bool answertrue;

           PrintTitle('-');
            Console.WriteLine();
            string hello = "Добро пожаловать в Викторину!\nПора ответить на несколько вопросов";
            Console.WriteLine(hello);
            Thread.Sleep(1000);
            int clear = hello.Split('\n').Length;
            for (int i = 0; i < clear; i++)
            {
                Console.SetCursorPosition(0, Console.CursorTop - 1);
                Console.Write(new string(' ', Console.WindowWidth));
                Console.SetCursorPosition(0, Console.CursorTop);
            }
            ;
            string rules = "Правила просты: выводится вопрос, вы выбираете правильный ответ (цифрой)";
            Console.WriteLine(rules);
            Thread.Sleep(1000);
            int clear2 = rules.Split('\n').Length;
            for (int i = 0; i < clear2; i++)
            {
                Console.SetCursorPosition(0, Console.CursorTop - 1);
                Console.Write(new string(' ', Console.WindowWidth));
                Console.SetCursorPosition(0, Console.CursorTop);
            }
            ;

            for (int i = 0; i < questions.Length; i++)
            {
                    Console.WriteLine(questions[i]);
                    Console.WriteLine();
                for (int j = 0; j < 4; j++)
                {
                    Console.Write(answers[i, j] + "   ");
                }
                Console.WriteLine();
                do
                {
                    Console.WriteLine("Ваш ответ?");
                    answeruser = Console.ReadLine();
                    answertrue = !(answeruser == "1" || answeruser == "2" || answeruser == "3" || answeruser == "4");
                    if (answertrue)
                    {
                        Console.WriteLine("Ошибка! Введите цифру от 1 до 4");
                    }
                }
                while (answertrue);
                int numberuser = int.Parse(answeruser);
                if (numberuser == correct[i])
                {
                    Console.WriteLine("Верно!");
                    count++;
                }
                else
                {
                    Console.WriteLine($"Неверно! Правильный ответ: {correct[i]}");
                }
            }
            Console.WriteLine($"Поздравляем! Вы прошли викторину! Ваш счёт: {count}");
            count = (count * 100) / questions.Length;
            int w = 0;
            while (w < tituleprocent.Length)
            {
                if (tituleprocent[w] > count)
                    break;
                else
                {
                    w++;
                }
            }
            Console.WriteLine($"Ваш ранг: {titule[w-1]}");
            Console.WriteLine("Спасибо за участие!");
            
        }
    }
}
