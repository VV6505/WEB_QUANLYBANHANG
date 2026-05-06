using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace web_QUANLYBANHANG_MVC01.Models
{
    public class CartSummaryViewModel
    {
        public int TotalItems { get; set; }
        public decimal TotalAmount { get; set; }
    }
}