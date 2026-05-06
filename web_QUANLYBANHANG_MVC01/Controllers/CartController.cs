using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.Services.Description;
using web_QUANLYBANHANG_MVC01.Models;

namespace web_QUANLYBANHANG_MVC01.Controllers
{
    public class CartController : Controller
    {
        // Code định nghĩa URL cơ sở của API Cart
        private readonly string apiCart = "https://localhost:7093/api/Cart";
        // Code định nghĩa URL cơ sở của API Order (dùng cho Checkout)
        private readonly string apiOrder = "https://localhost:7093/api/Order";
        // Code định nghĩa URL cơ sở của API Product (dùng để lấy thông tin SP)
        private readonly string apiProduct = "https://localhost:7093/api/SANPHAM";

        private List<CartItem> LayGioHang()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart; // Lưu giỏ hàng mới vào Session
            }
            return cart;
        }

        public ActionResult Index()
        {
            var cart = LayGioHang();
            ViewBag.TongTien = cart.Sum(x => x.ThanhTien);
            return View(cart);
        }

        [ChildActionOnly]
        public ActionResult CartSummary()
        {
            var cartItems = LayGioHang();

            var viewModel = new CartSummaryViewModel
            {
                TotalItems = cartItems.Sum(item => item.SoLuong),
                TotalAmount = cartItems.Sum(item => item.ThanhTien)
            };

            return PartialView("_CartSummary", viewModel);
        }

        public async Task<ActionResult> ThemVaoGio(int id, int soLuong = 1)
        {
            if (Session["MAKHACHHANG"] == null)
            {
                TempData["Error"] = "Bạn cần đăng nhập để thêm sản phẩm vào giỏ hàng.";
                return RedirectToAction("Index", "Login");
            }

            if (soLuong < 1)
            {
                soLuong = 1;
            }

            SANPHAM sp = null;
            using (var client = new HttpClient())
            {
                // Dòng code gọi API GET để lấy thông tin chi tiết sản phẩm
                var res = await client.GetAsync($"{apiProduct}/{id}");
                if (res.IsSuccessStatusCode)
                {
                    var json = await res.Content.ReadAsStringAsync();
                    sp = JsonConvert.DeserializeObject<SANPHAM>(json);
                }
            }

            if (sp == null)
            {
                TempData["Error"] = "Không tìm thấy sản phẩm.";
                return RedirectToAction("Index", "SANPHAM");
            }

            var cart = LayGioHang();
            var existing = cart.FirstOrDefault(c => c.SanPham.MASANPHAM == id);

            //CỘNG THÊM 1 SẢN PHẨM, KHÔNG KIỂM TRA TỒN KHO
            if (existing != null)
                existing.SoLuong += soLuong; // soLuong ở đây là 1
            else
                cart.Add(new CartItem { SanPham = sp, SoLuong = soLuong });

            Session["Cart"] = cart; //Lưu giỏ hàng sau khi thêm/cập nhật vào Session
            TempData["Success"] = $"Đã thêm {soLuong} sản phẩm vào giỏ hàng!";
            return RedirectToAction("Index");
        }

        public ActionResult XoaKhoiGio(int id)
        {
            var cart = LayGioHang();
            var item = cart.FirstOrDefault(c => c.SanPham.MASANPHAM == id);
            if (item != null)
            {
                cart.Remove(item);
                Session["Cart"] = cart;
            }
            return RedirectToAction("Index");
        }

        public ActionResult XoaTatCa()
        {
            Session["Cart"] = null;
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult CapNhatSoLuong(int id, int soLuong)
        {
            if (soLuong <= 0)
            {
                return RedirectToAction("Index");
            }

            var cart = LayGioHang();
            var item = cart.FirstOrDefault(c => c.SanPham.MASANPHAM == id);
            if (item != null)
            {
                item.SoLuong = soLuong;
                Session["Cart"] = cart;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult CapNhatTatCaSoLuong(FormCollection form)
        {
            var cart = LayGioHang();
            var ids = form.AllKeys.Where(k => k.StartsWith("id_")).ToList();

            foreach (var key in ids)
            {
                var productIdStr = key.Replace("id_", "");
                if (int.TryParse(productIdStr, out int productId))
                {
                    var quantityKey = "soLuong_" + productIdStr;
                    if (int.TryParse(form[quantityKey], out int quantity) && quantity > 0)
                    {
                        var item = cart.FirstOrDefault(c => c.SanPham.MASANPHAM == productId);
                        if (item != null)
                        {
                            item.SoLuong = quantity;
                        }
                    }
                }
            }

            Session["Cart"] = cart;
            return RedirectToAction("Index");
        }

        public ActionResult DatHang()
        {
            var cart = LayGioHang();
            if (cart == null || !cart.Any())
            {
                TempData["Error"] = "Bạn chưa có sản phẩm nào trong giỏ hàng.";
                return RedirectToAction("Index");
            }
            ViewBag.TongTien = cart.Sum(x => x.ThanhTien);
            return View("DatHang", cart);
        }

        [HttpPost]
        public async Task<ActionResult> XacNhanDatHang()
        {
            if (Session["MAKHACHHANG"] == null)
            {
                TempData["Error"] = "Bạn cần đăng nhập để đặt hàng.";
                return RedirectToAction("Index", "Login");
            }

            var cart = LayGioHang();
            if (cart == null || !cart.Any())
            {
                TempData["Error"] = "Giỏ hàng của bạn đang trống!";
                return RedirectToAction("Index");
            }

            int makhach = (int)Session["MAKHACHHANG"];

            // Gửi từng sản phẩm lên API giỏ hàng
            using (var client = new HttpClient())
            {
                foreach (var item in cart)
                {
                    var obj = new
                    {
                        MAKHACHHANG = makhach,
                        Item = new
                        {
                            MASANPHAM = item.SanPham.MASANPHAM,
                            SOLUONG = item.SoLuong,
                            DONGIA = item.SanPham.DONGIA
                        }
                    };
                    // Dòng code gọi API POST để thêm từng sản phẩm vào giỏ hàng trên server
                    await client.PostAsJsonAsync($"{apiCart}/add", obj); // API POST để thêm từng sản phẩm vào giỏ hàng trên server
                }
            }

            // Gọi API checkout
            using (var client = new HttpClient())
            {
                // Dòng code gọi API POST để tạo hóa đơn (checkout) từ giỏ hàng trên server
                var res = await client.PostAsync($"{apiOrder}/checkout/{makhach}", null);
                var jsonStr = await res.Content.ReadAsStringAsync();

                dynamic data;
                try
                {
                    data = JsonConvert.DeserializeObject(jsonStr);
                }
                catch
                {
                    TempData["Error"] = $"API trả về lỗi: {jsonStr}";
                    return RedirectToAction("Index");
                }

                if (res.IsSuccessStatusCode)
                {
                    TempData["Success"] = (string)(data?.Message ?? "Đặt hàng thành công!");
                    Session["Cart"] = null;
                    return RedirectToAction("Index", "Order");
                }

                TempData["Error"] = (string)(data?.Message ?? "Đặt hàng thất bại!");
                return RedirectToAction("Index");
            }
        }
    }
}