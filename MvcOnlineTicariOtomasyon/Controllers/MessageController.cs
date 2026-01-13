using System;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;
using MvcOnlineTicariOtomasyon.Models.Classes;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    [Authorize]
    public class MessageController : Controller
    {
        private readonly Context db = new Context();

        // === Kullanıcı listesi (yan panel) ===
        public ActionResult Users()
        {
            var currentUser = (string)Session["KullaniciAdi"];
            var me = db.Admins.FirstOrDefault(x => x.KullaniciAdi == currentUser);

            if (me == null)
                return RedirectToAction("Index", "Login");

            var users = db.Admins
                          .Where(x => x.Adminid != me.Adminid)
                          .OrderBy(x => x.KullaniciAdi)
                          .ToList();

            return View(users);
        }

        // === Sohbet ekranı ===
        public ActionResult Chat(int? userId)
        {
            var currentUser = (string)Session["KullaniciAdi"];
            var me = db.Admins.FirstOrDefault(x => x.KullaniciAdi == currentUser);

            if (me == null)
                return RedirectToAction("Index", "Login");
            if (userId == null) // <-- null kontrolü
                return RedirectToAction("Users");

            // İki kullanıcı arasındaki mesajları getir
            var messages = db.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Where(m => (m.SenderId == me.Adminid && m.ReceiverId == userId)
                         || (m.SenderId == userId && m.ReceiverId == me.Adminid))
                .OrderBy(m => m.SentDate)
                .ToList();

            ViewBag.ChatUser = db.Admins.Find(userId.Value);
            ViewBag.Me = me;

            return View(messages);
        }

        // === Mesaj gönder ===
        [HttpPost]
        public ActionResult Send(int ReceiverId, string MessageText)
        {
            var currentUser = (string)Session["KullaniciAdi"];
            var me = db.Admins.FirstOrDefault(x => x.KullaniciAdi == currentUser);

            if (me == null)
                return RedirectToAction("Index", "Login");

            if (!string.IsNullOrWhiteSpace(MessageText))
            {
                var msg = new Message
                {
                    SenderId = me.Adminid,
                    ReceiverId = ReceiverId,
                    MessageText = MessageText,
                    SentDate = DateTime.Now,
                    IsRead = false
                };

                db.Messages.Add(msg);
                db.SaveChanges();
            }

            return RedirectToAction("Chat", new { userId = ReceiverId });
        }

        // === Okundu işaretleme ===
        public ActionResult MarkAsRead(int id)
        {
            var msg = db.Messages.Find(id);
            if (msg != null)
            {
                msg.IsRead = true;
                db.SaveChanges();
            }

            return RedirectToAction("Chat", new { userId = msg.ReceiverId });
        }

    }
}
