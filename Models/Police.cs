namespace pbl3_front.Models;
public class Police {
    required public string Id {get; set;}
    required public string CapBac {get; set;}
    required public string SoThe {get; set;}
    required public string DonVi {get; set;}
    required public string Pass {get; set;}
    
    public Person? Person {get; set;}
}

