using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using static WindowsFormsApp1.Program;

namespace WindowsFormsApp1
{
    public static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
        public class Book
        {
            public string Title { get; set; }
            public string Author { get; set; }
            public string Year { get; set; }
            public string Place { get; set; }
            public string Status { get; set; }

            public string[] Genre { get; set; } 

            public Book(string title, string author, string year, string place, string status, string[] genre)
            {
                Title = title;
                Author = author;
                Year = year;
                Place = place;
                Status = status;
                Genre = genre;
            }
            public Book(string[] arr)
            {
                Title = arr[0];
                Author = arr[1];
                Year = arr[2];
                Place = arr[3];
                Status = arr[4];
                Genre = arr[5].Split(';');
            }

            public static void ChangeOfBook(Book book, string arr, string arrOfstr)
            {
                arr = arr.Trim().ToLower();
                arrOfstr = arrOfstr.Trim();

                switch (arr)
                {
                    case "имя":
                        book.Title = arrOfstr;
                        break;

                    case "автор":
                        book.Author = arrOfstr;
                        break;

                    case "год":
                        book.Year = arrOfstr;
                        break;

                    case "место":
                        book.Place = arrOfstr;
                        break;

                    case "статус":
                        book.Status = arrOfstr;
                        break;

                    case "жанр":
                        book.Genre = arrOfstr.Split(';');
                        break;
                }
            }

            public static void Save(List<Book> books, string path)
            {
                using (StreamWriter a = File.CreateText(path))
                {
                    for (int i = 0; i < books.Count; i++)
                    {
                        a.WriteLine($"{books[i].Title}|{books[i].Author}|{books[i].Year}|{books[i].Place}|{books[i].Status}|{string.Join(";", books[i].Genre)}");
                    }
                }
            }
            public static List<Book> Load(string path)
            {
                List<Book> books = new List<Book>();
                try
                {
                    string[] aaaaa = File.ReadAllLines(path);
foreach(string bet in aaaaa)
                {
                    books.Add(new Book(bet.Split('|')));
                }
                }
                catch
                {
                    books.Clear();
                }
                
                
                return books;
            }
            public static void Remove(List<Book> book, string name)
            {
                foreach (var item in book)
                {
                    book.RemoveAll(b => b.Title == name);
                    break;
                }
            }
            public static void ShowAllCollectionBooks(List<Book> books)
            {
                foreach (var item in books)
                {
                    Console.WriteLine($"{item.Title}|{item.Author}|{item.Year}|{item.Place}|{item.Status}|{String.Join(";", item.Genre)}");

                }
            }

            public static void ShowCollectionsByParams(List<Book> books, string param, int paramId, ListBox listBox)
            {
                foreach (var item in books)
                {
                    switch(paramId)
                    {
                        case 0:
                            if(param == item.Title)
                                listBox.Items.Add($"{item.Title}|{item.Author}|{item.Year}|{item.Place}|{item.Status}|{String.Join(";", item.Genre)}");
                            break;

                        case 1:
                            if (param == item.Author)
                                listBox.Items.Add($"{item.Title}|{item.Author}|{item.Year}|{item.Place}|{item.Status}|{String.Join(";", item.Genre)}");

                            break;

                        case 2:
                            if (param == item.Year)
                                listBox.Items.Add($"{item.Title}|{item.Author}|{item.Year}|{item.Place}|{item.Status}|{String.Join(";", item.Genre)}");

                            break;
                        case 3:
                            if (param == item.Place)
                                listBox.Items.Add($"{item.Title}|{item.Author}|{item.Year}|{item.Place}|{item.Status}|{String.Join(";", item.Genre)}");

                            break;
                        case 4:
                            if (param == item.Status)
                                listBox.Items.Add($"{item.Title}|{item.Author}|{item.Year}|{item.Place}|{item.Status}|{String.Join(";", item.Genre)}");

                            break;
                        case 5:
                            foreach (var item1 in item.Genre)
                            {
                                if(item1 == param)
                                    listBox.Items.Add($"{item.Title}|{item.Author}|{item.Year}|{item.Place}|{item.Status}|{String.Join(";", item.Genre)}");
                                break ;
                            }
                            break;
                    }
                        
                }
            }
                
                }
    }
}
