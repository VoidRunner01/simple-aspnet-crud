using Microsoft.AspNetCore.Mvc;
using simple_aspnet_crud.Models;
using simple_aspnet_crud.Services.Interfaces;

namespace simple_aspnet_crud.Controllers
{
    public class ProductsController : Controller
    {
       
            private readonly IProductService _productService;

            public ProductsController(IProductService productService)
            {
                _productService = productService;
            }

            // GET: Products
            public async Task<IActionResult> Index()
            {
                try
                {
                    var products = await _productService.GetAllProductsAsync();
                    return View(products);
                }
                catch (Exception ex)
                {
                    // Log error (ex)
                    TempData["ErrorMessage"] = "Error loading products";
                    return View(new List<Product>());
                }
            }

            // GET: Products/Details/5
            public async Task<IActionResult> Details(int? id)
            {
                if (id == null)
                {
                    return NotFound();
                }

                try
                {
                    var product = await _productService.GetProductByIdAsync(id.Value);
                    return View(product);
                }
                catch (KeyNotFoundException)
                {
                    return NotFound();
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error loading product details";
                    return RedirectToAction(nameof(Index));
                }
            }

            // GET: Products/Create
            public IActionResult Create()
            {
                return View();
            }

            // POST: Products/Create
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Create(Product product)
            {
                if (!ModelState.IsValid)
                {
                    return View(product);
                }

                try
                {
                    await _productService.CreateProductAsync(product);
                    TempData["SuccessMessage"] = "Product created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                    return View(product);
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error creating product";
                    return View(product);
                }
            }

            // GET: Products/Edit/5
            public async Task<IActionResult> Edit(int? id)
            {
                if (id == null)
                {
                    return NotFound();
                }

                try
                {
                    var product = await _productService.GetProductByIdAsync(id.Value);
                    return View(product);
                }
                catch (KeyNotFoundException)
                {
                    return NotFound();
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error loading product for edit";
                    return RedirectToAction(nameof(Index));
                }
            }

            // POST: Products/Edit/5
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Edit(int id, Product product)
            {
                if (id != product.Id)
                {
                    return NotFound();
                }

                if (!ModelState.IsValid)
                {
                    return View(product);
                }

                try
                {
                    await _productService.UpdateProductAsync(id, product);
                    TempData["SuccessMessage"] = "Product updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (KeyNotFoundException)
                {
                    return NotFound();
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                    return View(product);
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error updating product";
                    return View(product);
                }
            }

            // GET: Products/Delete/5
            public async Task<IActionResult> Delete(int? id)
            {
                if (id == null)
                {
                    return NotFound();
                }

                try
                {
                    var product = await _productService.GetProductByIdAsync(id.Value);
                    return View(product);
                }
                catch (KeyNotFoundException)
                {
                    return NotFound();
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error loading product for deletion";
                    return RedirectToAction(nameof(Index));
                }
            }

            // POST: Products/Delete/5
            [HttpPost, ActionName("Delete")]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> DeleteConfirmed(int id)
            {
                try
                {
                    await _productService.DeleteProductAsync(id);
                    TempData["SuccessMessage"] = "Product deleted successfully!";
                }
                catch (KeyNotFoundException)
                {
                    return NotFound();
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error deleting product";
                }

                return RedirectToAction(nameof(Index));
            }
        }
    
}
