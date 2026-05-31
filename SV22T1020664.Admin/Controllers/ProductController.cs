using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020664.BusinessLayers;
using SV22T1020664.Models.Catalog;
using SV22T1020664.Models.Common;
using System.IO;
using System.Text;
namespace SV22T1020664.Admin.Controllers
{
    [Authorize(Roles = $"{WebUserRoles.Administrator},{WebUserRoles.DataManager}")]
    public class ProductController : Controller
    {
        public const string SEARCH_PRODUCT = "SearchProduct";

        /// <summary>
        /// Trang quản lý mặt hàng
        /// </summary>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<ProductSearchInput>(SEARCH_PRODUCT);

            if (input == null)
            {
                input = new ProductSearchInput()
                {
                    Page = 1,
                    PageSize = ApplicationContext.PageSize,
                    SearchValue = "",
                    CategoryID = 0,
                    SupplierID = 0,
                    MinPrice = null,
                    MaxPrice = null
                };
            }

            return View(input);
        }

        /// <summary>
        /// Tìm kiếm + phân trang
        /// </summary>
        public async Task<IActionResult> Search(ProductSearchInput input)
        {
            var result = await CatalogDataService.ListProductsAsync(input);

            ApplicationContext.SetSessionData(SEARCH_PRODUCT, input);

            return View(result);
        }

        // Product/Create
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung mặt hàng";

            var model = new Product()
            {
                ProductID = 0,
                IsSelling = true
            };

            return View("Edit", model);
        }


        // Product/Edit/{id}
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật mặt hàng";

            var model = await CatalogDataService.GetProductAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveData(Product data, IFormFile? uploadPhoto)
        {
            ViewBag.Title = data.ProductID == 0 ? "Bổ sung mặt hàng" : "Cập nhật mặt hàng";

            if (string.IsNullOrWhiteSpace(data.ProductName))
                ModelState.AddModelError(nameof(data.ProductName), "Tên mặt hàng không được bỏ trống");

            if (data.Price <= 0)
                ModelState.AddModelError(nameof(data.Price), "Giá phải > 0");

            if (!ModelState.IsValid)
                return View("Edit", data);

            // Upload ảnh
            if (uploadPhoto != null)
            {
                data.Photo = await SaveProductImageToAdminAndShopAsync(uploadPhoto);
            }

            if (string.IsNullOrEmpty(data.Photo))
                data.Photo = "nophoto.png";

            if (data.ProductID == 0)
            {
                await CatalogDataService.AddProductAsync(data);
                PaginationSearchInput input = new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = ApplicationContext.PageSize,
                    SearchValue = data.ProductName
                };
                ApplicationContext.SetSessionData(SEARCH_PRODUCT, input);
            }
            else
                await CatalogDataService.UpdateProductAsync(data);

            return RedirectToAction("Index");
        }

        // Product/Delete/{id}
        public async Task<IActionResult> Delete(int id)
        {
            // Nếu là POST → thực hiện xóa
            if (Request.Method == "POST")
            {
                await CatalogDataService.DeleteProductAsync(id);
                return RedirectToAction("Index");
            }

            // Nếu là GET → hiển thị xác nhận xóa
            var model = await CatalogDataService.GetProductAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            // Kiểm tra có được phép xóa không
            bool allowDelete = !(await CatalogDataService.IsUsedProductAsync(id));
            ViewBag.AllowDelete = allowDelete;

            return View(model);
        }

        public IActionResult CreateAttribute(int id)
        {
            var model = new ProductAttribute() { ProductID = id, AttributeID = 0 };
            return View("EditAttribute", model);
        }

        public async Task<IActionResult> EditAttribute(int id, long attributeId)
        {
            var model = await CatalogDataService.GetAttributeAsync(attributeId);
            if (model == null) return RedirectToAction("Edit", new { id = id });
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveAttribute(ProductAttribute data)
        {
            if (string.IsNullOrWhiteSpace(data.AttributeName))
                ModelState.AddModelError(nameof(data.AttributeName), "Vui lòng nhập tên thuộc tính");
            if (string.IsNullOrWhiteSpace(data.AttributeValue))
                ModelState.AddModelError(nameof(data.AttributeValue), "Vui lòng nhập giá trị");

            if (!ModelState.IsValid)
                return View("EditAttribute", data);

            if (data.AttributeID == 0)
                await CatalogDataService.AddAttributeAsync(data);
            else
                await CatalogDataService.UpdateAttributeAsync(data);

            return RedirectToAction("Edit", new { id = data.ProductID });
        }

        public async Task<IActionResult> DeleteAttribute(int id, long attributeId)
        {
            await CatalogDataService.DeleteAttributeAsync(attributeId);
            return RedirectToAction("Edit", new { id = id });
        }

        public IActionResult CreatePhoto(int id)
        {
            var model = new ProductPhoto() { ProductID = id, PhotoID = 0, IsHidden = false };
            return View("EditPhoto", model);
        }

        public async Task<IActionResult> EditPhoto(int id, long photoId)
        {
            var model = await CatalogDataService.GetPhotoAsync(photoId);
            if (model == null) return RedirectToAction("Edit", new { id = id });
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SavePhoto(ProductPhoto data, IFormFile? uploadPhoto)
        {
            if (string.IsNullOrWhiteSpace(data.Description)) data.Description = "";

            // Xử lý upload ảnh
            if (uploadPhoto != null)
            {
                data.Photo = await SaveProductImageToAdminAndShopAsync(uploadPhoto);
            }
            if (string.IsNullOrEmpty(data.Photo))
                ModelState.AddModelError(nameof(data.Photo), "Vui lòng chọn ảnh");

            if (!ModelState.IsValid) return View("EditPhoto", data);

            if (data.PhotoID == 0)
                await CatalogDataService.AddPhotoAsync(data);
            else
                await CatalogDataService.UpdatePhotoAsync(data);

            return RedirectToAction("Edit", new { id = data.ProductID });
        }

        public async Task<IActionResult> DeletePhoto(int id, long photoId)
        {
            await CatalogDataService.DeletePhotoAsync(photoId);
            return RedirectToAction("Edit", new { id = id });
        }
        private async Task<string> SaveProductImageToAdminAndShopAsync(IFormFile uploadPhoto)
        {
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(uploadPhoto.FileName)}";

            // Lưu ảnh vào thư mục của Admin
            var adminFolder = Path.Combine(ApplicationContext.WWWRootPath, "images", "products");
            if (!Directory.Exists(adminFolder))
                Directory.CreateDirectory(adminFolder);

            var adminPath = Path.Combine(adminFolder, fileName);

            using (var stream = new FileStream(adminPath, FileMode.Create))
            {
                await uploadPhoto.CopyToAsync(stream);
            }

            // Đồng bộ ảnh sang thư mục của Shop
            var solutionRoot = Directory.GetParent(ApplicationContext.WWWRootPath)?.Parent?.FullName;
            if (!string.IsNullOrWhiteSpace(solutionRoot))
            {
                var shopFolder = Path.Combine(solutionRoot, "SV22T1020664.Shop", "wwwroot", "images", "products");

                if (!Directory.Exists(shopFolder))
                    Directory.CreateDirectory(shopFolder);

                var shopPath = Path.Combine(shopFolder, fileName);
                System.IO.File.Copy(adminPath, shopPath, true);
            }

            return fileName;
        }
        // ==================== EXPORT CSV ====================
        [HttpPost]
        public async Task<IActionResult> ExportCSV(ProductSearchInput input)
        {
            var pagedResult = await CatalogDataService.ListProductsAsync(input);
            var data = pagedResult.DataItems;

            var builder = new System.Text.StringBuilder();
            builder.AppendLine("Mã SP,Tên sản phẩm,Danh mục,Nhà cung cấp,Đơn vị,Giá,Đang bán");

            foreach (var item in data)
            {
                builder.AppendLine($"{item.ProductID},{item.ProductName},{item.CategoryName ?? ""},{item.SupplierName ?? ""},{item.Unit ?? ""},{item.Price},{item.IsSelling}");
            }

            return File(System.Text.Encoding.UTF8.GetBytes(builder.ToString()),
                        "text/csv",
                        $"SanPham_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }
        // ==================== EXPORT PDF (Font tiếng Việt - ĐÃ SỬA HOÀN CHỈNH) ====================
        [HttpPost]
        public async Task<IActionResult> ExportPDF(ProductSearchInput input)
        {
            var pagedResult = await CatalogDataService.ListProductsAsync(input);
            var data = pagedResult.DataItems;

            using var memoryStream = new MemoryStream();
            var writer = new iText.Kernel.Pdf.PdfWriter(memoryStream);
            var pdf = new iText.Kernel.Pdf.PdfDocument(writer);
            var document = new iText.Layout.Document(pdf);

            // Font Helvetica - cách ổn định nhất hiện tại
            var font = iText.Kernel.Font.PdfFontFactory.CreateFont(
                iText.IO.Font.Constants.StandardFonts.HELVETICA);

            // Tiêu đề
            document.Add(new iText.Layout.Element.Paragraph("DANH SÁCH SẢN PHẨM")
                .SetFont(font)
                .SetFontSize(20)
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));

            document.Add(new iText.Layout.Element.Paragraph($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}")
                .SetFont(font)
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.RIGHT));

            // Bảng
            var table = new iText.Layout.Element.Table(7);
            table.SetWidth(iText.Layout.Properties.UnitValue.CreatePercentValue(100));

            string[] headers = { "Mã", "Tên sản phẩm", "Danh mục", "Nhà cung cấp", "Đơn vị", "Giá", "Trạng thái" };
            foreach (var header in headers)
            {
                var cell = new iText.Layout.Element.Cell()
                    .Add(new iText.Layout.Element.Paragraph(header).SetFont(font));
                table.AddHeaderCell(cell);
            }

            // Dữ liệu
            foreach (var item in data)
            {
                table.AddCell(new iText.Layout.Element.Paragraph(item.ProductID.ToString()).SetFont(font));
                table.AddCell(new iText.Layout.Element.Paragraph(item.ProductName ?? "").SetFont(font));
                table.AddCell(new iText.Layout.Element.Paragraph(item.CategoryName ?? "").SetFont(font));
                table.AddCell(new iText.Layout.Element.Paragraph(item.SupplierName ?? "").SetFont(font));
                table.AddCell(new iText.Layout.Element.Paragraph(item.Unit ?? "").SetFont(font));
                table.AddCell(new iText.Layout.Element.Paragraph(item.Price.ToString("#,##0")).SetFont(font));
                table.AddCell(new iText.Layout.Element.Paragraph(item.IsSelling ? "Đang bán" : "Ngừng bán").SetFont(font));
            }

            document.Add(table);
            document.Close();

            return File(memoryStream.ToArray(), "application/pdf", $"SanPham_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
        }

    }
}
