using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RevisionFinDeSession.Data;
using RevisionFinDeSession.Models;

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
