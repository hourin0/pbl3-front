namespace pbl3_front.Models;
public class Person {
    required public string CCCD {get; set;}
    required public string HoTen {get; set;}
    required public string DiaChi {get; set;}
    required public string SDT {get; set;}
};


public class PersonDetails {
    public string CCCD { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;
    public string SDT { get; set; } = string.Empty;
    public List<VehicleInfo> Vehicles { get; set; } = new();
};


public class VehicleInfo {
    public string Id { get; set; } = string.Empty;
    public string? BrandName { get; set; }
    public string? TypeName { get; set; }
};

