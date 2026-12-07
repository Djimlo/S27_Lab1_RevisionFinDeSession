### si on nous demandé par exemple utiliser ViewModel:
### on va crée la classe. Par exemple  dans ton dossier Models, crée une classe appelée MyTaskViewModel.cs.

### using Microsoft.AspNetCore.Mvc.Rendering;

 namespace RevisionFinDeSession.Models
 {
    public class MyTaskViewModel
   {
       public MyTask MyTask { get; set; }

     public SelectList Projects { get; set; }
   }
 }

### Modifier le GET Create

### Avec le ViewModel :

public IActionResult Create()
{
    MyTaskViewModel vm = new MyTaskViewModel();

    vm.Projects = new SelectList(_context.Projects, "Id", "Name");

    return View(vm);
}

### Maodifier la vue create: @model RevisionFinDeSession.Models.MyTaskViewModel

### Par exemple:
<input asp-for="MyTask.Name" class="form-control" />

<textarea asp-for="MyTask.Comments" class="form-control"></textarea>

<select asp-for="MyTask.ProjectId" asp-items="Model.Projects">
</select>

### avec viewData
public IActionResult Create()
{
    ViewData["ProjetSelectList"] = new SelectList(_context.Projects, "Id", "Name");
    return View();
}
### dans la vue:
<select asp-for="ProjectId"
        asp-items="@(ViewData["ProjetSelectList"] as SelectList)">
</select>
