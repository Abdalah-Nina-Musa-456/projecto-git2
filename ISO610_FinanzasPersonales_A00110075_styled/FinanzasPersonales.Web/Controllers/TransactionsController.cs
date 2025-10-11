using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;
using FinanzasPersonales.Web.Models;

namespace FinanzasPersonales.Web.Controllers
{
    public class TransactionsController : Controller
    {
        private readonly AppDbContext db = new AppDbContext();

        public async Task<ActionResult> Index(DateTime? desde, DateTime? hasta, int? categoriaId, string tipo = "todos")
        {
            var q = db.Transactions
                      .Include(t => t.Category)
                      .AsQueryable();

            
            if (desde.HasValue)
                q = q.Where(t => DbFunctions.TruncateTime(t.Date) >= DbFunctions.TruncateTime(desde.Value));

            if (hasta.HasValue)
                q = q.Where(t => DbFunctions.TruncateTime(t.Date) <= DbFunctions.TruncateTime(hasta.Value));

            if (categoriaId.HasValue)
                q = q.Where(t => t.CategoryId == categoriaId.Value);

            if (tipo == "ingresos")
                q = q.Where(t => t.Category.IsIncome);

            if (tipo == "egresos")
                q = q.Where(t => !t.Category.IsIncome);

            
            var lista = await q.ToListAsync();

            lista = lista
                .OrderByDescending(t => t.Date)
                .ThenByDescending(t => t.Id)
                .ToList();

            var ingresos = lista.Where(t => t.Category.IsIncome).Sum(t => (decimal?)t.Amount) ?? 0m;
            var egresos = lista.Where(t => !t.Category.IsIncome).Sum(t => (decimal?)t.Amount) ?? 0m;

            ViewBag.Ingresos = ingresos;
            ViewBag.Egresos = egresos;
            ViewBag.Balance = ingresos - egresos;

            ViewBag.CategoriaId = new SelectList(
                await db.Categories.OrderBy(c => c.Name).ToListAsync(),
                "Id", "Name", categoriaId
            );

            return View(lista);
        }

        public async Task<ActionResult> Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var entity = await db.Transactions.Include(t => t.Category).FirstOrDefaultAsync(t => t.Id == id);
            if (entity == null) return HttpNotFound();
            return View(entity);
        }

        public async Task<ActionResult> Create()
        {
            ViewBag.CategoryId = new SelectList(await db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "Date,Amount,CategoryId,Notes")] Transaction t)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CategoryId = new SelectList(await db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", t.CategoryId);
                return View(t);
            }
            db.Transactions.Add(t);
            await db.SaveChangesAsync();
            TempData["Ok"] = "Movimiento registrado.";
            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var t = await db.Transactions.FindAsync(id);
            if (t == null) return HttpNotFound();
            ViewBag.CategoryId = new SelectList(await db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", t.CategoryId);
            return View(t);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "Id,Date,Amount,CategoryId,Notes")] Transaction t)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CategoryId = new SelectList(await db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", t.CategoryId);
                return View(t);
            }
            db.Entry(t).State = EntityState.Modified;
            await db.SaveChangesAsync();
            TempData["Ok"] = "Movimiento actualizado.";
            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var t = await db.Transactions.Include(x => x.Category).FirstOrDefaultAsync(x => x.Id == id);
            if (t == null) return HttpNotFound();
            return View(t);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var t = await db.Transactions.FindAsync(id);
            db.Transactions.Remove(t);
            await db.SaveChangesAsync();
            TempData["Ok"] = "Movimiento eliminado.";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}


