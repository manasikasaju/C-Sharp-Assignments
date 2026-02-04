using LibraryManagementExtended.Abstraction;

namespace LibraryManagementExtended.Model
{
    public class Newspaper : LibraryItemBase
    {
        public string Editor { get; set; }

        public override string GetItemType() => "Newspaper";

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Newspaper] {Title}, Editor: {Editor}, {Publisher}, {PublicationYear}");
        }

        public override string ToFileString()
        {
            return $"Newspaper|{Title}|{Publisher}|{PublicationYear}|{Editor}";
        }
    }
}
