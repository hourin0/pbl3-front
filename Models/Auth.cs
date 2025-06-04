namespace pbl3_front.Models;

public enum LoginResult {
    Success,
    Failed,     // Used for authentication errors.
    UnErr,      // Used for other errors.
};

public class LoginRequest {
    required public string PoliceId { get; set; }
    required public string Password { get; set; }
};

public class LoginResponse {
    required public string Id { get; set; }
    required public string HoTen { get; set; }
    required public string CapBac { get; set; }
    required public string DonVi { get; set; }
};

