using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShopQuanAo.Models
{
    public class CategoryViewModel
    {
        public Category Category { get; set; }

        // Để upload ảnh
        public HttpPostedFileBase ImageFile { get; set; }
    }
}