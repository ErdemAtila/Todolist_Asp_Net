#nullable disable
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using CORE.APP.Services;
using APP.Models;
namespace MVC.Controllers
{
    public class GroupsController : Controller
    {
        // Service injections:
        private readonly IService<GroupRequest, GroupResponse> _groupService;
        
        public GroupsController(
			IService<GroupRequest, GroupResponse> groupService
        )
        {
            _groupService = groupService;
        }

        private void SetViewData()
        {
        }

        private void SetTempData(string message, string key = "Message")
        {
            TempData[key] = message;
        }

        // GET: Groups
        public IActionResult Index()
        {
            var list = _groupService.List();
            return View(list); // return response collection as model to the Index view
        }

        // GET: Groups/Details/5
        public IActionResult Details(int id)
        {
            // Get item service logic:
            var item = _groupService.Item(id);
            return View(item); // return response item as model to the Details view
        }

        // GET: Groups/Create
        public IActionResult Create()
        {
            SetViewData(); // set ViewData dictionary to carry extra data other than the model to the view
            return View(); // return Create view with no model
        }

        // POST: Groups/Create
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Create(GroupRequest group)
        {
            if (ModelState.IsValid) // check data annotation validation errors in the request
            {
                // Insert item service logic:
                var response = _groupService.Create(group);
                if (response.IsSuccessful)
                {
                    SetTempData(response.Message); // set TempData dictionary to carry the message to the redirected action's view
                    return RedirectToAction(nameof(Details), new { id = response.Id }); // redirect to Details action with id parameter as response.Id route value
                }
                ModelState.AddModelError("", response.Message); // to display service error message in the validation summary of the view
            }
            SetViewData(); // set ViewData dictionary to carry extra data other than the model to the view
            return View(group); // return request as model to the Create view
        }

        // GET: Groups/Edit/5
        public IActionResult Edit(int id)
        {
            // Get item to edit service logic:
            var item = _groupService.Edit(id);
            SetViewData(); // set ViewData dictionary to carry extra data other than the model to the view
            return View(item); // return request as model to the Edit view
        }

        // POST: Groups/Edit
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(GroupRequest group)
        {
            if (ModelState.IsValid) // check data annotation validation errors in the request
            {
                // Update item service logic:
                var response = _groupService.Update(group);
                if (response.IsSuccessful)
                {
                    SetTempData(response.Message); // set TempData dictionary to carry the message to the redirected action's view
                    return RedirectToAction(nameof(Details), new { id = response.Id }); // redirect to Details action with id parameter as response.Id route value
                }
                ModelState.AddModelError("", response.Message); // to display service error message in the validation summary of the view
            }
            SetViewData(); // set ViewData dictionary to carry extra data other than the model to the view
            return View(group); // return request as model to the Edit view
        }

        // GET: Groups/Delete/5
        public IActionResult Delete(int id)
        {
            // Get item to delete service logic:
            var item = _groupService.Item(id);
            return View(item); // return response item as model to the Delete view
        }

        // POST: Groups/Delete
        [HttpPost, ValidateAntiForgeryToken, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            // Delete item service logic:
            var response = _groupService.Delete(id);
            SetTempData(response.Message); // set TempData dictionary to carry the message to the redirected action's view
            return RedirectToAction(nameof(Index)); // redirect to the Index action
        }
    }
}
