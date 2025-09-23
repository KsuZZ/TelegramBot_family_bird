/**
*******************************************************************************

@file       Program.cs

@brief      Модуль старта работы с ботом.

@author     KsuZZ, 2025.

*******************************************************************************
*/
using family_bird;
using Telegram.Bot;
using Telegram.Bot.Types;
using static System.Net.Mime.MediaTypeNames;

internal class Program
{
    private static void Main()
    {
        botMenu birdhost = new botMenu("8242...lHc"); //добавить свой HTTP API
        birdhost.Start();
        Console.ReadLine();

    }
}
