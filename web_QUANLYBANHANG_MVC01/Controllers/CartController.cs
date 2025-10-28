using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using Newtonsoft.Json;
using web_QUANLYBANHANG_MVC01.Models;

namespace web_QUANLYBANHANG_MVC01.Controllers
{
    public class CartController : Controller
    {
        // ✅ Đúng URL API REST của bạn
        private readonly string apiBase = "https://localhost:7093/api/SANPHAM";

        // ---------------------------
        // HÀM LẤY GIỎ HÀNG TỪ SESSION
        // ---------------------------
        private List<CartItem> LayGioHang()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart;
            }
            return cart;
        }

        // ---------------------------
        // HIỂN THỊ GIỎ HÀNG
        // ---------------------------
        public ActionResult Index()
        {
            var cart = LayGioHang();
            ViewBag.TongTien = cart.Sum(x => x.ThanhTien);
            return View(cart);
        }

        // ---------------------------
        // THÊM SẢN PHẨM VÀO GIỎ (gọi REST API)
        // ---------------------------
        public async Task<ActionResult> ThemVaoGio(int id)
        {
            SANPHAM sp = null;

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync($"{apiBase}/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    sp = JsonConvert.DeserializeObject<SANPHAM>(json);
                }
            }

            if (sp == null)
            {
                TempData["Error"] = "❌ Không tìm thấy sản phẩm.";
                return RedirectToAction("Index", "SANPHAM");
            }

            var cart = LayGioHang();
            var existing = cart.FirstOrDefault(c => c.SanPham.MASANPHAM == id);

            if (existing != null)
                existing.SoLuong++;
            else
                cart.Add(new CartItem { SanPham = sp, SoLuong = 1 });

            Session["Cart"] = cart;

            TempData["Success"] = "✅ Đã thêm sản phẩm vào giỏ hàng!";
            return RedirectToAction("Index");
        }

        // ---------------------------
        // XÓA 1 SẢN PHẨM
        // ---------------------------
        public ActionResult XoaKhoiGio(int id)
        {
            var cart = LayGioHang();
            var item = cart.FirstOrDefault(c => c.SanPham.MASANPHAM == id);
            if (item != null)
                cart.Remove(item);

            Session["Cart"] = cart;
            return RedirectToAction("Index");
        }

        // ---------------------------
        // XÓA TOÀN BỘ GIỎ HÀNG
        // ---------------------------
        public ActionResult XoaTatCa()
        {
            Session["Cart"] = null;
            return RedirectToAction("Index");
        }
    }
}
