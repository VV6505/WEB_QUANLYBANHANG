using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using Newtonsoft.Json.Linq;
using web_QUANLYBANHANG_ADMIN.Models;

namespace web_QUANLYBANHANG_ADMIN.Controllers
{
    public class LoginController : Controller
    {
        // Dòng code định nghĩa URL cơ sở của API Login
        private readonly string apiUrl = "https://localhost:7093/api/Login";

        // --------------------------
        // HIỂN THỊ TRANG LOGIN
        // --------------------------
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        // --------------------------
        // XỬ LÝ ĐĂNG NHẬP
        // --------------------------
        [HttpPost]
        public async Task<ActionResult> Index(Login model)
        {
            if (string.IsNullOrWhiteSpace(model.Username) || string.IsNullOrWhiteSpace(model.Password))
            {
                ViewBag.Error = "Vui lòng nhập tên đăng nhập và mật khẩu.";
                return View();
            }

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // Dòng code tạo URL API với query string chứa username và password
                    string url = $"{apiUrl}?username={model.Username}&password={model.Password}";
                    // Dòng code gọi API GET để kiểm tra thông tin đăng nhập và lấy thông tin tài khoản
                    HttpResponseMessage res = await client.GetAsync(url);

                    if (!res.IsSuccessStatusCode)
                    {
                        ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu.";
                        return View();
                    }

                    string json = await res.Content.ReadAsStringAsync();
                    var obj = JObject.Parse(json);

                    // Lấy dữ liệu trả về từ API
                    string user = obj["username"]?.ToString();
                    string type = obj["type"]?.ToString();
                    int? partyId = obj["party_ID"]?.ToObject<int?>();

                    if (string.IsNullOrEmpty(user))
                    {
                        ViewBag.Error = "Không thể xác định tài khoản.";
                        return View();
                    }

                    // Nếu KHÔNG phải ADMIN => chặn đăng nhập
                    if (string.IsNullOrEmpty(type) || !type.Equals("ADMIN", StringComparison.OrdinalIgnoreCase))
                    {
                        ViewBag.Error = "Chỉ tài khoản ADMIN mới được phép đăng nhập.";
                        Session.Clear();
                        return View();
                    }

                    // Lưu session admin
                    Session["AdminUsername"] = user;
                    Session["AdminType"] = type;
                    Session["AdminID"] = partyId ?? 0;

                    // Đăng nhập thành công → chuyển sang danh sách sản phẩm
                    return RedirectToAction("Index", "SANPHAM");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Lỗi đăng nhập: " + ex.Message;
                return View();
            }
        }

        // --------------------------
        // ĐĂNG XUẤT
        // --------------------------
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index");
        }
    }
}