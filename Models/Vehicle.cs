namespace pbl3_front.Models;
public class Vehicle {
    required public string Id {get; set;}
    required public int BrandId {get; set;}
    required public int TypeId {get; set;}
    required public int OwnerId {get; set;}
    
    // Thêm các thuộc tính thiếu nếu server có
    public string? BienSo {get; set;} // Nếu BienSo khác Id
    public string? MauSac {get; set;}
    
    public Brand? Brand {get; set;}
    public pbl3_front.Models.Type? Type {get; set;}
    public Person? Owner {get; set;}
}

