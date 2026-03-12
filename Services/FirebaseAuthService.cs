using FirebaseAdmin.Auth;

namespace Note.Services;

public class FirebaseAuthService
{
    public async Task<string?> VerifyToken(string token)
    {
        try
        {
            var decodedToken = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(token);
            return decodedToken.Uid;
        }
        catch
        {
            return null;
        }
    }
}