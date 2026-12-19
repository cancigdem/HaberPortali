using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using HaberPortali.Models;
using HaberPortali.Repositories;
using HaberPortali.Services;
using HaberPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HaberPortali.Controllers
{
    [Authorize(Roles = IdentitySeed.AdminRole)]
    public class NewsController : Controller
    {
        private readonly NewsRepository _newsRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly NewsImageService _imageService;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly DashboardNotifier _dashboard;

        public NewsController(NewsRepository newsRepository, CategoryRepository categoryRepository,
            NewsImageService imageService, IMapper mapper, INotyfService notyf, DashboardNotifier dashboard)
        {
            _dashboard = dashboard;
            _newsRepository = newsRepository;
            _categoryRepository = categoryRepository;
            _imageService = imageService;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            var news = await _newsRepository.GetAllForAdminAsync();
            return View(_mapper.Map<List<NewsModel>>(news));
        }

        public async Task<IActionResult> Add()
        {
            await LoadCategoriesAsync();
            return View(new NewsModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(NewsModel model)
        {
            await ValidateFormAsync(model);
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return View(model);
            }

            var news = new News { Created = DateTime.Now };
            CopyFormValues(model, news);
            if (model.ImageFile != null)
            {
                news.ImagePath = await _imageService.SaveAsync(model.ImageFile);
            }

            await _newsRepository.AddAsync(news);
            await _dashboard.NotifyAsync($"Yeni haber eklendi: {news.Title}");
            _notyf.Success("Haber Eklendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var news = await _newsRepository.GetByIdAsync(id);
            if (news == null)
            {
                return NotFound();
            }

            await LoadCategoriesAsync();
            return View(_mapper.Map<NewsModel>(news));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(NewsModel model)
        {
            var news = await _newsRepository.GetByIdAsync(model.Id);
            if (news == null)
            {
                return NotFound();
            }

            await ValidateFormAsync(model);
            if (!ModelState.IsValid)
            {
                model.ImagePath = news.ImagePath;
                await LoadCategoriesAsync();
                return View(model);
            }

            CopyFormValues(model, news);

            string? oldImage = null;
            if (model.ImageFile != null)
            {
                oldImage = news.ImagePath;
                news.ImagePath = await _imageService.SaveAsync(model.ImageFile);
            }

            await _newsRepository.UpdateAsync(news);
            _imageService.Delete(oldImage);
            await _dashboard.NotifyAsync($"Haber güncellendi: {news.Title}");

            _notyf.Success("Haber Güncellendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var news = await _newsRepository.GetByIdAsync(id);
            if (news == null)
            {
                return NotFound();
            }
            return View(_mapper.Map<NewsModel>(news));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var news = await _newsRepository.GetByIdAsync(id);
            if (news == null)
            {
                return NotFound();
            }

            await _newsRepository.DeleteAsync(news);
            _imageService.Delete(news.ImagePath);
            await _dashboard.NotifyAsync($"Haber silindi: {news.Title}");

            _notyf.Success("Haber Silindi");
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActiveAjax(int id)
        {
            var news = await _newsRepository.GetByIdAsync(id);
            if (news == null)
            {
                return Json(new ResultModel { Status = false, Message = "Haber bulunamadı!" });
            }

            news.IsActive = !news.IsActive;
            news.Updated = DateTime.Now;
            await _newsRepository.UpdateAsync(news);
            await _dashboard.NotifyAsync($"Haber {(news.IsActive ? "yayına alındı" : "yayından kaldırıldı")}: {news.Title}");

            return Json(new ResultModel
            {
                Status = true,
                Message = news.IsActive ? "Haber yayına alındı" : "Haber yayından kaldırıldı",
                Data = news.IsActive
            });
        }

        private async Task LoadCategoriesAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = categories
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem { Text = c.Name, Value = c.Id.ToString() })
                .ToList();
        }

        private async Task ValidateFormAsync(NewsModel model)
        {
            if (await _categoryRepository.GetByIdAsync(model.CategoryId) == null)
            {
                ModelState.AddModelError(nameof(model.CategoryId), "Geçerli bir kategori seçiniz!");
            }

            if (model.ImageFile != null)
            {
                var imageError = _imageService.Validate(model.ImageFile);
                if (imageError != null)
                {
                    ModelState.AddModelError(nameof(model.ImageFile), imageError);
                }
            }
        }

        private static void CopyFormValues(NewsModel model, News news)
        {
            news.Title = model.Title;
            news.Summary = model.Summary;
            news.Content = model.Content;
            news.CategoryId = model.CategoryId;
            news.IsBreaking = model.IsBreaking;
            news.IsHeadline = model.IsHeadline;
            news.IsActive = model.IsActive;
            news.Updated = DateTime.Now;
        }
    }
}
