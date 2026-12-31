# Todo API

A small web API for a to do list, written in October 2021 and repaired in December 2026. Its page is [Todo_FE](https://github.com/asafyace/Todo_FE).

It is a compact example to learn from: five calls, tests over real HTTP, and a list of what was wrong in 2021.

## ✨ Technologies

- `C#`
- `ASP.NET Core (.NET 10)`
- `Entity Framework Core`
- `SQLite`
- `Swagger`
- `GitHub Actions`

## 🚀 Features

- Add, read, change and delete todos
- The database chooses the id
- A clear 404 or 400 instead of an error 500
- Try every call in the browser at `/swagger`

## 📍 The Process

I wrote it in 2021, and it could only run on the computer I had then. Claude did the repair in December 2026 and wrote the tests. The 2021 version is in the [history](https://github.com/asafyace/Todo_BE/commits/main).

| Then | Now |
|---|---|
| The database had to be in `D:\DB` | It's a file next to the program, and a setting |
| The caller could choose the id, and a used one ended in an error 500 | The database chooses |
| Changing a todo that isn't there ended in an error 500 | 404, like every other call |
| An empty title was saved | 400 |
| .NET 5, without updates since 2022 | .NET 10 |

## 🚦 Running the Project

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

## Tests

```bash
dotnet test
```

10 tests start the real API and talk to it over HTTP, each with a database of its own. GitHub runs them on every push.

There is no login, so it's a project to learn from and not one to put on the internet.

Claude did the repair and wrote the tests and this text. The 2021 version is in the [history](https://github.com/asafyace/Todo_BE/commits/main).
