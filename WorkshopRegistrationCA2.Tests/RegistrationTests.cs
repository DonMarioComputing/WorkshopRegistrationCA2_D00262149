using Microsoft.VisualStudio.TestTools.UnitTesting;
using WorkshopRegistrationCA2.Models;

namespace WorkshopRegistrationCA2.Tests;

[TestClass]
public class RegistrationTests
{
    [TestMethod]
    public void ValidDetails_ReturnNoErrors()
    {
        var errors = RegistrationValidator.Validate("Mario", "25", "Web Development");
        Assert.AreEqual(0, errors.Count);
    }

    [TestMethod]
    [DataRow("16")]
    [DataRow("110")]
    public void BoundaryAges_AreAccepted(string age)
    {
        Assert.AreEqual(0, RegistrationValidator.Validate("Mario", age, "Algorithms").Count);
    }

    [TestMethod]
    [DataRow("15")]
    [DataRow("111")]
    [DataRow("-2")]
    [DataRow("20.5")]
    [DataRow("abc")]
    [DataRow("")]
    [DataRow("0")]
    [DataRow("999")]
    [DataRow("2147483648")]
    [DataRow(" ")]
        public void InvalidAge_ReturnsError(string age)
    {
        var errors = RegistrationValidator.Validate("Mario", age, "Algorithms");
        Assert.IsTrue(errors.Count > 0);
    }

    [TestMethod]
    public void EmptyNameAndWorkshop_ReturnTwoErrors()
    {
        Assert.AreEqual(2, RegistrationValidator.Validate("  ", "25", "").Count);
    }

    [TestMethod]
    public void UnknownWorkshop_IsRejected()
    {
        Assert.AreEqual(1, RegistrationValidator.Validate("Mario", "25", "Unknown").Count);
    }

    [TestMethod]
    public void InvalidName_IsRejected()
    {
        Assert.AreEqual(1, RegistrationValidator.Validate("Mario123", "25", "Algorithms").Count);
    }

    [TestMethod]
    public void ShortName_IsRejected()
    {
        var errors = RegistrationValidator.Validate(
            "A", "25", "Algorithms");

        Assert.AreEqual(1, errors.Count);
    }

    [TestMethod]
    public void Constructor_StoresRegistrationDetails()
    {
        var date = new DateOnly(2026, 12, 12);
        var registration = new WorkshopRegistration(" Mario ", 25, "Algorithms", true, date);
        Assert.AreEqual("Mario", registration.FirstName);
        Assert.AreEqual(25, registration.Age);
        Assert.AreEqual("Algorithms", registration.Workshop);
        Assert.IsTrue(registration.NeedsLaptop);
        Assert.AreEqual(date, registration.WorkshopDate);
        Assert.AreEqual("Dublin, Ireland", registration.Location);
    }

    [TestMethod]
    public void Constructor_LaptopNotRequired()
    {
        var registration = new WorkshopRegistration(
            "Mario",
            25,
            "Web Development",
            false,
            new DateOnly(2026, 12, 12));

        Assert.IsFalse(registration.NeedsLaptop);
    }

    [TestMethod]
    public void NextSaturday_OnSaturday_ReturnsFollowingWeek()
    {
        Assert.AreEqual(new DateOnly(2026, 12, 19),
            WorkshopSchedule.NextSaturday(new DateOnly(2026, 12, 12)));
    }

    [TestMethod]
    public void NextSaturday_OnSunday_ReturnsUpcomingSaturday()
    {
        var today = new DateOnly(2026, 12, 13);
        var result = WorkshopSchedule.NextSaturday(today);

        Assert.AreEqual(
            new DateOnly(2026, 12, 19), result);
    }
    
    [TestMethod]
    public void MissingDetails_ReturnThreeErrors()
    {
        var errors = RegistrationValidator.Validate(
            null, null, null);

        Assert.AreEqual(3, errors.Count);
    }



}
