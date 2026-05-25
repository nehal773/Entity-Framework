csharp
// Inside InsureeController.cs
public ActionResult Admin()
{
    var insurees = db.Insurees.ToList();
    return View(insurees);
}

[HttpPost]
[ValidateAntiForgeryToken]
public ActionResult Create([Bind(Include = "FirstName,LastName,EmailAddress,DateOfBirth,CarYear,CarMake,CarModel,DUI,SpeedingTickets,CoverageType")] Insuree insuree)
{
    if (ModelState.IsValid)
    {
        // Add your existing calculation logic here...
        // Note: Exclude "Quote" from the [Bind] attribute so it is not set by the form
        
        db.Insurees.Add(insuree);
        db.SaveChanges();
        return RedirectToAction("Index");
    }
    return View(insuree);
}
@model IEnumerable<CarInsurance.Models.Insuree>

<h2>Admin Dashboard: All Quotes</h2>

<table class="table">
    <tr>
        <th>First Name</th>
        <th>Last Name</th>
        <th>Email Address</th>
        <th>Quote Amount</th>
    </tr>
    @foreach (var item in Model) {
        <tr>
            <td>@Html.DisplayFor(modelItem => item.FirstName)</td>
            <td>@Html.DisplayFor(modelItem => item.LastName)</td>
            <td>@Html.DisplayFor(modelItem => item.EmailAddress)</td>
            <td>@String.Format("{0:C}", item.Quote)</td>
        </tr>
    }
</table>

