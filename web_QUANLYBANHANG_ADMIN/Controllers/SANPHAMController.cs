using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using web_QUANLYBANHANG_ADMIN.Models;

namespace web_QUANLYBANHANG_ADMIN.Controllers
{
    public class SANPHAMController : Controller
    {
        // Dòng code định nghĩa URL cơ sở của API SANPHAM
        private readonly string apiUrl = "https://localhost:7093/api/SANPHAM";

        // GET: SANPHAM - Hiển thị danh sách
        public async Task<ActionResult> Index()
        {
            List<SANPHAM> list = new List<SANPHAM>();
            try
            {
                using (var client = new HttpClient())
                {
                    // Dòng code gọi API GET để lấy toàn bộ danh sách sản phẩm
                    var res = await client.GetAsync(apiUrl);
                    if (res.IsSuccessStatusCode)
                    {
                        var json = await res.Content.ReadAsStringAsync();
                        list = JsonConvert.DeserializeObject<List<SANPHAM>>(json);
                    }
                    else
                    {
                        TempData["Error"] = "Không thể tải danh sách sản phẩm từ API.";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi kết nối API: " + ex.Message;
            }
            return View(list);
        }

        // GET: SANPHAM/Details/5 - Xem chi tiết
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            try
            {
                using (var client = new HttpClient())
                {
                    // Dòng code gọi API GET để lấy thông tin chi tiết một sản phẩm theo ID
                    var res = await client.GetAsync($"{apiUrl}/{id}");
                    if (res.IsSuccessStatusCode)
                    {
                        var json = await res.Content.ReadAsStringAsync();
                        var sp = JsonConvert.DeserializeObject<SANPHAM>(json);
                        if (sp == null) return HttpNotFound();
                        return View(sp);
                    }
                    TempData["Error"] = "Không tìm thấy sản phẩm.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        // GET: SANPHAM/Create - Form thêm mới
        [HttpGet]
        public ActionResult Create()
        {
            return View(new SANPHAM());
        }

        // POST: SANPHAM/Create - Xử lý thêm mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(SANPHAM sp, HttpPostedFileBase HINHANH)
        {
            if (!ModelState.IsValid) return View(sp);

            try
            {
                // ... (xử lý lưu file) ...
                if (HINHANH != null && HINHANH.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(HINHANH.FileName);
                    var folder = Server.MapPath("~/HINH/");
                    if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                    var path = Path.Combine(folder, fileName);
                    HINHANH.SaveAs(path);
                    sp.HINHANH = fileName;
                }
                else
                {
                    sp.HINHANH = "noimage.png";
                }

                using (var client = new HttpClient())
                {
                    var json = JsonConvert.SerializeObject(sp);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    // Dòng code gọi API POST để thêm mới sản phẩm
                    var res = await client.PostAsync(apiUrl, content);
                    if (res.IsSuccessStatusCode)
                    {
                        TempData["Success"] = "Thêm sản phẩm thành công.";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        TempData["Error"] = $"API trả lỗi: {res.StatusCode}";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi thêm sản phẩm: " + ex.Message;
            }

            return View(sp);
        }

        // GET: SANPHAM/Edit/5 - Form chỉnh sửa
        [HttpGet]
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            try
            {
                using (var client = new HttpClient())
                {
                    // Dòng code gọi API GET để tải dữ liệu sản phẩm cần chỉnh sửa
                    var res = await client.GetAsync($"{apiUrl}/{id}");
                    if (res.IsSuccessStatusCode)
                    {
                        var json = await res.Content.ReadAsStringAsync();
                        var sp = JsonConvert.DeserializeObject<SANPHAM>(json);
                        if (sp == null) return HttpNotFound();
                        return View(sp);
                    }
                    TempData["Error"] = "Không thể tải dữ liệu sản phẩm.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        // POST: SANPHAM/Edit/5 - Xử lý chỉnh sửa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(SANPHAM sp, HttpPostedFileBase HINHANH)
        {
            if (!ModelState.IsValid) return View(sp);

            try
            {
                // lấy hiện tại rồi cập nhật đường dẫn ảnh nếu có file mới
                using (var client = new HttpClient())
                {
                    // Dòng code gọi API GET để lấy sản phẩm gốc (trước khi cập nhật)
                    var getRes = await client.GetAsync($"{apiUrl}/{sp.MASANPHAM}");
                    if (getRes.IsSuccessStatusCode)
                    {
                        var curJson = await getRes.Content.ReadAsStringAsync();
                        var cur = JsonConvert.DeserializeObject<SANPHAM>(curJson);
                        if (cur == null) { TempData["Error"] = "Không tìm thấy sản phẩm gốc."; return RedirectToAction("Index"); }

                        if (HINHANH != null && HINHANH.ContentLength > 0)
                        {
                            var fileName = Path.GetFileName(HINHANH.FileName);
                            var folder = Server.MapPath("~/HINH/");
                            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                            var path = Path.Combine(folder, fileName);
                            HINHANH.SaveAs(path);
                            sp.HINHANH = fileName;
                        }
                        else
                        {
                            // nếu không upload ảnh mới, giữ lại tên ảnh cũ
                            sp.HINHANH = cur.HINHANH ?? "noimage.png";
                        }

                        var json = JsonConvert.SerializeObject(sp);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        // Dòng code gọi API PUT để cập nhật thông tin sản phẩm
                        var putRes = await client.PutAsync($"{apiUrl}/{sp.MASANPHAM}", content);
                        if (putRes.IsSuccessStatusCode)
                        {
                            TempData["Success"] = "Cập nhật sản phẩm thành công.";
                            return RedirectToAction("Index");
                        }
                        else
                        {
                            TempData["Error"] = $"API cập nhật lỗi: {putRes.StatusCode}";
                        }
                    }
                    else
                    {
                        TempData["Error"] = "Không thể tải sản phẩm gốc.";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi cập nhật: " + ex.Message;
            }

            return View(sp);
        }

        // POST: SANPHAM/Delete/5 - Xử lý xóa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    // Dòng code gọi API DELETE để xóa sản phẩm
                    var res = await client.DeleteAsync($"{apiUrl}/{id}");
                    if (res.IsSuccessStatusCode)
                    {
                        TempData["Success"] = "Đã xóa sản phẩm.";
                    }
                    else
                    {
                        TempData["Error"] = "Xóa thất bại: " + res.StatusCode;
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi xóa: " + ex.Message;
            }
            return RedirectToAction("Index");
        }
    }
}