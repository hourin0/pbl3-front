namespace pbl3_front.Models;
public class Report {
    public enum Status {
        Open,   // Chua nop tien.
        Closed, // Da nop tien.
    };

    required public int Id {get; set;}
    required public string PersonId {get; set;}
    required public string PoliceId {get; set;}
    required public string VehicleId {get; set;}
    required public DateOnly NgayLap {get; set;}
    required public string DiaDiem {get; set;}
    required public Status TrangThai {get; set;}
    public int TongPhat {get; set;}

    // TODO: does this really need `required`?
    required public Person Person {get; set;}
    required public Vehicle Vehicle {get; set;}
    required public Police Police {get; set;}
}

