using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;
using biblio_asp_dz.ViewModels;

public class BiblioController : Controller
{
    private readonly BookRepository repo;

    public BiblioController(BookRepository r)
    {
        repo = r;
    }

    public IActionResult Index()
    {
        var books = repo.GetAll().Select(b => new BookListViewModel
        {
            Id = b.Id,
            Title = b.Title,
            Author = b.Author,
            LastIssueDate = b.LastIssueDate,
            ReaderName = b.ReaderName,
            IsTaken = b.IsTaken
        }).ToList();
        return View(books);
    }

    public IActionResult Add(int? id)
    {
        if (id == null || id == 0)
            return View(new BookEditViewModel());

        var book = repo.Get(id.Value);
        if (book == null) return NotFound();

        var viewModel = new BookEditViewModel
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            LastIssueDate = book.LastIssueDate,
            ReaderName = book.ReaderName
        };
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(BookEditViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return View(viewModel);

        var book = new Book
        {
            Id = viewModel.Id,
            Title = viewModel.Title,
            Author = viewModel.Author,
            LastIssueDate = viewModel.LastIssueDate,
            ReaderName = viewModel.ReaderName ?? string.Empty
        };

        if (viewModel.Id > 0)
            repo.Update(book);
        else
            repo.Add(book);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Toggle(int id)
    {
        repo.Toggle(id);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int? id)
    {
        if (id == null) return RedirectToAction(nameof(Index));
        repo.Delete(id.Value);
        return RedirectToAction(nameof(Index));
    }

}