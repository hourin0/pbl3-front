namespace pbl3_front.Models;
public class Type {
    public int Id {get; set;}
    required public string Ten { get; set; }
}

public class Brand {
    public int Id {get; set;}
    required public string Ten { get; set; }
}

public class Vehicle {
    required public string Id {get; set;}
    required public int BrandId {get; set;}
    required public int TypeId {get; set;}
    required public string OwnerId {get; set;}
}

