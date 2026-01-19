using Microsoft.AspNetCore.Mvc;
using TaskOrg.Data;
using TaskOrg.Models;

namespace TaskOrg.Controllers;

public class DiaryEntriesController : Controller

{
    private readonly AppDbContext _db;

    public DiaryEntriesController(AppDbContext db)
    {
        _db = db;
    }


    public IActionResult Index()
    {
        List<DiaryEntry> objDiaryEntryList = _db.Diaries.ToList();
        return View(objDiaryEntryList);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(DiaryEntry diaryEntry)
    {
        if (diaryEntry != null && diaryEntry.Title.Length < 3)
        {
            ModelState.AddModelError("Title", "Title is too short");
        }

        if (ModelState.IsValid)
        {
            diaryEntry.Created = DateTime.UtcNow;
            _db.Diaries.Add(diaryEntry);
            _db.SaveChanges();
            return RedirectToAction("Index");

        }

        return View(diaryEntry);

    }

    [HttpGet]
    public IActionResult Edit(int? id)
    {
        if (id == null || id == 0)
        {
            return NotFound();
        }

        DiaryEntry? objDiaryEntry = _db.Diaries.Find(id);

        if (objDiaryEntry == null)
        {
            return NotFound();
        }

        return View(objDiaryEntry);
    }


    [HttpPost]
    public IActionResult Edit(DiaryEntry diaryEntry)
    {
        if (diaryEntry != null && diaryEntry.Title.Length < 3)
        {
            ModelState.AddModelError("Title", "Title is too short");
        }

        if (ModelState.IsValid)
        {
            diaryEntry.Created = DateTime.UtcNow;
            _db.Diaries.Update(diaryEntry);
            _db.SaveChanges();
            return RedirectToAction("Index");

        }

        return View(diaryEntry);

    }

    [HttpGet]
    public IActionResult Delete(int? id)
    {
        if (id == null || id == 0)
        {
            return NotFound();
        }

        DiaryEntry? objDiaryEntry = _db.Diaries.Find(id);

        if (objDiaryEntry == null)
        {
            return NotFound();
        }

        return View(objDiaryEntry);
    }




    [HttpPost]
    public IActionResult Delete(DiaryEntry diaryEntry)
    {
    


            _db.Diaries.Remove(diaryEntry);
            _db.SaveChanges();
            return RedirectToAction("Index");
            
    }
}