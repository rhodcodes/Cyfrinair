# Cyfrinair.Cymru

Cyfrinair.Cymru is a Welsh-language password tool with a browser-based generator and a
REST API. Generate random passwords, Welsh passphrases, and PINs.

The browser app is available at [cyfrinair.cymru](https://cyfrinair.cymru), and the
API is at [api.cyfrinair.cymru](https://api.cyfrinair.cymru). The API's interactive
reference is available at [`/docs`](https://api.cyfrinair.cymru/docs).

## Privacy by design

The browser generator uses Blazor WebAssembly so generation runs locally in your
browser rather than sending your chosen password to a server. This reduces who can
see it, but cannot protect it from a compromised device, browser extension, clipboard,
or malicious code served to the browser.

The API generates values on the server, so the server can see every candidate it
returns. The API code does not explicitly log requests or generated values, but
framework, hosting, or intermediary logs may record request metadata. Use HTTPS
and avoid logging or exposing responses in your own application.

To make the final choice less apparent to the API operator, you can request multiple
candidates (for example, `/password/100`) and select one locally using a
cryptographically secure random choice. This does not hide the candidate list from
the server or anyone with access to the response; it only leaves the server uncertain
which candidate you selected. Keep the selection and candidate list private.

## Run locally

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), then
run the API from the repository root:

```sh
dotnet run --project Cyfrinair.Api --launch-profile http
```

The API will be available at `http://localhost:5209`. Open
<http://localhost:5209/docs> for its interactive API reference.

To run the browser app locally, use a second terminal:

```sh
dotnet run --project Cyfrinair.BlazorWasm
```

Run the test suite with:

```sh
dotnet test --solution Cyfrinair.slnx
```

## API

All endpoints use `GET` and return a JSON array of strings. The optional `quantity`
path parameter controls how many values to generate; it defaults to `1` and must be
between `1` and `1000`. Parameters other than `quantity` are query parameters.

### Passwords

`GET /password/{quantity?}`

| Query parameter | Default | Description |
| --- | --- | --- |
| `length` | `25` | Characters per password; between `5` and `1000`. |
| `includeDigits` | `true` | Include digits. |
| `includeSymbols` | `true` | Include symbols. |
| `includeAmbiguousChars` | `false` | Include characters that can be difficult to distinguish. |

Example:

```sh
curl 'https://api.cyfrinair.cymru/password/2?length=20&includeSymbols=false'
```

PowerShell:

```powershell
Invoke-RestMethod -Uri 'https://api.cyfrinair.cymru/password/2?length=20&includeSymbols=false'
```

Example response:

```json
["VQ2m7cN9Jg4tX6pR3wKx", "aK7vD6nH2qM7zF4cP9rT"]
```

### Welsh passphrases

`GET /passphrase/{quantity?}`

| Query parameter | Default | Description |
| --- | --- | --- |
| `words` | `4` | Words in each passphrase; between `1` and `1000`. |
| `separator` | `-` | Single ASCII character placed between words. |
| `digitPlacement` | `Once` | Digit placement: `Once`, `None`, or `EveryWord`. |
| `casing` | `Upper` | Word casing: `Upper` (title case), `Lower`, or `Random`. |

Example:

```sh
curl 'https://api.cyfrinair.cymru/passphrase/2?words=5&separator=.&digitPlacement=EveryWord&casing=Lower'
```

PowerShell:

```powershell
Invoke-RestMethod -Uri 'https://api.cyfrinair.cymru/passphrase/2?words=5&separator=.&digitPlacement=EveryWord&casing=Lower'
```

Example response:

```json
["afal3.coed2.awyr8.bryn1.dwr6", "haul5.ty4.afon7.cath2.bara9"]
```

### PINs

`GET /pin/{quantity?}`

| Query parameter | Default | Description |
| --- | --- | --- |
| `length` | `4` | Digits per PIN; between `1` and `1000`. |

Example:

```sh
curl 'https://api.cyfrinair.cymru/pin/3?length=6'
```

PowerShell:

```powershell
Invoke-RestMethod -Uri 'https://api.cyfrinair.cymru/pin/3?length=6'
```

Example response:

```json
["482061", "739514", "205873"]
```

Invalid parameter values return HTTP `400 Bad Request`. Use HTTPS when calling the
hosted API.

## Licenses

The Cyfrinair.Cymru project is licensed under the [MIT License](LICENSE).

The Welsh word list is derived from
[“geiriau-mwyaf-aml”](https://github.com/techiaith/geiriau-mwyaf-aml) by Prifysgol
Bangor / Bangor University. It has been filtered, preprocessed, and transformed.
The source word list is licensed under the Apache License, Version 2.0; see
[`ThirdParty/TechIaith.LICENSE.md`](ThirdParty/TechIaith.LICENSE.md).
