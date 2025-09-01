using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebCrud.Models;

namespace WebCrud.Controllers
{
    public class ProdutoController : Controller
    {
        private static List<Produto> _produtos = new List<Produto>();
        // GET: ProdutoController
        public async Task<ActionResult> Index()
        {

            return View(_produtos.OrderBy(p=>p.Name));
        }

        public async Task<ActionResult> GetByCategory(string category)
        {

            if (string.IsNullOrEmpty(category))
            {
                return BadRequest("Categoria não informada.");
            }

            var produtos = _produtos
                .Where(p => p.Category == category)
                .OrderBy(p => p.Name)
                .ToList();

            return View(produtos);
        }

        // GET: ProdutoController/Details/5
        public ActionResult Details(Guid id)
        {
            var existe = _produtos.Any(p => p.ProdutoId == id);

            if (!existe)
            {
                return NotFound();
            }
            var produtoExistente = _produtos.FirstOrDefault(p => p.ProdutoId == id);

            return View(produtoExistente);
        }

        // GET: ProdutoController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProdutoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Produto produto)
        {
            try
            {
                var existe = _produtos.Any(p => p.ProdutoId == produto.ProdutoId);

                if (!existe)
                {
                    _produtos.Add(produto);

                    return RedirectToAction(nameof(Index));
                }
                return NotFound();
            }
            catch
            {
                return View();
            }
        }

        // GET: ProdutoController/Edit/5
        public ActionResult Edit(Guid id)
        {
            var produto = _produtos.FirstOrDefault(p => p.ProdutoId == id);
            return View(produto);
        }

        // POST: ProdutoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Guid id, Produto produto)
        {
            try
            {
                var existe = _produtos.Any(p => p.ProdutoId == id);

                if (!existe)
                {
                    return NotFound();
                }
                var produtoExistente = _produtos.FirstOrDefault(p => p.ProdutoId == id);
                _produtos.Remove(produtoExistente);
                _produtos.Add(produto);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ProdutoController/Delete/5
        public ActionResult Delete(Guid id)
        {
            var produto = _produtos.FirstOrDefault(p => p.ProdutoId == id);
            if(produto != null)
            {
                return View(produto);
            }
            return NotFound();
        }

        // POST: ProdutoController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(Guid id, Produto produto)
        {
            try
            {
                var existe = _produtos.Any(p => p.ProdutoId == id);

                if (!existe)
                {
                    return NotFound();
                }
                var produtoExistente = _produtos.FirstOrDefault(p => p.ProdutoId == id);
                _produtos.Remove(produtoExistente);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
