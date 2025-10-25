using System;
using System.Xml;
using System.Xml.Linq;

namespace Serialization
{
    class Book
    {
        public string Title { get; set; } = string.Empty;
        public float Price { get; set; }
    }

    internal class FileXML
    {
        static void WriteToFile()
        {
            Book book = new Book { Title = "Dac Nhan Tam", Price = 123.5f };

            XDocument xDoc = XDocument.Load("books.xml");
            XElement newBook = new XElement("book",
                new XElement("title", book.Title),
                new XElement("price", book.Price.ToString()));
            xDoc.Element("bookstore")!.Add(newBook);
            xDoc.Save("books.xml");

            Console.WriteLine("Da ghi them sach vao file XML!");
        }

        static void ReadFromFile()
        {
            XmlTextReader reader = new XmlTextReader("books.xml");
            while (reader.Read())
            {
                switch (reader.NodeType)
                {
                    case XmlNodeType.Element:
                        Console.Write("<" + reader.Name + ">");
                        break;
                    case XmlNodeType.Text:
                        Console.WriteLine(reader.Value);
                        break;
                    case XmlNodeType.EndElement:
                        Console.WriteLine("</" + reader.Name + ">");
                        break;
                }
            }
            reader.Close();
        }

        public static void Test()
        {
            WriteToFile();
            Console.WriteLine("\nNoi dung file sau khi ghi:");
            ReadFromFile();
        }
    }
}
