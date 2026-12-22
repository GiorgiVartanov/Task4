# Task4 Move Battle

An ASP.NET Core MVC Rock/Paper/Scissors-style game with an odd, configurable move list, server-side game rules, HMAC commit-reveal rounds, and an optional Groq-powered helper.

## Run the app

1. Install the .NET 10 SDK and Node.js.
2. From the project folder run `npm install`.
3. Copy `.env.example` to `.env` and set `GROQ_API_KEY` if you want to use the helper. Keep `.env` private and never commit it. On a host, set `GROQ_API_KEY` and `GROQ_API_URL` as environment variables. `GROQ_API_URL` is the Groq chat completions endpoint; `GROQ_MODEL` is optional and defaults to `openai/gpt-oss-120b`.
4. Run `npm run css:build` to build Tailwind CSS, or `npm run dev` while editing styles.
5. Run `dotnet run` and open the local URL printed by ASP.NET Core.

The game and fair-play features work when no Groq key is configured. The helper displays a friendly setup message in that case.

## Docker

Build and run the container from the project folder:

```sh
docker build -t task4 .
docker run --rm -p 8080:8080 --env-file .env task4
```

The app listens on port `8080` inside the container. Set `GROQ_API_KEY`, `GROQ_API_URL`, and optionally `GROQ_MODEL` in `.env` or in your hosting provider's container environment.

## Fair play

Before each pick, the server selects its move and a random 32-byte key, then publishes an HMAC-SHA256 commitment to the exact UTF-8 message `computerMoveIndex:computerMoveTitle`. The commitment does not include or depend on the player's choice. The pending round expires after ten minutes. After your pick, the server reveals the move, key, message, and commitment. The browser checks that the revealed commitment matches the one shown before the pick, that the revealed move matches the committed message, and that the HMAC is valid. Browser verification requires HTTPS or localhost.

You can also verify a reveal manually with the displayed command, which has this form:

```sh
printf '%s' "<message>" | openssl dgst -sha256 -mac HMAC -macopt hexkey:<key>
```

The resulting digest should equal the commitment shown before the pick. Including the move index in the message distinguishes duplicate move titles in different positions.

## Design notes

- The move count stays odd and at least three. Add and remove operations work in pairs. There is no maximum move count.
- A move beats the `(N - 1) / 2` moves immediately before it in the ordered list, wrapping around. Reordering changes the relationships.
- C# services own validation, move-list generation, outcomes, move rules, fair rounds, and helper rule tools. JavaScript handles rendering, browser interactions, and API requests.
- Player settings and scores are stored in browser storage. The server retains only short-lived pending fair-play rounds and does not persist player profiles.
- The helper sends requests from the server to Groq. Its API key is never exposed to the browser.
- The helper conversation includes the recent completed rounds so it can answer questions about the player's moves and results.
