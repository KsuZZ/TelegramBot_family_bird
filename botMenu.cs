/**
*******************************************************************************

@file       botMenu.cs

@brief      Модуль меню бота.

@author     KsuZZ, 2025.

*******************************************************************************
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using Telegram.Bot.Types;
using Telegram.Bot;
using Telegram.Bot.Polling;

namespace family_bird
{
    internal class botMenu
    {
        public Action<ITelegramBotClient, Update> OnMessege;

        InlineKeyboardMarkup firstMenuMarkup = new(InlineKeyboardButton.WithCallbackData("Start"));

        static string firstMenu = "";
        static string List_Birthday = "";
        static string List_Holidays = "";
        static string List_SpecialDates = "";

        TelegramBotClient bot;
        public botMenu(string token)
        {
            bot = new TelegramBotClient(token);
        }


        public void Start()
        {
            bot.StartReceiving(UpdateHandler, ErrorHandler);
            Console.WriteLine("Бот запущен!");
        }


        //Каждый раз, когда пользователь взаимодействует с ботом, вызывается этот метод
        async Task UpdateHandler(ITelegramBotClient _, Update update, CancellationToken cancellationToken)
        {

            Console.WriteLine("Сообщение: " + update.Message?.Text);
            switch (update.Type)
            {
                //Сообщение было получено
                case UpdateType.Message:
                    await HandleMessage(update.Message!);
                    break;

                //Была нажата кнопка
                case UpdateType.CallbackQuery:
                    await HandleButton(update.CallbackQuery!);
                    break;
            }
        }

        //Вышла ошибка
        async Task ErrorHandler(ITelegramBotClient _, Exception exception, CancellationToken cancellationToken)
        {
            Console.WriteLine("Ошибка: " + exception.Message);
            await Console.Error.WriteLineAsync(exception.Message);
        }

        async Task HandleMessage(Message msg)
        {
            var user = msg.From;
            var text = msg.Text ?? string.Empty;

            if (user is null)
                return;

            //Вывод сообщения в консоль
            Console.WriteLine($"{user.FirstName} wrote {text}");



            Resource ResourceList = new Resource();
            firstMenu = ResourceList.firstMenu;
            List_Holidays = ResourceList.ListHolidays;
            List_SpecialDates = ResourceList.ListSpecialDates;

            string List_Birthday = "";

            //Обработка полученной команды
            if (text == "/start")
            {   //Начало работы
                await bot.SendMessage(user.Id, ("Добро пожаловать! \n \nЗдесь можно проверить даты праздников,\nдней рождений и знаменательных дат!\n" +
                "\n\nВведите /menu"));
            }
            else if (text.StartsWith("Дни рождения"))
            {   /* Вывод сообщения из файла о датах рождения.
                   Данный вариант представлен как возможность работать с файлами, а не с ресурсами в коде */
                List_Birthday = ResourceList.Start(List_Birthday);
                await bot.SendMessage(user.Id, List_Birthday);
            }
            else if (text.StartsWith("Праздники"))
            {   //Вывод сообщения из ресурсов о праздниках
                await bot.SendMessage(user.Id, List_Holidays);
            }
            else if (text.StartsWith("Знаменательные даты"))
            {   //Вывод сообщения из ресурсов о знаменательных датах
                await bot.SendMessage(user.Id, List_SpecialDates);
            }
            else if (text == "/menu")
            {   //Вывод меню/кнопок
                await SendMenu(user.Id);
            }
            else
            {   //Пересылка сообщения отправителю
                await bot.CopyMessage(user.Id, user.Id, msg.MessageId);
            }
        }

        //Создание кнопок
        async Task SendMenu(long userId)
        {
            await bot.SendMessage(
                userId,
                "<b>Меню:</b>\nДни рождения\nПраздники\nЗнаменательные даты\n\nНажмите интересующую вас кнопку",
                ParseMode.Html,
                replyMarkup: new string[][]
                {
                    ["Дни рождения", "Праздники"],
                    ["Знаменательные даты"]
                }
                );
        }

        async Task HandleButton(CallbackQuery query)
        {

            string text = string.Empty;
            InlineKeyboardMarkup markup = new(Array.Empty<InlineKeyboardButton>());

            if (query.Data == "Назад")
            {
                text = "<b>Меню</b>";
                markup = firstMenuMarkup;
            }
            else if (query.Data == "Дни рождения")
            {
                text = "<b>Меню</b>";
                markup = firstMenuMarkup;
            }
            else if (query.Data == "Праздники")
            {
                text = "<b>Меню</b>";
                markup = firstMenuMarkup;
            }
            else if (query.Data == "Знаменательные даты")
            {
                text = "<b>Меню</b>";
                markup = firstMenuMarkup;
            }

            // Запрос закрыт
            await bot.AnswerCallbackQuery(query.Id);

            // Замена текста меню и клавиатуры
            await bot.EditMessageText(
                    query.Message!.Chat.Id,
                    query.Message.MessageId,
                    text,
                    ParseMode.Html,
                    replyMarkup: markup
                   );
        }

    }
}
