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
            var myTasks = await _context.MyTasks.Include(p => p.Project).ToListAsync();
            return View(myTasks);
        }

        // GET: Taches/Create
        public async Task<IActionResult> Create()
        {
            var projets = await _context.Projects.ToListAsync();
            ViewBag.ProjectList = new SelectList(projets, "Id", "Name");

            return View();
        }

        // POST: Taches/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MyTask tache)
        {
            ModelState.Remove(nameof(MyTask.Project));

            if (ModelState.IsValid)
            {
                _context.Add(tache);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            var projets = await _context.Projects.ToListAsync();
            ViewBag.ProjectList = new SelectList(projets, "Id", "Name");

            return View(tache);
        }

        private bool TacheExists(int id)
        {
            return _context.MyTasks.Any(e => e.Id == id);
        }

        // TODO: Ajouter une méthode Complete pour marquer une tâche comme complétée et retourner un JsonResult
        public async Task<IActionResult> Complete(MyTask t)
        {

            MyTask tache = await _context.MyTasks.FirstOrDefaultAsync(c => c.Id == t.Id);


            if (tache.CompletionDate == null)
            {
                tache.CompletionDate = DateTime.Now;

                _context.Update(tache);
                await _context.SaveChangesAsync();
            }



            return Json(tache.CompletionDate);
        }

        // TODO: Ajouter une méthode Delete pour supprimer une tâche
        public async Task<IActionResult> Delete(int id)
        {

            MyTask tache = await _context.MyTasks.FirstOrDefaultAsync(c => c.Id == id);

            if (tache == null)
            {
                return NotFound();
            }
            _context.MyTasks.Remove(tache);
            await _context.SaveChangesAsync();


            return Ok();
        }

    }
}
