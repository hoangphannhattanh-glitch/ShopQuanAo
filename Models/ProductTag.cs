using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace ShopQuanAo.Models
{
    [Table("product_tag")]
    public class ProductTag
    {
        [Column("product_id")]
        public int ProductId { get; set; }

        [Column("tag_id")]
        public int TagId { get; set; }

        // --- Navigation Properties ---
        public virtual Product Product { get; set; }
        public virtual Tag Tag { get; set; }
    }
}