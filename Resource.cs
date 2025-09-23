/**
*******************************************************************************

@file       Resource.cs

@brief      Модуль ресурсов.

@author     KsuZZ, 2025.

*******************************************************************************
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Telegram.Bot.TelegramBotClient;

namespace family_bird
{
    internal class Resource
    {
        public string firstMenu = "Меню\n\nНажмите интересующую кнопку меню";


        public string ListHolidays = "Праздники\n\n" +
            "Январь:\n" +
            "1-9 - Новый год\n" +
            "25 - Татьянин день\n" +
            "\nФевраль:\n" +
            "14 - день святого валентина\n" +
            "23 - мужской день\n" +
            "\nМарт:\n" +
            "8 - женский день\n" +
            "25 - международный день прокрастинации\n" +
            "\nАпрель:\n" +
            "1 - день дурака\n" +
            "12 - день космонавтики\n" +
            "17 - международный день кофе\n" +
            "\nМай:\n" +
            "1-3 - день весны и труда\n" +
            "9 - день победы\n" +
            "\nИюнь:\n" +
            "12 - день России\n" +
            "\nИюль:\n" +
            "7 - Иван Купала\n" +
            "26 - день военно морского флота\n" +
            "\nАвгуст:\n" +
            "8 - всемирный день кошек\n" +
            "14 - медовый спас\n" +
            "\nСентябрь:\n" +
            "1 - день знаний\n" +
            "30 - Вера, Надежда, Любовь\n" +
            "\nОктябрь:\n" +
            "5 - день учителя\n" +
            "\nНоябрь:\n" +
            "4 - день народного единства\n" +
            "\nДекабрь:\n" +
            "-\n";


        public string ListSpecialDates = "Знаменательные даты\n\n" +
            "Январь:\n" +
            "-\n" +
            "\nФевраль:\n" +
            "-\n" +
            "\nМарт:\n" +
            "-\n" +
            "\nАпрель:\n" +
            "-\n" +
            "\nМай:\n" +
            "-\n" +
            "\nИюнь:\n" +
            "-\n" +
            "\nИюль:\n" +
            "-\n" +
            "\nАвгуст:\n" +
            "-\n" +
            "\nСентябрь:\n" +
            "-\n" +
            "\nОктябрь:\n" +
            "-\n" +
            "\nНоябрь:\n" +
            "-\n" +
            "\nДекабрь:\n" +
            "-\n";

        /* Работа с файлом, где дни рождения представленны в виде:
                            01.01 Анна
                            17.05 Анна
           для каждой записи новая строка. формат ДД.ММ Имя */
        public string Start(string ListBirthday)
        {
            Console.WriteLine("Вызваны ресурсы!");

            StreamReader Birthday = new StreamReader("ListBirthday.txt");
            string nextLine = "Дни рождения\n";
            ListBirthday = nextLine;
            try
            {
                while (nextLine != null)
                {
                    nextLine = Birthday.ReadLine();
                    ListBirthday = ListBirthday + "\n" + nextLine;
                }
                Birthday.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Ошибка: " + e.Message);
                Birthday.Close();
            }
            return ListBirthday;
        }

    }
}
