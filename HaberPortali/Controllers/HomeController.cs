using System.Diagnostics;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using HaberPortali.Models;
using HaberPortali.Repositories;
using HaberPortali.Services;
using HaberPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HaberPortali.Controllers
{
    public class HomeController : Controller
    {
        private readonly NewsRepository _newsRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly DashboardNotifier _dashboard;
        private readonly CommentRepository _commentRepository;
        private readonly AccountService _accountService;

        public HomeController(NewsRepository newsRepository, CategoryRepository categoryRepository,
            IMapper mapper, INotyfService notyf, SignInManager<AppUser> signInManager,
            UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, DashboardNotifier dashboard,
            CommentRepository commentRepository, AccountService accountService)
        {
            _commentRepository = commentRepository;
            _accountService = accountService;
            _dashboard = dashboard;
            _newsRepository = newsRepository;
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _notyf = notyf;
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var headlines = await _newsRepository.GetHeadlinesAsync(4);
            if (headlines.Count == 0)
            {
                headlines = await _newsRepository.GetLatestAsync(4);
            }

            var model = new HomeModel
            {
                Headlines = _mapper.Map<List<NewsModel>>(headlines),
                Latest = _mapper.Map<List<NewsModel>>(
                    await _newsRepository.GetLatestAsync(6, headlines.Select(n => n.Id))),
                Breaking = _mapper.Map<List<NewsModel>>(await _newsRepository.GetBreakingAsync(5))
            };

            foreach (var category in await _categoryRepository.GetActiveAsync())
            {
                var news = await _newsRepository.GetByCategoryAsync(category.Id, take: 3);
                if (news.Count > 0)
                {
                    model.Sections.Add(new CategorySectionModel
                    {
                        CategoryId = category.Id,
                        CategoryName = category.Name,
                        News = _mapper.Map<List<NewsModel>>(news)
                    });
                }
            }

            return View(model);
        }

        public async Task<IActionResult> Category(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null || !category.IsActive)
            {
                return NotFound();
            }

            return View("NewsList", new NewsListModel
            {
                Title = category.Name,
                Subtitle = $"{category.Name} kategorisindeki haberler",
                News = _mapper.Map<List<NewsModel>>(await _newsRepository.GetByCategoryAsync(id))
            });
        }

        public async Task<IActionResult> Breaking()
        {
            return View("NewsList", new NewsListModel
            {
                Title = "Son Dakika",
                Subtitle = "Son dakika olarak işaretlenen haberler",
                EmptyMessage = "Şu anda son dakika haberi bulunmuyor.",
                News = _mapper.Map<List<NewsModel>>(await _newsRepository.GetBreakingAsync())
            });
        }

        public async Task<IActionResult> Detail(int id)
        {
            var news = await _newsRepository.GetPublishedByIdAsync(id);
            if (news == null)
            {
                return NotFound();
            }

            return View(new NewsDetailModel
            {
                News = _mapper.Map<NewsModel>(news),
                Related = _mapper.Map<List<NewsModel>>(
                    await _newsRepository.GetByCategoryAsync(news.CategoryId, take: 3, excludeId: news.Id)),
                Comments = _mapper.Map<List<CommentModel>>(await _commentRepository.GetApprovedByNewsAsync(news.Id))
            });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCommentAjax(CommentModel model)
        {
            if (!ModelState.IsValid)
            {
                var error = ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage;
                return Json(new ResultModel { Status = false, Message = error });
            }

            var news = await _newsRepository.GetPublishedByIdAsync(model.NewsId);
            if (news == null)
            {
                return Json(new ResultModel { Status = false, Message = "Haber bulunamadı!" });
            }

            var comment = new Comment
            {
                NewsId = news.Id,
                UserId = _userManager.GetUserId(User)!,
                Text = model.Text.Trim(),
                IsActive = false,
                Created = DateTime.Now,
                Updated = DateTime.Now
            };
            await _commentRepository.AddAsync(comment);
            await _dashboard.NotifyAsync($"Yeni yorum onay bekliyor: {User.Identity!.Name} → {news.Title}");

            return Json(new ResultModel { Status = true, Message = "Yorumunuz alındı. Yönetici onayından sonra yayınlanacaktır." });
        }

        public async Task<IActionResult> Search(string? q)
        {
            var term = q?.Trim() ?? string.Empty;
            if (term.Length > 100)
            {
                term = term[..100];
            }
            ViewData["SearchTerm"] = term;

            if (term.Length == 0)
            {
                return View("NewsList", new NewsListModel
                {
                    Title = "Haber Ara",
                    EmptyMessage = "Aramak istediğiniz kelimeyi üstteki arama kutusuna yazınız."
                });
            }

            var results = await _newsRepository.SearchAsync(term);
            return View("NewsList", new NewsListModel
            {
                Title = "Arama Sonuçları",
                Subtitle = $"\"{term}\" için {results.Count} sonuç bulundu",
                EmptyMessage = "Aramanızla eşleşen haber bulunamadı. Farklı bir kelime deneyiniz.",
                News = _mapper.Map<List<NewsModel>>(results)
            });
        }

        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return User.IsInRole(IdentitySeed.AdminRole) ? RedirectToAction("Index", "Admin") : RedirectToAction("Index");
            }
            return View(new LoginModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.UserName, model.Password, model.KeepMe, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                if (Url.IsLocalUrl(model.ReturnUrl))
                {
                    return Redirect(model.ReturnUrl!);
                }

                var user = await _userManager.FindByNameAsync(model.UserName);
                if (user != null && await _userManager.IsInRoleAsync(user, IdentitySeed.AdminRole))
                {
                    return RedirectToAction("Index", "Admin");
                }
                var name = string.IsNullOrWhiteSpace(user?.FullName) ? user?.UserName : user.FullName;
                _notyf.Success($"Hoş geldiniz, {name}");
                return RedirectToAction("Index");
            }

            _notyf.Error(result.IsLockedOut
                ? "Çok fazla hatalı deneme yapıldı. Lütfen 5 dakika sonra tekrar deneyiniz."
                : "Kullanıcı adı veya parola hatalı!");
            return View(model);
        }

        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index");
            }
            return View(new RegisterModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new AppUser
            {
                FullName = model.FullName.Trim(),
                UserName = model.UserName.Trim(),
                Email = model.Email.Trim()
            };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(model);
            }

            await IdentitySeed.EnsureRoleAsync(_roleManager, IdentitySeed.MemberRole);
            await _userManager.AddToRoleAsync(user, IdentitySeed.MemberRole);
            await _dashboard.NotifyAsync($"Yeni üye kaydoldu: {user.FullName} ({user.UserName})");

            _notyf.Success("Üye kaydınız oluşturuldu. Oturum açabilirsiniz.");
            return RedirectToAction("Login");
        }

        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }
            return View(await _accountService.GetProfileAsync(user));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }
            if (!ModelState.IsValid)
            {
                return View(await _accountService.GetProfileAsync(user, model));
            }

            var errors = await _accountService.UpdateProfileAsync(user, model);
            if (errors.Count > 0)
            {
                foreach (var error in errors)
                {
                    ModelState.AddModelError("", error);
                }
                return View(await _accountService.GetProfileAsync(user, model));
            }

            _notyf.Success(string.IsNullOrEmpty(model.NewPassword) ? "Bilgileriniz güncellendi" : "Bilgileriniz ve parolanız güncellendi");
            return RedirectToAction("Profile");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? code)
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
                StatusCode = code
            });
        }
    }
}
