using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using Newtonsoft.Json;

namespace web_QUANLYBANHANG_MVC01.Controllers
{
    public class LoginController : Controller
    {
        private readonly string apiUrl = "https://localhost:7093/api/Login";

        // -------------------------- //
        // HIỂN THỊ TRANG LOGIN
        // -------------------------- //
        public ActionResult Index()
        {
            return View();
        }

        // -------------------------- //
        // XỬ LÝ LOGIN DÙNG GET
        // -------------------------- //
        [HttpPost]
        public async Task<ActionResult> Index(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Vui lòng nhập tên đăng nhập và mật khẩu.";
                return View();
            }

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = $"{apiUrl}?username={username}&password={password}";
                    HttpResponseMessage res = await client.GetAsync(url);

                    if (res.IsSuccessStatusCode)
                    {
                        string data = await res.Content.ReadAsStringAsync();
                        dynamic result = JsonConvert.DeserializeObject(data);

                        // SỬA LỖI: Truy cập bằng tên thuộc tính chữ thường (camelCase)
                        Session["Username"] = (string)result.username;
                        Session["Type"] = (string)result.type;

                        return RedirectToAction("Index", "SANPHAM");
                    }
                    else if (res.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu.";
                    }
                    else
                    {
                        ViewBag.Error = "Không thể kết nối tới máy chủ đăng nhập.";
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Lỗi đăng nhập: " + ex.Message;
            }

            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index");
        }
    }
}