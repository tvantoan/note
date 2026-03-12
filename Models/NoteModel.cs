using Google.Cloud.Firestore;

namespace Note.Models;

[FirestoreData]
public class NoteModel
{   [FirestoreDocumentId]
    public string Id { get; set; } = "";

    [FirestoreProperty]
    public string UserId { get; set; } = "";

    [FirestoreProperty]
    public string Title { get; set; } = "";

    [FirestoreProperty]
    public string Content { get; set; } = "";

    [FirestoreProperty]
    public DateTime CreatedAt { get; set; }
}