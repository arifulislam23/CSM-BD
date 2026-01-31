using BCS.BLL.Services.Books;
using BCS.BLL.Services.Book.DTOs;
using BCS.Web.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace BCS.Web.Controllers
{
    [Authorize]
    public class BookController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IMapper _mapper;

        public BookController(IBookService bookService, IMapper mapper)
        {
            _bookService = bookService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(string searchString, string sortOrder)
        {
            ViewBag.CurrentSort = sortOrder;
            ViewBag.TitleSortParam = string.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            ViewBag.YearSortParam = sortOrder == "year_asc" ? "year_desc" : "year_asc";
            ViewBag.CurrentFilter = searchString;

            var books = await _bookService.GetAllBooksAsync(searchString, sortOrder);
            return View(books);
        }


        public async Task<IActionResult> Details(int id)
        {
            var bookDto = await _bookService.GetBookByIdAsync(id);
            if (bookDto == null) return NotFound();
            return View(bookDto);
        }

       
        [HttpGet]
        public async Task<IActionResult> Upsert(int? id)
        {
            BookViewModel bookVM = new BookViewModel();

            if (id == null || id == 0)
            {
                // Create
                return View(bookVM);
            }
            else
            {
                // Edit
                var bookDto = await _bookService.GetBookByIdAsync(id.Value);
                if (bookDto == null) return NotFound();

                bookVM = _mapper.Map<BookViewModel>(bookDto);

                return View(bookVM);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(BookViewModel model)
        {
            if (ModelState.IsValid)
            {
                int? userId = null;
                var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!string.IsNullOrEmpty(claim) && int.TryParse(claim, out var parsed)) userId = parsed;

                if (model.Id == 0)
                {
                    //Create
                    var dto = _mapper.Map<BookDTO>(model);
                    dto.CreatedByUserId = userId;
                    await _bookService.CreateBookAsync(dto);
                    TempData["success"] = "Book created successfully";
                }
                else
                {
                    // Update
                    var existing = await _bookService.GetBookByIdAsync(model.Id);
                    if (existing == null) return NotFound();

                    var dto = _mapper.Map<BookDTO>(model);
                    dto.UpdateAt = DateTime.UtcNow;
                    dto.UpdatedByUserId = userId;
                    await _bookService.UpdateBookAsync(dto);
                    TempData["success"] = "Book updated successfully";
                }
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var bookToBeDeleted = await _bookService.GetBookByIdAsync(id);
            if (bookToBeDeleted == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            int? userId = null;
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(claim) && int.TryParse(claim, out var parsed)) userId = parsed;

            await _bookService.DeleteBookAsync(id, userId);
            return Json(new { success = true, message = "Delete Successful" });
        }
    }
}