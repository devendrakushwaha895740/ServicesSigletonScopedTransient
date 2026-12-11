using Microsoft.AspNetCore.Mvc;
using ServicesSigletonScopedTransient.Services;

namespace ServicesSigletonScopedTransient.Controllers;

public record FormInputModel(string? Name, string? Note);

[Route("[controller]")]
public class LifeTimeViewController : Controller
{
    private readonly IMyServices _services1;
    private readonly IMyServices _services2;

    public LifeTimeViewController(IMyServices services1, IMyServices services2)
    {
        _services1 = services1;
        _services2 = services2;
    }

    [HttpGet("form")]
    public IActionResult Form()
    {
        return View(new FormInputModel("", ""));
    }

    [HttpPost("form")]
    public IActionResult Form([FromForm] FormInputModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
        {
            ModelState.AddModelError(nameof(model.Name), "Name zaroori hai");
            return View(model);
        }

        ViewBag.SubmittedMessage = $"Received from {model.Name} (Note: {model.Note ?? "None"})";
        ViewBag.Service1Id = _services1.GetInstanceID();
        ViewBag.Service2Id = _services2.GetInstanceID();

        return View(model);
    }
}