namespace pbl3_front.Models;

public enum LoginResult {
    Success,
    Failed,     // Used for authentication errors.
    UnErr,      // Used for other errors.
};

public class LoginRequest {
    required public string PoliceId {get; set;}
    required public string Password {get; set;}
};

public class LoginResponse {
    public string Token {get; set;} = String.Empty;
    public string Id {get; set;} = String.Empty;
    public string HoTen {get; set;} = String.Empty;
    public string CapBac {get; set;} = String.Empty;
    public string DonVi {get; set;} = String.Empty;
    public DateTime LoginTime {get; set;}
    public DateTime ExpirationTime {get; set;}
};

