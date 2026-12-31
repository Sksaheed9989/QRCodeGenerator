 
using QRCoder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCQRCodeGenerator.Models;
using static QRCoder.PayloadGenerator;

namespace MVCQRCodeGenerator.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            return View(new QRCodeModel());
        }
        [HttpPost]
        public ActionResult Index(QRCodeModel obj)
        {
            Payload payload = new Url(obj.QrCodeText);
            QRCodeGenerator codeGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = codeGenerator.CreateQrCode(payload);
            QRCoder.PngByteQRCode pngByte = new PngByteQRCode(qrCodeData);
            var qrByte = pngByte.GetGraphic(20);
            string base64 = Convert.ToBase64String(qrByte);
            obj.QrImageUrl = "data:png/image;base64," + base64;
            return View("Index", obj);
        }
    }
}