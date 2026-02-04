using LibraryManagementExtended.Abstraction;

namespace LibraryManagementExtended.Model
{
    public class Magazine : LibraryItemBase
    {
        public int IssueNumber { get; set; }

        public override string GetItemType() => "Magazine";

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Magazine] {Title}, Issue {IssueNumber}, {Publisher}, {PublicationYear}");
        }

        public override string ToFileString()
        {
            return $"Magazine|{Title}|{Publisher}|{PublicationYear}|{IssueNumber}";
        }
    }
}
