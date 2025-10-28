using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using web_QUANLYBANHANG_MVC01.Models;
using System.Text;
using System.IO;

namespace web_QUANLYBANHANG_MVC01.Controllers
{
    public class SANPHAMController : Controller
    {
        private readonly string apiUrl = "https://localhost:7093/api/SANPHAM";

        // Hàm kiểm tra quyền Admin
        private bool IsAdmin()
        {
            // Trả về true nếu Session["Type"] tồn tại và có giá trị là "ADMIN"
            return Session["Type"] != null && Session["Type"].ToString() == "ADMIN";
        }

        // Hàm kiểm tra Đã Đăng Nhập (Redirect về Login nếu chưa đăng nhập)
        private ActionResult CheckAuthentication()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            return null;
        }

        // -------------------------
        // HIỂN THỊ DANH SÁCH SẢN PHẨM (Mọi người đã đăng nhập được xem)
        // -------------------------
        public async Task<ActionResult> Index()
        {
            // BẮT BUỘC ĐĂNG NHẬP
            var authResult = CheckAuthentication();
            if (authResult != null) return authResult;

            List<SANPHAM> dsSANPHAM = new List<SANPHAM>();
            using (HttpClient client = new HttpClient())
            {
                try
                {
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
            // Truyền trạng thái quyền để View ẩn/hiện các nút Thêm/Sửa/Xóa
            ViewBag.IsAdmin = IsAdmin();
            return View(dsSANPHAM);
        }

        // -------------------------
        // XEM CHI TIẾT SẢN PHẨM (Mọi người đã đăng nhập được xem)
        // -------------------------
        public async Task<ActionResult> Details(int id)
        {
            var authResult = CheckAuthentication();
            if (authResult != null) return authResult;

            SANPHAM sp = null;
            using (HttpClient client = new HttpClient())
            {
                try
                {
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
        // FORM THÊM MỚI (CHỈ ADMIN)
        // -------------------------
        public ActionResult Add()
        {
            var authResult = CheckAuthentication();
            if (authResult != null) return authResult;

            // KIỂM TRA QUYỀN: KHÔNG PHẢI ADMIN -> Chuyển hướng
            if (!IsAdmin())
            {
                TempData["Error"] = "Bạn không có quyền thêm sản phẩm.";
                return RedirectToAction("Index");
            }
            return View();
        }

        // -------------------------
        // XỬ LÝ THÊM MỚI (CHỈ ADMIN)
        // -------------------------
        [HttpPost]
        public async Task<ActionResult> DoAdd(string TENSANPHAM, decimal DONGIA, int SOLUONG, string MOTA, HttpPostedFileBase HINHANH)
        {
            var authResult = CheckAuthentication();
            if (authResult != null) return authResult;

            if (!IsAdmin())
            {
                TempData["Error"] = "Bạn không có quyền thực hiện thao tác này.";
                return RedirectToAction("Index");
            }

            try
            {
                var sp = new SANPHAM
                {
                    TENSANPHAM = TENSANPHAM,
                    DONGIA = DONGIA,
                    SOLUONG = SOLUONG,
                    MOTA = MOTA
                };
                if (HINHANH != null && HINHANH.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(HINHANH.FileName);
                    string path = Server.MapPath("~/HINH/" + fileName);
                    HINHANH.SaveAs(path);
                    sp.HINHANH = fileName;
                }
                else
                {
                    sp.HINHANH = "noimage.png";
                }
                using (HttpClient client = new HttpClient())
                {
                    var json = JsonConvert.SerializeObject(sp);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage res = await client.PostAsync(apiUrl, content);
                    if (res.IsSuccessStatusCode)
                    {
                        TempData["Success"] = "Thêm sản phẩm thành công!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ViewBag.Error = "Không thể thêm sản phẩm. Mã lỗi: " + res.StatusCode;
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Lỗi thêm sản phẩm: " + ex.Message;
            }
            return View("Add");
        }

        // -------------------------
        // FORM CHỈNH SỬA (CHỈ ADMIN)
        // -------------------------
        public async Task<ActionResult> Edit(int id)
        {
            var authResult = CheckAuthentication();
            if (authResult != null) return authResult;

            if (!IsAdmin())
            {
                TempData["Error"] = "Bạn không có quyền chỉnh sửa sản phẩm.";
                return RedirectToAction("Index");
            }

            SANPHAM sp = null;
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage res = await client.GetAsync($"{apiUrl}/{id}");
                    if (res.IsSuccessStatusCode)
                    {
                        string data = await res.Content.ReadAsStringAsync();
                        sp = JsonConvert.DeserializeObject<SANPHAM>(data);
                    }
                    else
                    {
                        ViewBag.Error = "Không thể tải dữ liệu sản phẩm.";
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Error = "Lỗi khi tải sản phẩm: " + ex.Message;
                }
            }
            return View(sp);
        }

        // -------------------------
        // XỬ LÝ CHỈNH SỬA (CHỈ ADMIN)
        // -------------------------
        [HttpPost]
        public async Task<ActionResult> DoEdit(int MASANPHAM, string TENSANPHAM, decimal DONGIA, int SOLUONG, string MOTA, HttpPostedFileBase HINHANH)
        {
            var authResult = CheckAuthentication();
            if (authResult != null) return authResult;

            if (!IsAdmin())
            {
                TempData["Error"] = "Bạn không có quyền thực hiện thao tác này.";
                return RedirectToAction("Index");
            }

            try
            {
                SANPHAM sp = null;
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage res = await client.GetAsync($"{apiUrl}/{MASANPHAM}");
                    if (res.IsSuccessStatusCode)
                    {
                        string data = await res.Content.ReadAsStringAsync();
                        sp = JsonConvert.DeserializeObject<SANPHAM>(data);
                    }
                }
                if (sp == null)
                {
                    ViewBag.Error = "Không tìm thấy sản phẩm cần chỉnh sửa.";
                    return RedirectToAction("Index");
                }

                sp.TENSANPHAM = TENSANPHAM;
                sp.DONGIA = DONGIA;
                sp.SOLUONG = SOLUONG;
                sp.MOTA = MOTA;

                if (HINHANH != null && HINHANH.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(HINHANH.FileName);
                    string path = Server.MapPath("~/HINH/" + fileName);
                    HINHANH.SaveAs(path);
                    sp.HINHANH = fileName;
                }

                using (HttpClient client = new HttpClient())
                {
                    var json = JsonConvert.SerializeObject(sp);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    HttpResponseMessage res = await client.PutAsync($"{apiUrl}/{MASANPHAM}", content);
                    if (res.IsSuccessStatusCode)
                    {
                        TempData["Success"] = "Cập nhật sản phẩm thành công!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ViewBag.Error = "Không thể cập nhật sản phẩm. Mã lỗi: " + res.StatusCode;
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Lỗi cập nhật sản phẩm: " + ex.Message;
            }
            return View("Edit");
        }

        // -------------------------
        // XÓA SẢN PHẨM (CHỈ ADMIN)
        // -------------------------
        public async Task<ActionResult> Delete(int id)
        {
            var authResult = CheckAuthentication();
            if (authResult != null) return authResult;

            if (!IsAdmin())
            {
                TempData["Error"] = "Bạn không có quyền xóa sản phẩm.";
                return RedirectToAction("Index");
            }

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage res = await client.DeleteAsync($"{apiUrl}/{id}");
                    if (res.IsSuccessStatusCode)
                    {
                        TempData["Success"] = "Xóa sản phẩm thành công!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ViewBag.Error = "Không thể xóa sản phẩm. Mã lỗi: " + res.StatusCode;
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Lỗi khi xóa sản phẩm: " + ex.Message;
            }
            return RedirectToAction("Index");
        }
    }
}