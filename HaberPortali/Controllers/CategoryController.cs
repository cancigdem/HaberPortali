using System.Globalization;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using HaberPortali.Models;
using HaberPortali.Repositories;
using HaberPortali.Services;
using HaberPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HaberPortali.Controllers
{
    [Authorize(Roles = IdentitySeed.AdminRole)]
    public class CategoryController : Controller
    {
        private readonly CategoryRepository _categoryRepository;
        private readonly NewsRepository _newsRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly DashboardNotifier _dashboard;

        public CategoryController(CategoryRepository categoryRepository, NewsRepository newsRepository,
            IMapper mapper, INotyfService notyf, DashboardNotifier dashboard)
        {
            _dashboard = dashboard;
            _categoryRepository = categoryRepository;
            _newsRepository = newsRepository;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.GetAllAsync();
            var counts = await _newsRepository.GetCountsByCategoryAsync();

            var models = _mapper.Map<List<CategoryModel>>(categories.OrderBy(c => c.Name));
            foreach (var model in models)
            {
                model.NewsCount = counts.GetValueOrDefault(model.Id);
            }
            return View(models);
        }

        public IActionResult Add()
        {
            return View(new CategoryModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(CategoryModel model)
        {
            await ValidateUniqueNameAsync(model);
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _categoryRepository.AddAsync(new Category
            {
                Name = model.Name.Trim(),
                IsActive = model.IsActive,
                Created = DateTime.Now,
                Updated = DateTime.Now
            });
            await _dashboard.NotifyAsync($"Yeni kategori eklendi: {model.Name.Trim()}");
            _notyf.Success("Kategori Eklendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(_mapper.Map<CategoryModel>(category));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(CategoryModel model)
        {
            var category = await _categoryRepository.GetByIdAsync(model.Id);
            if (category == null)
            {
                return NotFound();
            }

            await ValidateUniqueNameAsync(model);
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            category.Name = model.Name.Trim();
            category.IsActive = model.IsActive;
            category.Updated = DateTime.Now;
            await _categoryRepository.UpdateAsync(category);
            await _dashboard.NotifyAsync($"Kategori güncellendi: {category.Name}");

            _notyf.Success("Kategori Güncellendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            var model = _mapper.Map<CategoryModel>(category);
            model.NewsCount = await _newsRepository.Where(n => n.CategoryId == id).CountAsync();
            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            if (await _newsRepository.Where(n => n.CategoryId == id).AnyAsync())
            {
                _notyf.Error("Bu kategoride haber bulunduğu için silinemez!");
                return RedirectToAction("Index");
            }

            await _categoryRepository.DeleteAsync(category);
            await _dashboard.NotifyAsync($"Kategori silindi: {category.Name}");
            _notyf.Success("Kategori Silindi");
            return RedirectToAction("Index");
        }

        private async Task ValidateUniqueNameAsync(CategoryModel model)
        {
            var name = model.Name?.Trim();
            var turkish = new CultureInfo("tr-TR");
            var categories = await _categoryRepository.GetAllAsync();
            if (categories.Any(c => c.Id != model.Id && string.Compare(c.Name, name, turkish, CompareOptions.IgnoreCase) == 0))
            {
                ModelState.AddModelError(nameof(model.Name), "Bu isimde bir kategori zaten kayıtlı!");
            }
        }
    }
}
