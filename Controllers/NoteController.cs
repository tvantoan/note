using FirebaseAdmin.Auth;
using Microsoft.AspNetCore.Mvc;
using Note.Models;
using Note.Services;

namespace Note.Controllers;

[ApiController]


[Route("api/notes")]
public class NoteController(
    FirestoreService firestore,
    FirebaseAuthService auth) : ControllerBase
{
    private readonly FirestoreService _firestore = firestore;
    private readonly FirebaseAuthService _auth = auth;

    [HttpGet]
    public async Task<IActionResult> GetNotes()
    {
        var authHeader = Request.Headers.Authorization.ToString();

        if (string.IsNullOrEmpty(authHeader))
            return Unauthorized();

        var token = authHeader.Replace("Bearer ", "");

        var uid = await _auth.VerifyToken(token);

        if (uid == null)
            return Unauthorized();

        var notes = await _firestore.GetNotes(uid);

        return Ok(notes);
    }

    [HttpPost]
    public async Task<IActionResult> CreateNote([FromBody] NoteModel note)
    {
        var authHeader = Request.Headers.Authorization.ToString();

        var token = authHeader.Replace("Bearer ", "");

        var uid = await _auth.VerifyToken(token);

        if (uid == null)
            return Unauthorized();

        note.UserId = uid;
        note.CreatedAt = DateTime.UtcNow;

        await _firestore.AddNote(note);

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteNote(string id)
    {
        await _firestore.DeleteNote(id);

        return Ok();
    }
}