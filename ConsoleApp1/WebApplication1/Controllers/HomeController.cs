using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Home";
        ViewData["Name"] = "Ramones, Leisbeth Ann B.";
        ViewData["Profession"] = "Beginner Software Developer";
        ViewData["Introduction"] = "Hello! I'm a beginner IT programming student, currently studying at Lyceum. This is my portfolio, showing what my strenghts and flaws in my writing code and understanding in programming.";
        return View();
    }

    public IActionResult About()
    {
        ViewData["Title"] = "About Me";
        ViewData["AboutMe1"] = "I am passionate in digital art and animation, while also still learning in programming. I create different kind of projects, whether doing it as a hobby or making deadline of a assignment. I'm a 3rd-year BSIT student at Lyceum of Alabang, an aspiring artist and animator, and a learning programmer. Through the studies I have gone through, I have taken an interest to be a game developer, taking a advantage with my ability as a self-taught artist and animator.";
        ViewData["Aboutme2"] = "Being a aspire game developer, starting out small such as visual novel. Once grasping to programing, I'll be able to take into more ambitious projects in the future. In my personal free time, I enjoy drawing, create animations to upload in my platform, playing video games, also learning about programming.";
        return View();
    }

    public IActionResult Skills()
    {
        ViewData["Title"] = "Skills";
        return View();
    }

    public IActionResult Projects()
    {
        ViewData["Title"] = "Projects";

        ViewData["Project1Title"] = "Loan Calculator";
        ViewData["Project1Description"] = "A Windows Forms application that computes loan payments and displays the results.";
        ViewData["Project1Tech"] = "C#, Windows Forms, Visual Studio 2022";

        ViewData["Project2Title"] = "Student Registration";
        ViewData["Project2Description"] = "A Windows Forms application that registers students and displays their records.";
        ViewData["Project2Tech"] = "C#, Windows Forms, Visual Studio 2022";

        ViewData["Project3Title"] = "Main Menu Forms";
        ViewData["Project3Description"] = "A Windows Forms application that combines multiple forms into one main menu.";
        ViewData["Project3Tech"] = "C#, Windows Forms, Visual Studio 2022";
        return View();
    }

    public IActionResult Contact()
    {
        ViewData["Title"] = "Contact";
        ViewData["Email"] = "leisbethramones@gmail.com";
        ViewData["Phone"] = "09171821505";
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}