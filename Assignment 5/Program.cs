namespace Assignment_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
          Book book = new Book();
            //Console.WriteLine($"password is :{bookClass.password}");
            // password is inaccessabile due to protection level , it private not accessible in any way but internal class or by using constructor or method

            Console.WriteLine($"copiesInStock:{book.copiesInStock}");
            //yes ,becase copiesInStock is internal can access it from any way in project
            book.Title = "Data Structure";
            Console.WriteLine($"book title:{book.Title}");
            book.Genre = Genre.Science;
            Console.WriteLine($"Genre is :{book.Genre}");
            Console.WriteLine($"Genre.Fiction:{(int)Genre.Fiction}");
            Console.WriteLine($"Genre.NonFiction:{(int)Genre.NonFiction}");
            Console.WriteLine($"Genre.Science:{(int)Genre.Science}");
            int genreNumber = 1;
            Genre genre = (Genre)genreNumber;
            Console.WriteLine(genre);
             genre = Genre.Fiction;
            string result = genre.ToString();
            Console.WriteLine(result);
            string genreText = "Science";
            genreText = "Mystery";
            Enum.TryParse<Genre>(genreText, true, out genre);
            Console.WriteLine(genre);
            if (Enum.IsDefined(typeof(Genre), genreText))
            {
                Console.WriteLine(genreText);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }



        }
    }
}
