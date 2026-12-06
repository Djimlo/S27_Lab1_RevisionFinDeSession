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
