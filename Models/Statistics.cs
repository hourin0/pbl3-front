namespace pbl3_front.Models;

public class ReportFilterQuery {
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Report.Status? PaymentStatus { get; set; }
    public long? Timestamp { get; set; }
}

public class FilteredStatistics {
    public int TotalReports { get; set; }
    public int PaidReports { get; set; }
    public int UnpaidReports { get; set; }
    public int TotalFineAmount { get; set; }
    public int TotalViolations { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Report.Status? PaymentStatus { get; set; }
}
