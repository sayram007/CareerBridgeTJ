using System.Diagnostics;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using CareerBridgeTJ.Models;
using CareerBridgeTJ.Data;
namespace CareerBridgeTJ.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

public HomeController(ApplicationDbContext context)
{
    _context = context;
}
    private List<Job> GetJobs()
{
    return new List<Job>
    {
        new Job
        {
            Name = "Junior C# Developer",
            Company = "Технология ва барномасозӣ",
            Location = "Душанбе",
            Salary = "4 000 – 6 000 сомонӣ",
            Experience = "Бе таҷриба",
            WorkType = "Пурравақт",
            Description = "Кор бо барномаҳо ва лоиҳаҳои C# ва .NET.",
            Requirements = "Дониши асосии C#, фаҳмиши ООП ва хоҳиши омӯзиш.",
            Responsibilities = "Навиштани код, ислоҳи хатогиҳо ва кор бо гурӯҳ."
        },
        new Job
        {
            Name = "C++ Developer",
            Company = "Software Development",
            Location = "Хуҷанд",
            Salary = "5 000 – 8 000 сомонӣ",
            Experience = "Бо таҷриба",
            WorkType = "Пурравақт",
            Description = "Таҳия ва дастгирии барномаҳо бо забони C++.",
            Requirements = "Дониши C++, алгоритмҳо ва сохторҳои маълумот.",
            Responsibilities = "Навиштани код, санҷиш ва беҳтар кардани барномаҳо."
        }
    };
}
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
    public IActionResult Jobs()
    {
        return View();
    }
    public IActionResult AddJob()
    {
        return View();
    }
    [HttpPost]
[ValidateAntiForgeryToken]
public IActionResult AddJob(Job job)
{
    if (!ModelState.IsValid)
    {
        return View(job);
    }

    _context.Jobs.Add(job);
    _context.SaveChanges();

    return RedirectToAction("Jobs");
}
public IActionResult JobDetails(string name)
{
    var job = GetJobs().Find(j => j.Name == name);

    if (job == null)
    {
        return NotFound();
    }

    return View(job);
}
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
