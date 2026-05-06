using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using web_QUANLYBANHANG_MVC01.Models;

namespace web_QUANLYBANHANG_MVC01.Controllers
{
    public class OrderController : Controller
    {
        // Dòng code định nghĩa URL cơ sở của API Order
        private readonly string apiOrder = "https://localhost:7093/api/Order";

        /* ======================================================
           1️⃣ DANH SÁCH ĐƠN HÀNG CỦA KHÁCH
        ====================================================== */
        public async Task<ActionResult> Index()
        {
            if (Session["MAKHACHHANG"] == null)
                return RedirectToAction("Index", "Login");

            int makhach = (int)Session["MAKHACHHANG"];
            List<HOADON> list = new List<HOADON>();

            using (var client = new HttpClient())
            {
                // Dòng code gọi API GET để lấy danh sách hóa đơn theo ID khách hàng
                var res = await client.GetAsync($"{apiOrder}/{makhach}");
                if (res.IsSuccessStatusCode)
                {
                    var json = await res.Content.ReadAsStringAsync();
                    list = JsonConvert.DeserializeObject<List<HOADON>>(json);
                }
            }

            return View(list);
        }

        /* ======================================================
           2️⃣ CHI TIẾT HÓA ĐƠN
        ====================================================== */
        public async Task<ActionResult> Detail(int id)
        {
            if (Session["MAKHACHHANG"] == null)
                return RedirectToAction("Index", "Login");

            List<CHITIETHOADON> details = new List<CHITIETHOADON>();
            HOADON hoadon = null;

            using (var client = new HttpClient())
            {
                // Lấy chi tiết hóa đơn
                // Dòng code gọi API GET để lấy chi tiết của một hóa đơn
                var res = await client.GetAsync($"{apiOrder}/detail/{id}");
                if (res.IsSuccessStatusCode)
                {
                    var json = await res.Content.ReadAsStringAsync();
                    details = JsonConvert.DeserializeObject<List<CHITIETHOADON>>(json);
                }

                // Lấy thông tin hóa đơn (trạng thái, ngày, người duyệt)
                // Dòng code gọi API GET để lấy thông tin đơn lẻ của một hóa đơn
                var resHD = await client.GetAsync($"{apiOrder}/single/{id}");
                if (resHD.IsSuccessStatusCode)
                {
                    var jsonHD = await resHD.Content.ReadAsStringAsync();
                    hoadon = JsonConvert.DeserializeObject<HOADON>(jsonHD);
                }
            }

            ViewBag.MAHOADON = id;
            ViewBag.NGAY = hoadon?.NGAY;
            ViewBag.TRANGTHAI = hoadon?.TRANGTHAI ?? "CHUA_THANH_TOAN";
            ViewBag.NGUOIDUYET = hoadon?.NGUOIDUYET;

            ViewBag.HoaDon = hoadon;
            return View(details);
        }

        /* ======================================================
           3️⃣ KHÁCH THANH TOÁN DEMO → GỬI ADMIN DUYỆT
        ====================================================== */
        [HttpPost]
        public async Task<ActionResult> Pay(int id)
        {
            if (Session["MAKHACHHANG"] == null)
                return RedirectToAction("Index", "Login");

            using (var client = new HttpClient())
            {
                // Dòng code gọi API POST để cập nhật trạng thái "Pay" (Thanh toán) cho hóa đơn
                var res = await client.PostAsync($"{apiOrder}/pay/{id}", null);
                if (res.IsSuccessStatusCode)
                    TempData["Success"] = "Thanh toán thành công! Đơn hàng đã gửi admin duyệt.";
                else
                    TempData["Error"] = "Thanh toán thất bại, vui lòng thử lại.";
            }

            return RedirectToAction("Detail", new { id });
        }

        /* ======================================================
           4️⃣ ADMIN DUYỆT ĐƠN
        ====================================================== */
        [HttpPost]
        public async Task<ActionResult> Approve(int id)
        {
            using (var client = new HttpClient())
            {
                // Dòng code gọi API PUT để cập nhật trạng thái "Approve" (Duyệt) cho hóa đơn
                var res = await client.PutAsync($"{apiOrder}/approve/{id}", null);
                if (res.IsSuccessStatusCode)
                    TempData["Success"] = "Đơn hàng đã được duyệt.";
                else
                    TempData["Error"] = "Duyệt đơn thất bại.";
            }

            return RedirectToAction("Index");
        }
    }
}