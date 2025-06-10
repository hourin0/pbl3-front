namespace pbl3_front.Models;
public class ReportVio : Report {
    public List<Violation> Violations {get; set;}
        = new();

    static public List<ReportVio> GroupReports(List<ReportInfo> infs)
        => infs
            .Where(i => i.Report != null && i.Violation != null)
            .GroupBy(i => i.Report!.Id)
            .Select(group => {
                var report = group.First().Report!;
                return new ReportVio {
                    Id = report.Id,
                    PersonId = report.PersonId,
                    PoliceId = report.PoliceId,
                    VehicleId = report.VehicleId,
                    NgayLap = report.NgayLap,
                    TrangThai = report.TrangThai,
                    DiaDiem = report.DiaDiem,
                    NgayNopPhat = report.NgayNopPhat,
                    TongPhat = report.TongPhat,
                    Person = report.Person,
                    Vehicle = report.Vehicle,
                    Police = report.Police,
                    Violations = group
                        .Where(i => i.Violation != null)
                        .Select(i => i.Violation!)
                        .Distinct()
                        .ToList()
                };
            })
            .ToList();
};

