using AutoMapper;
using HaberPortali.Hubs;
using HaberPortali.Models;
using HaberPortali.Repositories;
using HaberPortali.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace HaberPortali.Services
{
    public class DashboardNotifier
    {
        private readonly IHubContext<GeneralHub> _hub;
        private readonly NewsRepository _newsRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly CommentRepository _commentRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;

        public DashboardNotifier(IHubContext<GeneralHub> hub, NewsRepository newsRepository,
            CategoryRepository categoryRepository, CommentRepository commentRepository,
            UserManager<AppUser> userManager, IMapper mapper)
        {
            _commentRepository = commentRepository;
            _hub = hub;
            _newsRepository = newsRepository;
            _categoryRepository = categoryRepository;
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<DashboardModel> GetDashboardAsync()
        {
            return new DashboardModel
            {
                TotalNews = await _newsRepository.Where(n => true).CountAsync(),
                ActiveNews = await _newsRepository.Where(n => n.IsActive).CountAsync(),
                BreakingNews = await _newsRepository.Where(n => n.IsActive && n.IsBreaking).CountAsync(),
                CategoryCount = await _categoryRepository.Where(c => true).CountAsync(),
                UserCount = await _userManager.Users.CountAsync(),
                PendingComments = await _commentRepository.Where(c => !c.IsActive).CountAsync(),
                Latest = _mapper.Map<List<NewsModel>>(await _newsRepository.GetAllForAdminAsync(take: 5))
            };
        }

        public async Task NotifyAsync(string message)
        {
            var model = await GetDashboardAsync();
            await _hub.Clients.All.SendAsync("onDashboardUpdate", new
            {
                message,
                time = DateTime.Now.ToString("HH:mm:ss"),
                model.TotalNews,
                model.ActiveNews,
                model.BreakingNews,
                model.CategoryCount,
                model.UserCount,
                model.PendingComments,
                latest = model.Latest.Select(n => new
                {
                    n.Id,
                    n.Title,
                    n.CategoryName,
                    created = n.Created.ToString("dd.MM.yyyy HH:mm")
                })
            });
        }
    }
}
