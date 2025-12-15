using Microsoft.AspNetCore.Mvc;

namespace ModelBindingExample1.Models
{
    public class Book
    {
        //[FromQuery]
        public int? Bookid { get; set; }
        public string? author { get; set; }

        public override string? ToString()
        {
            return $"Book Project - Book id : {Bookid}, Is author is : {author}";
        }
        // Every class inherits a default ToString() from object.
        //The default returns something useless like:

        //    ModelBindingExample1.Models.Book
        //Not readable or helpful.

        //By overriding ToString(), you define how the object should be displayed as text.
    }
}
