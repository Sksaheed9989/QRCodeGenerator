using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVCQRCodeGenerator.Models
{
    public class QRCodeModel
    {
        public string QrCodeText { get; set; }
        public string QrImageUrl { get; set; }
    }
}