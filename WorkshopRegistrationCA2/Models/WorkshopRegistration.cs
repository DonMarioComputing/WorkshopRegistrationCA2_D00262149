namespace WorkshopRegistrationCA2.Models;

//represents one successful registration after validation
public class WorkshopRegistration
{
    public string FirstName { get; }
    public int Age { get; }
    public string Workshop { get; }
    public bool NeedsLaptop { get; }
    public DateOnly WorkshopDate { get; }
    public string Location { get; } = "Dublin, Ireland";

    public WorkshopRegistration(string firstName, int age, string workshop,
        bool needsLaptop, DateOnly workshopDate)
    {
        FirstName = firstName.Trim();
        Age = age;
        Workshop = workshop;
        NeedsLaptop = needsLaptop;
        WorkshopDate = workshopDate;
    }

    //override ToString to return the registration details in a readable format
    //Blazor page uses this method to display the confirmation
    public override string ToString()
    {
        return $"{FirstName} (age {Age}) - {Workshop}, " +
               $"laptop required: {(NeedsLaptop ? "Yes" : "No")}";
    }
}
