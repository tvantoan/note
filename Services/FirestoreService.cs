using Google.Cloud.Firestore;
using Note.Models;

namespace Note.Services;

public class FirestoreService
{
    private readonly FirestoreDb _db;

    public FirestoreService()
    {
        _db = new FirestoreDbBuilder
        {
            ProjectId = "notes-dotnet",
        }.Build();
    }

    public async Task<List<NoteModel>> GetNotes(string userId)
    {
        var notes = new List<NoteModel>();

        var query = _db.Collection("notes")
                       .WhereEqualTo("UserId", userId);

        var snapshot = await query.GetSnapshotAsync();

        foreach (var doc in snapshot.Documents)
        {
            var note = doc.ConvertTo<NoteModel>();
            note.Id = doc.Id;
            notes.Add(note);
        }

        return notes;
    }

    public async Task AddNote(NoteModel note)
    {
        await _db.Collection("notes").AddAsync(note);
    }

    public async Task DeleteNote(string noteId)
    {
        await _db.Collection("notes")
                 .Document(noteId)
                 .DeleteAsync();
    }

    public async Task AddUser(UserModel user)
    {
        DocumentReference userRef = _db.Collection("users").Document(user.UserId);

        await userRef.SetAsync(user);
        Console.WriteLine($"User {user.UserId} added to Firestore.");
    }

    public async Task DeleteUser(string userId)
    {
        var notesQuery = _db.Collection("notes").WhereEqualTo("UserId", userId);
        var notesSnapshot = await notesQuery.GetSnapshotAsync();

        foreach (var doc in notesSnapshot.Documents)
        {
            await doc.Reference.DeleteAsync();
        }

        await _db.Collection("users").Document(userId).DeleteAsync();
    }



    public async Task<UserModel?> GetProfile(string userId)
    {
        var docRef = _db.Collection("users").Document(userId);
        var snapshot = await docRef.GetSnapshotAsync();
        return snapshot.Exists ? snapshot.ConvertTo<UserModel>() : null;
    }

    public async Task UpdateProfile(string userId, UserModel profile)
    {
        var docRef = _db.Collection("users").Document(userId);
        await docRef.UpdateAsync(profile, SetOptions.Overwrite);
    }
}