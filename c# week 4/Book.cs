using LibraryManagementExtended.Abstraction;

namespace LibraryManagementExtended.Model
{
    public class Book : LibraryItemBase
    {
        public string Author { get; set; }

        public override string GetItemType() => "Book";

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Book] {Title} by {Author}, {Publisher}, {PublicationYear}");
        }

        public override string ToFileString()
        {
            return $"Book|{Title}|{Publisher}|{PublicationYear}|{Author}";
        }
    }
}
