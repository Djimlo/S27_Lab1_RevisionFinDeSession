using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using RevisionFinDeSession.Data;
using RevisionFinDeSession.Models;
using System.Reflection.Metadata;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RevisionFinDeSession.Controllers
{
    public class MyTasksController : Controller
    {
        private readonly RevisionFinDeSessionContext _context;

        public MyTasksController(RevisionFinDeSessionContext context)
        {
            _context = context;
        }

        // GET: Taches
        public async Task<IActionResult> Index()
        {
            var myTasks = await _context.MyTasks.ToListAsync();
            return View(myTasks);
        }
        // GET : Complete
      
        [HttpGet]
        public async Task<IActionResult> Complete(int id)
        {
            MyTask? m = await _context.MyTasks.FindAsync(id);
            if (m != null)
            {
                m.CompletionDate = DateTime.Now;
             await   _context.SaveChangesAsync();
                return Json(m.CompletionDate);
            }
            return NotFound("Could not find MyTask with id: " + id);
        }
        //// suppression
        //public async Task<IActionResult> Delete(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var task = await _context.MyTasks
        //        .FirstOrDefaultAsync(m => m.Id == id);
        //    if (task == null)
        //    {
        //        return NotFound();
        //    }
        //    _context.MyTasks.Remove(task);
        //    await _context.SaveChangesAsync();
        //    return Ok();
        //}
        // POST: Projets/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var task = await _context.MyTasks.FindAsync(id);
            if (task != null)
            {
                _context.MyTasks.Remove(task);
                await _context.SaveChangesAsync();
                return Ok();
            }
            return  NotFound();

        }
        // si on nous demandé de faire l'action Détail, voici ce qu'on aurait pu faire:
        //[HttpGet]
        //public async Task<IActionResult> Details(int id)
        //{
        //    MyTask? task = await _context.MyTasks
        //        .Include(t => t.Project)
        //        .FirstOrDefaultAsync(t => t.Id == id);

        //    if (task == null)
        //    {
        //        return NotFound();
        //    }

        //    return PartialView("_Details", task);
        //}

        // 2 eme étape : créer la vue partielle(Views/MyTasks/_Details.cshtml)
        // avec par exemple :
        //@model MyTask

        //<h4>@Model.Name</h4>

        //<p>Commentaires : @Model.Comments</p>

        //<p>Date de complétion : @Model.CompletionDate</p>

        //<p>Projet : @Model.Project?.Name</p>

        // 3 eme étape : AJAX dans Index.cshtml:
        //$(".details").click(function () {
        //    let bouton = $(this);
        //    let id = bouton.attr("taskId");

        //    // AJAX
        //});

        // Appel AJAX
        //    $.get('/MyTasks/Details', { "id": id }, function(result)
        //    {
        //      $("#content").html(result);
        //       let modal = new bootstrap.Modal(document.getElementById("showmodal"));
        //        modal.show();
    //    });

        // GET: Taches/Create
        public IActionResult Create()
        {
           ViewBag.ProjetSelectList  = new SelectList(_context.Projects, "Id", "Name");
            return View();
        }

        // POST: Taches/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MyTask tache)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tache);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.ProjetSelectList = new SelectList(_context.Projects, "Id", "Name");
            return View(tache);
        }

        private bool TacheExists(int id)
        {
            return _context.MyTasks.Any(e => e.Id == id);
        }

        // TODO: Ajouter une méthode Complete pour marquer une tâche comme complétée et retourner un JsonResult
        
        // TODO: Ajouter une méthode Delete pour supprimer une tâche
        
        
    }
}
