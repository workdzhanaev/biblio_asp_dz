namespace biblio_asp_dz.ViewModels
{
    public class BookListViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public DateTime LastIssueDate { get; set; }
        public string ReaderName { get; set; } = string.Empty;
        public bool IsTaken { get; set; }
    }
}
