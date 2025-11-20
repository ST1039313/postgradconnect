using AuthDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace AuthDemo.Controllers
{
    public class MessagingController : Controller
    {
        // In-memory storage of messages for demo purposes
        private static List<MessageViewModel> _messages = new List<MessageViewModel>();

        // GET: /Messaging/Index
        public IActionResult Message()
        {
            var model = new MessagingViewModel
            {
                Messages = _messages
            };
            return View(model);
        }

        // POST: /Messaging/Send
        [HttpPost]
        public IActionResult Send(string senderName, string content)
        {
            if (!string.IsNullOrWhiteSpace(content))
            {
                _messages.Add(new MessageViewModel
                {
                    SenderName = senderName,
                    Content = content
                });
            }

            return RedirectToAction("Message");
        }
    }
}

