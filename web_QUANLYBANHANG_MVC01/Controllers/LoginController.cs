using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using Newtonsoft.Json.Linq;

namespace web_QUANLYBANHANG_MVC01.Controllers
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
                    // API có thể cần tham số Tên Khách hàng để trả về tên hiển thị
                    // Nếu API không cung cấp, ta dùng username làm tên hiển thị
                    // Dòng code tạo URL API với query string chứa username và password
                    string url = $"{apiUrl}?username={username}&password={password}";
                    // Dòng code gọi API GET để kiểm tra thông tin đăng nhập
                    HttpResponseMessage res = await client.GetAsync(url);

                    if (!res.IsSuccessStatusCode)
                    {
                        ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu.";
                        return View();
                    }

                    string json = await res.Content.ReadAsStringAsync();
                    var obj = JObject.Parse(json);

                    // Lấy dữ liệu trả về
                    string user = obj["username"]?.ToString();
                    string type = obj["type"]?.ToString();
                    int? partyId = obj["party_ID"]?.ToObject<int?>();

                    // LẤY TÊN HIỂN THỊ TỪ API (Giả định key là "name" hoặc "customer_name")
                    // Nếu key không tồn tại, nó sẽ dùng lại 'user' (tên đăng nhập)
                    string displayName = obj["customer_name"]?.ToString() ?? user; // 👈 CẬP NHẬT KEY NÀY NẾU KHÁC

                    if (string.IsNullOrEmpty(user))
                    {
                        ViewBag.Error = "Không thể xác định tài khoản.";
                        return View();
                    }

                    // Lưu session
                    Session["Username"] = displayName; // 👈 Dùng tên hiển thị (tên khách hàng)
                    Session["Type"] = type;
                    Session["MAKHACHHANG"] = partyId ?? 0;

                    // ... (Logic kiểm tra ADMIN giữ nguyên) ...

                    // Thành công → chuyển sang danh sách sản phẩm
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
            return RedirectToAction("Index", "SANPHAM");
        }
    }
}