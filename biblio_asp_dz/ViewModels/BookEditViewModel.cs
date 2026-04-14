using System.ComponentModel.DataAnnotations;

namespace biblio_asp_dz.ViewModels
{
    public class BookEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название обязательно")]
        [Display(Name = "Название книги")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Автор обязателен")]
        [Display(Name = "Автор")]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "Дата обязательна")]
        [Display(Name = "Дата последней выдачи")]
        public DateTime LastIssueDate { get; set; }

        [Display(Name = "ФИО читателя")]
        public string ReaderName { get; set; } = string.Empty;
    }
}
