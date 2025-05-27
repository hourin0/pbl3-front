namespace pbl3_front.Models;
public class Person {
    required public string CCCD {get; set;}
    required public string HoTen {get; set;}
    required public string DiaChi {get; set;}
    required public string SDT {get; set;}
    public int Id { get; set; }
    public string GioiTinh { get; set; } = string.Empty; // Thêm thuộc tính này
    public DateTime NgaySinh { get; set; }
}

