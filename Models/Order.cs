using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShopQuanAo.Models
{
    [Table("orders")]
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        public string UserId { get; set; } // ID của người mua (từ Identity)

        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string ShipName { get; set; }
        public string ShipAddress { get; set; }
        public string ShipPhone { get; set; }
        public string Status { get; set; } // Ví dụ: "Đang xử lý", "Đã giao"

        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }
}