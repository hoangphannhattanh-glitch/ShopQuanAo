using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace ShopQuanAo.Models
{
    // ViewModel này dùng cho cả 2 trang: Create và Edit
    public class ProductViewModel
    {
        public Product Product { get; set; }

        // 1. Dùng để nhận file ảnh upload từ form
        [Display(Name = "Hình ảnh sản phẩm")]
        public HttpPostedFileBase ImageFile { get; set; }

        // 2. Dùng để gửi danh sách Category (cho dropdown)
        public IEnumerable<Category> Categories { get; set; }

        // 3. Dùng để gửi danh sách tất cả Tag (cho checkbox)
        public IEnumerable<Tag> AllTags { get; set; }

        // 4. Dùng để nhận các Tag ID đã được chọn
        public List<int> SelectedTagIds { get; set; }
    }
}