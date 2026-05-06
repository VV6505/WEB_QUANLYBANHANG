using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace web_QUANLYBANHANG_ADMIN.Models
{
	public class PARTY
    {
        public int PARTY_ID { get; set; }
        public string TYPE_OF_PARTY { get; set; }
        public int DEPARTMENT_ID { get; set; }
        public string USERNAME { get; set; }
        public string PASSWORD { get; set; }
        public string USERNAME_H { get; set; }
        public string PASSWORD_H { get; set; }
    }
}