using System;
using System.Net;
using System.Threading.Tasks;
using FluentFTP;
using System.IO;

namespace FTP_Client;
class Program
{
    static async Task Main()
    {
        Console.WriteLine(" Подключаемся к FTP-серверу...");

        // Создаём клиент
        var client = new FtpClient("127.0.0.1", new NetworkCredential("Student", "123"));
        client?.Connect();

        Console.WriteLine(" Подключение успешно!");

        // Покажем список файлов
        Console.WriteLine("\n Список файлов на сервере:");
        foreach (var item in client.GetListing())
        {
            Console.WriteLine($" - {item.FullName}");
        }

        // Запрос текста у пользователя
        Console.Write("\n Введите текст, который хотите сохранить на сервере: ");
        string userText = Console.ReadLine();

        // Создание и загрузка файла
        string localFile = "example.txt";
        await File.WriteAllTextAsync(localFile, userText);
        client.UploadFile(localFile, "/example.txt");

        Console.WriteLine("\n Файл example.txt загружен на сервер.");

        // Скачиваем обратно
        client.DownloadFile("downloaded.txt", "/example.txt");
        Console.WriteLine(" Файл скачан обратно как downloaded.txt");

        // Закрываем соединение
        client.Disconnect();
        Console.WriteLine("\n Соединение закрыто.");
    }
}

