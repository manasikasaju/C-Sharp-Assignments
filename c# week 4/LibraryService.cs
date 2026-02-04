using LibraryManagementExtended.Interface;
using LibraryManagementExtended.Model;
using LibraryManagementExtended.CustomException;

namespace LibraryManagementExtended.Services
{
    public class LibraryService
    {
        private readonly string filePath = "libraryData.txt";

        public LibraryService()
        {
            if (!File.Exists(filePath))
                File.Create(filePath).Close();
        }

        private List<ILibraryItem> LoadItems()
        {
            var items = new List<ILibraryItem>();
            foreach (var line in File.ReadAllLines(filePath))
            {
                var p = line.Split('|');
                ILibraryItem item = p[0] switch
                {
                    "Book" => new Book { Title = p[1], Publisher = p[2], PublicationYear = int.Parse(p[3]), Author = p[4] },
                    "Magazine" => new Magazine { Title = p[1], Publisher = p[2], PublicationYear = int.Parse(p[3]), IssueNumber = int.Parse(p[4]) },
                    "Newspaper" => new Newspaper { Title = p[1], Publisher = p[2], PublicationYear = int.Parse(p[3]), Editor = p[4] },
                    _ => null
                };
                if (item != null) items.Add(item);
            }
            return items;
        }

        private void SaveAll(List<ILibraryItem> items)
        {
            File.WriteAllLines(filePath, items.Select(i => i.ToFileString()));
        }

        private bool IsDuplicate(ILibraryItem existing, ILibraryItem newItem)
        {
            if (existing.GetType() != newItem.GetType()) return false;

            bool sameBase =
                existing.Title.Equals(newItem.Title, StringComparison.OrdinalIgnoreCase) &&
                existing.Publisher.Equals(newItem.Publisher, StringComparison.OrdinalIgnoreCase) &&
                existing.PublicationYear == newItem.PublicationYear;

            if (!sameBase) return false;

            if (existing is Book b1 && newItem is Book b2)
                return b1.Author.Equals(b2.Author, StringComparison.OrdinalIgnoreCase);

            if (existing is Magazine m1 && newItem is Magazine m2)
                return m1.IssueNumber == m2.IssueNumber;

            if (existing is Newspaper n1 && newItem is Newspaper n2)
                return n1.Editor.Equals(n2.Editor, StringComparison.OrdinalIgnoreCase);

            return false;
        }

        public void AddItem(ILibraryItem newItem)
        {
            var items = LoadItems();
            if (items.Any(i => IsDuplicate(i, newItem)))
                throw new DuplicateItemException("Item already exists.");
            items.Add(newItem);
            SaveAll(items);
            Console.WriteLine("Item added successfully.");
        }

        public void DisplayAllItems()
        {
            foreach (var item in LoadItems()) item.DisplayInfo();
        }

        public void RemoveItem(string title)
        {
            var items = LoadItems();
            items.RemoveAll(i => i.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
            SaveAll(items);
            Console.WriteLine("Item removed if it existed.");
        }

        public void SearchByTitle(string title)
        {
            var results = LoadItems().Where(i => i.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
            foreach (var item in results) item.DisplayInfo();
        }

        public void SearchByAuthor(string author)
        {
            var results = LoadItems().OfType<Book>()
                .Where(b => b.Author.Contains(author, StringComparison.OrdinalIgnoreCase));
            foreach (var b in results) b.DisplayInfo();
        }

        public void SortByTitle() => LoadItems().OrderBy(i => i.Title).ToList().ForEach(i => i.DisplayInfo());
        public void SortByAuthor() => LoadItems().OfType<Book>().OrderBy(b => b.Author).ToList().ForEach(b => b.DisplayInfo());
        public void SortByYear() => LoadItems().OrderBy(i => i.PublicationYear).ToList().ForEach(i => i.DisplayInfo());
    }
}
