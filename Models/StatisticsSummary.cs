using System.Text.Json.Serialization;

namespace pbl3_front.Models;

public class StatisticsSummary
{
    [JsonPropertyName("totalVehicles")]
    public int TotalVehicles { get; set; }
    
    [JsonPropertyName("totalReports")]
    public int TotalReports { get; set; }
    
    [JsonPropertyName("totalViolations")]
    public int TotalViolations { get; set; }
    
    [JsonPropertyName("totalPersons")]
    public int TotalPersons { get; set; }
    
    [JsonPropertyName("totalPolice")]
    public int TotalPolice { get; set; }
    
    [JsonPropertyName("recentReports")]
    public List<RecentReport> RecentReports { get; set; } = new List<RecentReport>();
    
    [JsonPropertyName("typeDistribution")]
    public List<TypeDistribution> TypeDistribution { get; set; } = new List<TypeDistribution>();
}

public class RecentReport
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    
    [JsonPropertyName("date")]
    public DateTime Date { get; set; }
    
    [JsonPropertyName("location")]
    public string Location { get; set; } = "";
    
    [JsonPropertyName("violationName")]
    public string ViolationName { get; set; } = "";
}

public class TypeDistribution
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "";
    
    [JsonPropertyName("count")]
    public int Count { get; set; }
}
