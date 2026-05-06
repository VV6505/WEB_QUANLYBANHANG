using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using Newtonsoft.Json;
using web_QUANLYBANHANG_MVC01.Models;

namespace web_QUANLYBANHANG_MVC01.Controllers
{
    public class SANPHAMController : Controller
    {
        // Dòng code định nghĩa URL cơ sở của API SANPHAM
        private readonly string apiUrl = "https://localhost:7093/api/SANPHAM";

        // -------------------------
        // HIỂN THỊ DANH SÁCH SẢN PHẨM
        // -------------------------
        public async Task<ActionResult> Index()
        {
            List<SANPHAM> dsSANPHAM = new List<SANPHAM>();
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    // Dòng code gọi API GET để lấy toàn bộ danh sách sản phẩm
                    HttpResponseMessage res = await client.GetAsync(apiUrl);
                    if (res.IsSuccessStatusCode)
                    {
                        string data = await res.Content.ReadAsStringAsync();
                        dsSANPHAM = JsonConvert.DeserializeObject<List<SANPHAM>>(data);
                    }
                    else
                    {
                        ViewBag.Error = "Không thể lấy danh sách sản phẩm từ API.";
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "Lỗi kết nối API: " + ex.Message;
                }
            }
            return View(dsSANPHAM);
        }

        // -------------------------
        // XEM CHI TIẾT SẢN PHẨM
        // -------------------------
        public async Task<ActionResult> Details(int id)
        {
            SANPHAM sp = null;
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    // Dòng code gọi API GET để lấy thông tin chi tiết một sản phẩm theo ID
                    HttpResponseMessage res = await client.GetAsync($"{apiUrl}/{id}");
                    if (res.IsSuccessStatusCode)
                    {
                        string data = await res.Content.ReadAsStringAsync();
                        sp = JsonConvert.DeserializeObject<SANPHAM>(data);
                    }
                    else
                    {
                        ViewBag.Error = "Không tìm thấy sản phẩm.";
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "Lỗi tải dữ liệu: " + ex.Message;
                }
            }
            return View(sp);
        }

        // -------------------------
        // NÚT THÊM VÀO GIỎ
        // (chuyển hướng sang CartController để xử lý)
        // -------------------------
        public ActionResult AddToCart(int id, int soLuong = 1)
        {
            // ✅ Kiểm tra đăng nhập
            if (Session["Username"] == null)
            {
                TempData["Error"] = "Bạn cần đăng nhập để thêm sản phẩm vào giỏ.";
                return RedirectToAction("Index", "Login");
            }

            if (soLuong < 1)
            {
                soLuong = 1;
            }

            // ✅ Gọi sang CartController để xử lý logic thêm
            return RedirectToAction("ThemVaoGio", "Cart", new { id = id, soLuong = soLuong });
        }
    }
}