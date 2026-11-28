namespace Asignment4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region

            /*Q1.Add a private string password = "secret"; field to a Book class. 
             * Try to print it from Main (outside the class). What happens, and why?*/

            //Book b1 = new Book();
            //Console.WriteLine(b1.password); //Compilation Error because password is private and it is access only in its class

            #endregion

            #region

            /*Q2.Add an internal int copiesInStock = 5; field to Book. 
             * Print it from Main. Does it compile? Why?*/

            //Book b1 = new Book();
            //Console.WriteLine(b1.copiesInStock); // 5, can be accessed as internal scope is the same project

            #endregion

            #region

            /*Q3.Add a public string Title; field to Book. Set it and print it from Main.*/

            //Book b1 = new Book();
            //b1.Title = "The Last Letter";
            //Console.WriteLine(b1.Title); //printed the title $& accessed because of the public field

            #endregion

            #region

            /*Q4.Declare an enum Genre { Fiction, NonFiction, Science }. 
             * Add a Genre property to Book, assign it Genre.Science, and print it.*/

            //Book b1 = new Book();
            //b1.genre = Genre.Science;
            //Console.WriteLine(b1.genre);    

            #endregion

            #region

            /*Q5.Using the Genre enum above, print the underlying int value of 
             * Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.*/

            //Explicit Casting
            //Console.WriteLine((int)Genre.Fiction); //0
            //Console.WriteLine((int)Genre.NonFiction); //1
            //Console.WriteLine((int)Genre.Science); //2

            #endregion

            #region

            //Q6.Given int genreNumber = 1;, cast it into a Genre value and print the result.

            //int genreNumber = 1;
            //Console.WriteLine((Genre)genreNumber);

            //or

            //int genreNumber = 1;
            //Genre g = (Genre)genreNumber;
            //Console.WriteLine((Genre)genreNumber);

            #endregion

            #region

            //Q7.Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.

            //Genre genre = Genre.Fiction;
            //Console.WriteLine(genre.ToString());

            //or 

            //Genre genre = Genre.Fiction;
            //string gTxt = genre.ToString();
            //Console.WriteLine(gTxt);


            #endregion

            #region

            /*Q8.Given string genreText = "Science";, convert it into 
             * a Genre value using Enum.Parse() and print the result.*/

            //string genreText = "Science";
            //Genre genre = (Genre)Enum.Parse(typeof(Genre), genreText); //takes : tyoe of enum & the str we want to convert
            //Console.WriteLine(genre);

            #endregion

            #region

            /*Q9.Given string genreText = "Mystery"; (not a valid Genre value), 
             * use Enum.TryParse() to attempt the conversion. 
             * Print "Unknown genre" if it fails.*/

            //string genreText = "Mystery";
            //bool isValid = Enum.TryParse(genreText, out Genre genre);
            //Console.WriteLine(isValid ? genre : "Unknown genre");
            

            #endregion
        }
    }
}
