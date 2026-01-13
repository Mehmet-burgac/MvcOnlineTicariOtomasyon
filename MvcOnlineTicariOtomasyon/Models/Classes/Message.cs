using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MvcOnlineTicariOtomasyon.Models.Classes
{
    public class Message
    {
        [Key]
        public int MessageId { get; set; }

        // Gönderen
        [ForeignKey("Sender")]
        public int SenderId { get; set; }

        // Alan
        [ForeignKey("Receiver")]
        public int ReceiverId { get; set; }

        [Required]
        [StringLength(1000)]
        public string MessageText { get; set; }

        public DateTime SentDate { get; set; } = DateTime.Now;
        public bool IsRead { get; set; } = false;

        // Navigation
        public virtual Admin Sender { get; set; }
        public virtual Admin Receiver { get; set; }
    }
}