namespace UAT_6th_Class;

// ==========================================
// CHALLENGE 1: ADDRESS CLASS (Composition)
// ==========================================
// Instead of adding 5 separate address properties directly to Customer,
// grouping them into an Address class keeps related data together and reusable.
public class Address(string houseNumber, string street, string town, string county, string postcode)
{
    // Auto-implemented properties (string for HouseNumber supports values like "12A")
    public string HouseNumber { get; set; } = houseNumber;
    public string Street { get; set; } = street;
    public string Town { get; set; } = town;
    public string County { get; set; } = county;
    public string Postcode { get; set; } = postcode;

    // Expression-bodied (read-only) property returning a formatted single-line address
    public string FormattedAddress => $"{HouseNumber} {Street}, {Town}, {County}, {Postcode}";
}

