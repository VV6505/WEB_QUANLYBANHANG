using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using web_QUANLYBANHANG_ADMIN.Models;

namespace web_QUANLYBANHANG_ADMIN.Controllers
{
    public class OrderController : Controller
    {
        // Dòng code định nghĩa URL cơ sở của API Order
        private readonly string apiOrder = "https://localhost:7093/api/Order";

        /* ======================================================
           KIỂM TRA ĐĂNG NHẬP ADMIN
        ====================================================== */
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["AdminUsername"] == null)
            {
                filterContext.Result = RedirectToAction("Index", "Login");
                return;
            }
            base.OnActionExecuting(filterContext);
        }

        /* ======================================================
           DANH SÁCH TẤT CẢ ĐƠN HÀNG
        ====================================================== */
        public async Task<ActionResult> Index()
        {
            ViewBag.ActiveMenu = "Order"; // giúp Layout đánh dấu menu hiện tại
            List<HOADON> list = new List<HOADON>();

            using (var client = new HttpClient())
            {
                // Gọi API GET để lấy danh sách TẤT CẢ đơn hàng (cho Admin)
                var res = await client.GetAsync($"{apiOrder}/all"); // đảm bảo API có route này
                if (!res.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Không lấy được danh sách đơn hàng.";
                    return View(list);
                }

                var json = await res.Content.ReadAsStringAsync();
                list = JsonConvert.DeserializeObject<List<HOADON>>(json);
            }

            return View(list);
        }

        /* ======================================================
           XEM CHI TIẾT MỘT ĐƠN HÀNG
        ====================================================== */
        public async Task<ActionResult> Detail(int id)
        {
            List<CHITIETHOADON> details = new List<CHITIETHOADON>();
            HOADON hoadon = null;

            using (var client = new HttpClient())
            {
                // lấy chi tiết hóa đơn
                // Dòng code gọi API GET để lấy chi tiết của một hóa đơn
                var res = await client.GetAsync($"{apiOrder}/detail/{id}");
                if (res.IsSuccessStatusCode)
                {
                    var json = await res.Content.ReadAsStringAsync();
                    details = JsonConvert.DeserializeObject<List<CHITIETHOADON>>(json);
                }

                // lấy thông tin hóa đơn
                // Dòng code gọi API GET để lấy thông tin đơn lẻ của một hóa đơn
                var resHD = await client.GetAsync($"{apiOrder}/single/{id}");
                if (resHD.IsSuccessStatusCode)
                {
                    var jsonHD = await resHD.Content.ReadAsStringAsync();
                    hoadon = JsonConvert.DeserializeObject<HOADON>(jsonHD);
                }
            }

            if (hoadon == null)
            {
                TempData["Error"] = "Không tìm thấy hóa đơn cần xem.";
                return RedirectToAction("Index");
            }

            ViewBag.HoaDon = hoadon;
            ViewBag.ActiveMenu = "Order";
            return View(details);
        }

        /* ======================================================
           ADMIN DUYỆT ĐƠN HÀNG
        ====================================================== */
        [HttpPost]
        public async Task<ActionResult> Approve(int id)
        {
            using (var client = new HttpClient())
            {
                // Truyền thêm tên người duyệt để lưu vào DB nếu API hỗ trợ
                var nguoiduyet = Session["AdminUsername"]?.ToString() ?? "Admin";
                var content = new StringContent($"\"{nguoiduyet}\"", System.Text.Encoding.UTF8, "application/json");

                //Code gọi API PUT để cập nhật trạng thái "Approve" (Duyệt) cho hóa đơn
                var res = await client.PutAsync($"{apiOrder}/approve/{id}", content);
                if (res.IsSuccessStatusCode)
                    TempData["Success"] = $"Đơn hàng #{id} đã được duyệt thành công.";
                else
                    TempData["Error"] = $"Duyệt đơn hàng #{id} thất bại.";
            }

            return RedirectToAction("Index");
        }
    }
}