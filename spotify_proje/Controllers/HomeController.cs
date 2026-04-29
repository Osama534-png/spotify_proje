using spotify_proje.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using spotify_proje.Data;
using spotify_proje.Models;
using Microsoft.AspNetCore.Authorization;
using spotify_proje.Helpers;

namespace spotify_proje.Controllers
{
    public class HomeController : Controller
    {
        private readonly AddDbContext _db;
        private TimeSpan duration;

        public HomeController(AddDbContext db)
        {
            _db = db;
        }
        



        public IActionResult PublicSongs()
        {
            var songs = _db.Songs
                .Select(s => new PublicSongViewModel
                {
                    Id = s.Id,
                    Title = s.Title,
                    Artist = s.Artist,
                    Album = s.Album,
                    Duration = s.Duration.ToString(@"mm\:ss"),
                    CoverImagePath = s.CoverImagePath,
                    FilePath = s.FilePath,
                    YoutubeLink = s.YoutubeLink,
                    LikeCount = _db.SongLikes.Count(l => l.SongId == s.Id)
                })
                .OrderBy(s => s.Title)
                .ToList();

            return View(songs);
        }


        // Giriş sayfası
        [HttpGet]
        public IActionResult Index()
        {  
            return View(new LoginViewModel());
        }

        // Giriş işlemi

        
        [HttpPost]
        public IActionResult Index(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            Console.WriteLine($"Gelen Username: '{model.Username}'");
            Console.WriteLine($"Gelen Password: '{model.Password}'");

            var admin = _db.Admins.FirstOrDefault(a => a.Username == model.Username);
            if (admin == null)
            {
                ModelState.AddModelError(nameof(model.Username), "Kullanıcı bulunamadı.");
                return View(model);
            }

            var inputHash = PasswordHasher.Hash(model.Password);

            Console.WriteLine($"InputHash: '{inputHash}'");
            Console.WriteLine($"StoredHash: '{admin.PasswordHash}'");

            if (admin.PasswordHash.Trim() != inputHash.Trim())
            {
                ModelState.AddModelError(nameof(model.Password), "Şifre hatalı.");
                return View(model);
            }

            HttpContext.Session.SetString("Admin", admin.Username);
            return RedirectToAction("Dash");
        }


        // Admin paneli
        public IActionResult Dash()
        {
            var adminName = HttpContext.Session.GetString("Admin");
            if (string.IsNullOrEmpty(adminName))
                return RedirectToAction("Index");

                

            var songs = _db.Songs.ToList();
            ViewBag.AdminName = adminName;
            return View(songs); // Views/Home/Dash.cshtml
        }

        // Şarkı beğenme işlemi
        [HttpPost]
        public IActionResult LikeSong(int SongId)
        {
            var adminName = HttpContext.Session.GetString("Admin");
            if (string.IsNullOrEmpty(adminName))
                return RedirectToAction("Index");

            var admin = _db.Admins.FirstOrDefault(a => a.Username == adminName);
            if (admin == null)
                return RedirectToAction("Index");

            // Aynı şarkıyı tekrar beğenmek engellenebilir
            var alreadyLiked = _db.LikedSongs.Any(l => l.AdminId == admin.Id && l.SongId == SongId);
            if (!alreadyLiked)
            {
                var liked = new LikedSong//***
                {
                    AdminId = admin.Id,
                    SongId = SongId,
                    LikedAt = DateTime.Now
                };
                _db.LikedSongs.Add(liked);
                _db.SaveChanges();
                TempData["Message"] = "Şarkı başarıyla beğenildi 🎶";

            }
            if (!_db.Songs.Any(s => s.Id == SongId))
            {
                TempData["Message"] = "⚠️ Şarkı bulunamadı, beğeni işlemi iptal edildi.";
                return RedirectToAction("PublicSongs");
            }

            return RedirectToAction("Dash");
        }

        // Beğenilen şarkılar listesi
        public IActionResult LikedSongs()
        {
            var adminName = HttpContext.Session.GetString("Admin");
            if (string.IsNullOrEmpty(adminName))
                return RedirectToAction("Index");

            var admin = _db.Admins.FirstOrDefault(a => a.Username == adminName);
            if (admin == null)
                return RedirectToAction("Index");

            var liked = _db.LikedSongs
                .Include(ls => ls.Song)
                .Where(ls => ls.AdminId == admin.Id)
                .OrderByDescending(ls => ls.LikedAt)
                .ToList();

            ViewBag.AdminName = admin.Username;
            return View("LikedSongs", liked); // Views/Home/LikedSongs.cshtml
        }
        public IActionResult CheckLikes()//veri ekleneme kontrolu (9) dondurulmust
        {
            var count = _db.LikedSongs.Count();
            return Content($"Toplam Beğeni: {count}");
        }
        [HttpPost]
        public IActionResult UnlikeSong(int SongId)
        {
            var adminName = HttpContext.Session.GetString("Admin");
            if (string.IsNullOrEmpty(adminName))
                return RedirectToAction("Index");

            var admin = _db.Admins.FirstOrDefault(a => a.Username == adminName);
            if (admin == null)
                return RedirectToAction("Index");

            var liked = _db.LikedSongs.FirstOrDefault(l => l.AdminId == admin.Id && l.SongId == SongId);
            if (liked != null)
            {
                _db.LikedSongs.Remove(liked);
                _db.SaveChanges();
                TempData["Message"] = "Şarkı beğeni listesinden kaldırıldı 🗑️";

            }

            return RedirectToAction("LikedSongs");
        }
        [HttpGet]
        public IActionResult AddSong()
        {
            var adminName = HttpContext.Session.GetString("Admin");
            if (string.IsNullOrEmpty(adminName))
                return RedirectToAction("Index");

            return View(new AddSongViewModel());
        }


    
        [HttpPost]
        public async Task<IActionResult> AddSong(AddSongViewModel model)
        {
            var adminName = HttpContext.Session.GetString("Admin");
            if (string.IsNullOrEmpty(adminName))
                return RedirectToAction("Index");

            if (!ModelState.IsValid)
                return View(model);

            string mp3Path = "";
            string imagePath = "";
            string genre = "Unknown";
            TimeSpan duration = TimeSpan.Zero; // ⏱️ Dışarıda tanımlandı

            try
            {
                // MP3 dosyasını yükle
                if (model.Mp3File != null && model.Mp3File.Length > 0)
                {
                    var mp3Name = $"{model.Title}_{model.Artist}{Path.GetExtension(model.Mp3File.FileName)}";
                    var mp3Directory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "songs");

                    if (!Directory.Exists(mp3Directory))
                        Directory.CreateDirectory(mp3Directory);

                    var mp3SavePath = Path.Combine(mp3Directory, mp3Name);

                    if (System.IO.File.Exists(mp3SavePath))
                    {
                        mp3Name = $"{model.Title}_{model.Artist}_{DateTime.Now.Ticks}{Path.GetExtension(model.Mp3File.FileName)}";
                        mp3SavePath = Path.Combine(mp3Directory, mp3Name);
                    }

                    using var stream = new FileStream(mp3SavePath, FileMode.Create);
                    await model.Mp3File.CopyToAsync(stream);

                    mp3Path = $"songs/{mp3Name}";
                }

                // Kapak görselini yükle
                if (model.CoverImage != null && model.CoverImage.Length > 0)
                {
                    var imageName = $"{model.Title}_{model.Artist}{Path.GetExtension(model.CoverImage.FileName)}";
                    var imageDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "covers");

                    if (!Directory.Exists(imageDirectory))
                        Directory.CreateDirectory(imageDirectory);

                    var imageSavePath = Path.Combine(imageDirectory, imageName);

                    if (System.IO.File.Exists(imageSavePath))
                    {
                        imageName = $"{model.Title}_{model.Artist}_{DateTime.Now.Ticks}{Path.GetExtension(model.CoverImage.FileName)}";
                        imageSavePath = Path.Combine(imageDirectory, imageName);
                    }

                    using var stream = new FileStream(imageSavePath, FileMode.Create);
                    await model.CoverImage.CopyToAsync(stream);

                    imagePath = $"images/covers/{imageName}";
                }

                // MP3 analizi (tür ve süre)
                try
                {
                    var mp3FullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", mp3Path);
                    var file = TagLib.File.Create(mp3FullPath);

                    genre = file.Tag.FirstGenre ?? "Unknown";
                    duration = file.Properties.Duration;

                    Console.WriteLine($"Tür: {genre}");
                    Console.WriteLine($"Süre: {duration}");
                }
                catch
                {
                    genre = "Unknown";
                    duration = TimeSpan.Zero;
                }

                // Veritabanına şarkıyı kaydet
                var song = new Song
                {
                    Title = model.Title,
                    Artist = model.Artist,
                    Album = model.Album,
                    Duration = duration,
                    FilePath = mp3Path,
                    CoverImagePath = imagePath,
                    Genre = genre,
                    YoutubeLink = model.YoutubeLink,
                    Lyrics = model.Lyrics ?? ""
                };

                _db.Songs.Add(song);
                _db.SaveChanges();

                TempData["Message"] = "🎶 Yeni şarkı başarıyla yüklendi ve eşleşti!";
                return RedirectToAction("Dash");
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"⚠️ Yükleme sırasında hata oluştu: {ex.Message}";
                return View(model);
            }
        }
        public IActionResult DuplicateSongs()
        {
            var duplicates = _db.Songs
                .GroupBy(s => new { s.Title, s.Artist })
                .Where(g => g.Count() > 1)
                .SelectMany(g => g.Skip(1)) // ilk kaydı tut, diğerlerini getir
                .ToList();

            return View(duplicates);
        }

        [HttpPost]
        public IActionResult DeleteSong(int SongId)
        {
            var song = _db.Songs.FirstOrDefault(s => s.Id == SongId);
            if (song != null)
            {
                _db.Songs.Remove(song);
                _db.SaveChanges();
                TempData["Message"] = $"'{song.Title}' şarkısı silindi.";
            }
            return RedirectToAction("Dash");
        }
        public IActionResult Details(int id)
        {
            var song = _db.Songs.FirstOrDefault(s => s.Id == id);
            if (song == null) return NotFound();

            return View(song); // song → Details.cshtml
        }

       
        [HttpPost]
        public IActionResult LikeSongPublic(int id)
        {
            Console.WriteLine("Beğenilen şarkı ID: " + id); // 🔍 Test amaçlı loglama

            var browserId = Request.Cookies["BrowserId"];
            if (browserId == null)
            {
                browserId = Guid.NewGuid().ToString();
                Response.Cookies.Append("BrowserId", browserId, new CookieOptions
                {
                    Expires = DateTimeOffset.Now.AddYears(1) // 🎯 Kalıcı takip için
                });
            }

            var exists = _db.SongLikes.Any(x => x.SongId == id && x.BrowserId == browserId);
            if (!exists)
            {
                _db.SongLikes.Add(new SongLike
                {
                    SongId = id,
                    LikedAt = DateTime.Now,
                    BrowserId = browserId
                });
                _db.SaveChanges();
            }

            return RedirectToAction("PublicSongs");
        }
        public IActionResult TopLikedSongs()
        {
            var songs = _db.Songs
                .Select(s => new PublicSongViewModel
                {
                    Id = s.Id,
                    Title = s.Title,
                    Artist = s.Artist,
                    Album = s.Album,
                    Duration = s.Duration.ToString(@"mm\:ss"),
                    CoverImagePath = s.CoverImagePath,
                    FilePath = s.FilePath,
                    YoutubeLink = s.YoutubeLink,
                    LikeCount = _db.SongLikes.Count(l => l.SongId == s.Id)
                })
                .OrderByDescending(s => s.LikeCount) //  🎯 En çok beğeni en üste
                .ToList();

            return View(songs);
        }
        public JsonResult FilterSongs(string query)
        {
            string lowered = query?.ToLower() ?? "";

            var songs = _db.Songs
                .Where(s => s.Title.ToLower().Contains(lowered))
                .OrderBy(s => s.Title)
                .Select(s => new
                {
                    s.Id,
                    s.Title,
                    s.Artist,
                    s.Album
                })
                .Take(10)
                .ToList();

            return Json(songs);
        }
        public IActionResult SavedSongs()
        {
            var saved = _db.Songs.Where(s => s.IsSaved).ToList();
            return View(saved);
        }
        [HttpPost]
        public IActionResult SaveSong(int SongId)
        {
            var song = _db.Songs.Find(SongId);
            if (song != null)
            {
                song.IsSaved = true;
                _db.SaveChanges();
                TempData["Message"] = $"{song.Title} başarıyla listeye eklendi ✅";
            }
            return RedirectToAction("Dash");
        }
        [HttpPost]
        public IActionResult RemoveSavedSong(int SongId)
        {
            var song = _db.Songs.Find(SongId);
            if (song != null)
            {
                song.IsSaved = false;
                _db.SaveChanges();
                TempData["Message"] = $"{song.Title} başarıyla listeye silindi ✅";

            }
            return RedirectToAction("SavedSongs");
        }
       

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        






    }
}//resim album, duration, yt yapildi
//view moddel/yapildi 

//eklenecek seyler: yapildi
//arama ve edit 