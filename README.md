# Todo API

A small web API for a to do list, in C# with ASP.NET Core, Entity Framework and SQLite. The page for it is [Todo_FE](https://github.com/asafyace/Todo_FE).

I wrote it in October 2021. In December 2026 it was repaired, because it could only run on my old computer.

## Try it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/asafyace/Todo_BE && cd Todo_BE
dotnet run --project src
```

Then open http://localhost:5000/swagger and try the calls there.

| Call | What it does |
|---|---|
| `GET /api/todo` | All todos |
| `GET /api/todo/5` | One of them |
| `POST /api/todo` | A new one, `{ "title": "Buy milk" }` |
| `PUT /api/todo/5` | Changes the title or `completed` |
| `DELETE /api/todo/5` | Deletes it |

## What was wrong in 2021

| Then | Now |
|---|---|
| The database had to be in `D:\DB` | It's a file next to the program, and a setting |
| The caller could choose the id, and a used one ended in an error 500 | The database chooses |
| Changing a todo that isn't there ended in an error 500 | 404, like every other call |
| An empty title was saved | 400 |
| .NET 5, without updates since 2022 | .NET 10 |

## Tests

```bash
dotnet test
```

10 tests start the real API and talk to it over HTTP, each with a database of its own. GitHub runs them on every push.

There is no login, so it's a project to learn from and not one to put on the internet.

Claude did the repair and wrote the tests and this text. The 2021 version is in the [history](https://github.com/asafyace/Todo_BE/commits/main).
