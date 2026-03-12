
using Google.Cloud.Firestore;

namespace Note.Models;

[FirestoreData]
public class UserModel
{
  [FirestoreProperty]
  public string UserId { get; set; } = string.Empty;
  [FirestoreProperty]
  public string Email { get; set; } = string.Empty;

  [FirestoreProperty]
  public string FullName { get; set; } = string.Empty;
  [FirestoreProperty]
  public int? Avatar { get; set; }
  [FirestoreProperty]
  public string? Phone { get; set; } = string.Empty;
  [FirestoreProperty]
  public string? Address { get; set; } = string.Empty;
}

