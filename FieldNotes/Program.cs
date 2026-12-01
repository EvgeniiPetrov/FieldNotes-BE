using FieldNotes;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Ok("Программа для составления и сохранения замечаний"));

app.MapGet("/health", () => Results.Ok(new{status = "ok"}));

app.MapPost("/notes", (NoteDtoRestApi incomingNote) =>
{
    var noteTitle = incomingNote.notetitle;
    var noteDescription = incomingNote.notedescription;
    // TODO: Реализовать список не корректных полей, для улучшенного UX 
    // TODO: Написать тесты успех - ошибка валидации - не корректный JSON
    if (string.IsNullOrWhiteSpace(incomingNote.id)
        || (string.IsNullOrWhiteSpace(noteTitle) && (noteTitle.Length > 0) )
        || (string.IsNullOrWhiteSpace(noteDescription) && (noteDescription.Length > 0)))
    {
        return Results.BadRequest(
            new
            {
                error = "Одно или несколько поле отсутствует или нет данных (только пробелы)."
            });
    }

    var newId = Guid.NewGuid().ToString();
 
    // var noteForSave = new NoteDtoRestApi
    // (
    //     newId,
    //     noteTitle,
    //     noteDescription
    // ) ;
    var note = new NoteDto
    (
        newId,
        noteTitle,
        noteDescription
    ) ;
    Console.WriteLine(note);
    return Results.Created($"/api/notes", note);
});

app.Run();