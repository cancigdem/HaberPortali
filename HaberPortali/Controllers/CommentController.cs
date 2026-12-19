using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using HaberPortali.Models;
using HaberPortali.Repositories;
using HaberPortali.Services;
using HaberPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HaberPortali.Controllers
{
    [Authorize(Roles = IdentitySeed.AdminRole)]
    public class CommentController : Controller
    {
        private readonly CommentRepository _commentRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly DashboardNotifier _dashboard;

        public CommentController(CommentRepository commentRepository, IMapper mapper, INotyfService notyf,
            DashboardNotifier dashboard)
        {
            _commentRepository = commentRepository;
            _mapper = mapper;
            _notyf = notyf;
            _dashboard = dashboard;
        }

        public async Task<IActionResult> Index()
        {
            var comments = await _commentRepository.GetAllForAdminAsync();
            return View(_mapper.Map<List<CommentModel>>(comments));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var comment = await _commentRepository.GetWithDetailsAsync(id);
            if (comment == null)
            {
                return NotFound();
            }

            comment.IsActive = !comment.IsActive;
            comment.Updated = DateTime.Now;
            await _commentRepository.UpdateAsync(comment);

            var state = comment.IsActive ? "onaylandı" : "yayından kaldırıldı";
            await _dashboard.NotifyAsync($"Yorum {state}: {comment.User?.UserName} → {comment.News?.Title}");
            _notyf.Success(comment.IsActive ? "Yorum Onaylandı" : "Yorum Yayından Kaldırıldı");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var comment = await _commentRepository.GetWithDetailsAsync(id);
            if (comment == null)
            {
                return NotFound();
            }
            return View(_mapper.Map<CommentModel>(comment));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var comment = await _commentRepository.GetWithDetailsAsync(id);
            if (comment == null)
            {
                return NotFound();
            }

            await _commentRepository.DeleteAsync(comment);
            await _dashboard.NotifyAsync($"Yorum silindi: {comment.User?.UserName} → {comment.News?.Title}");
            _notyf.Success("Yorum Silindi");
            return RedirectToAction("Index");
        }
    }
}
