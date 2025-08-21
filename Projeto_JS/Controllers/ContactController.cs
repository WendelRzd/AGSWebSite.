using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Projeto_JS.Repository;
using Projeto_JS.wwwroot.Models;
using System.Net.Mail;
using System.Text;

public class ContactController : Controller
{
    private readonly EmailSettings _emailSettings;
    private readonly IEmailSender _emailSender;


    public ContactController(IOptions<EmailSettings> emailSettings, IEmailSender emailSender)
    {
        _emailSettings = emailSettings.Value;
        _emailSender = emailSender;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var msg = TempData["Success"];
        ViewBag.Message = msg;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Send(Contact model)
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
        body.AppendLine($"<strong>Subject:</strong> {model.Subject}<br>");
        body.AppendLine($"<strong>Comments:</strong><br>{model.Comments}");

        await _emailSender.SendEmailAsync(
    _emailSettings.SenderEmail,                    // Para quem vai o e-mail
    "New Contact Form Submission",                 // Assunto
    body.ToString()                                // Corpo HTML
);

        TempData["Success"] = "Thank you! Your message has been sent.";
        return RedirectToAction("Index");
    }
}
