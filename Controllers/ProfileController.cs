using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MVC.ProfileControllers;

public class ProfileController : Controller
{
    public IActionResult Index()
    {
        ProfileModel profile = new ProfileModel(){
        Name = "Angel Nicole Sanglay Camara",
        School = "Polytechnic University of the Philippines - Sta. Mesa, Manila",
        Program = "Bachelor of Science in Computer Science",
        Address = "Quezon City"
        
        };

        return View(profile);
    }

     [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new MVC_Project.Models.ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

public class ProfileModel
{
    public string Name { get; set; } = string.Empty;
    public string School { get; set; } = string.Empty;
    public string Program { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string[] Skills { get; set; } = Array.Empty<string>();
}