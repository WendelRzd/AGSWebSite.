using Microsoft.AspNetCore.Mvc;
using Projeto_JS.Models;
using System.Net.Mail;
using System.Text;

public class ContactController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View(new Contact());
    }

    [HttpPost]
    public IActionResult Send(Contact model)
    {
        if (!ModelState.IsValid)
            return View("Index", model);

        var body = new StringBuilder();
        body.AppendLine($"<strong>First Name:</strong> {model.FirstName}<br>");
        body.AppendLine($"<strong>Last Name:</strong> {model.LastName}<br>");
        body.AppendLine($"<strong>Title:</strong> {model.Title}<br>");
        body.AppendLine($"<strong>Company:</strong> {model.Company}<br>");
        body.AppendLine($"<strong>Phone:</strong> {model.Phone}<br>");
        body.AppendLine($"<strong>Email:</strong> {model.Email}<br>");
        body.AppendLine($"<strong>Address 1:</strong> {model.Address1}<br>");
        body.AppendLine($"<strong>Address 2:</strong> {model.Address2}<br>");
        body.AppendLine($"<strong>City:</strong> {model.City}<br>");
        body.AppendLine($"<strong>Location:</strong> {model.Location}<br>");
        body.AppendLine($"<strong>Interests:</strong> {string.Join(", ", model.Interests)}<br>");
        body.AppendLine($"<strong>Comments:</strong><br>{model.Comments}");

        var message = new MailMessage();
        message.To.Add("your@email.com");
        message.Subject = "New Contact Form Submission";
        message.Body = body.ToString();
        message.IsBodyHtml = true;

        message.From = new MailAddress("no-reply@yourdomain.com");

        using (var smtp = new SmtpClient("smtp.yourserver.com"))
        {
            smtp.Port = 587;
            smtp.Credentials = new System.Net.NetworkCredential("yourUser", "yourPassword");
            smtp.EnableSsl = true;

            smtp.Send(message);
        }

        TempData["Success"] = "Thank you! Your message has been sent.";
        return RedirectToAction("Index");
    }
}
