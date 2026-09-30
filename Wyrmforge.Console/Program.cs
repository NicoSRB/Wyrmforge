// See https://aka.ms/new-console-template for more information
using Wyrmforge.Core;
using Wyrmforge.Core.Validations;
using static Wyrmforge.Core.LiftEntry;

var entry = new LiftEntry(
    LiftType.Bench,
    100m,
    5,
    5m,
    DateOnly.FromDateTime(DateTime.Today));

var invalidEntry = new LiftEntry(
    LiftType.Squat,
    -20m,
    0,
    15m,
    DateOnly.FromDateTime(DateTime.Today)); 


var validator = new LiftEntryValidator();

var result = validator.Validate(invalidEntry);

if (!result.IsValid)
{
    foreach (var error in result.Errors)
    {
        Console.WriteLine($"Property: {error.PropertyName}, Error: {error.ErrorMessage}");
    }
}
else
{
    Console.WriteLine("Lift entry is valid");
}
