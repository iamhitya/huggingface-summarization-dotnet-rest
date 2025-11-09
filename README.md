# HuggingFace.REST

A minimal .NET 9 console app that calls Hugging Face Inference API to summarize text using the `facebook/bart-large-cnn` model.

## Features
- Reads input from console and sends it to a Hugging Face summarization model
- Uses Bearer token auth with an API key
- Displays the summarized result or error details

## Requirements
- .NET SDK 9.0+
- A Hugging Face access token with Inference API access: https://huggingface.co/settings/tokens

## Setup
1. Create a Hugging Face token and copy it.
2. Set the `HUGGINGFACE_API_KEY` environment variable.

Windows (PowerShell):
```powershell
[System.Environment]::SetEnvironmentVariable("HUGGINGFACE_API_KEY", "<your-token>", "User")
$env:HUGGINGFACE_API_KEY = "<your-token>" # for current session
```

macOS/Linux (bash/zsh):
```bash
export HUGGINGFACE_API_KEY="<your-token>"
```

## Run
From the repo root:
```bash
dotnet run --project HuggingFace.REST
```
Then paste or type the text to summarize and press Enter.

## Change the model
Edit `Program.cs` and update the `model` variable, for example:
```
facebook/bart-large-cnn
philschmid/bart-large-cnn-samsum
microsoft/pegasus-xsum
```
Ensure the chosen model supports summarization via the Inference API.

## Troubleshooting
- 401 Unauthorized: Confirm `HUGGINGFACE_API_KEY` is set in the current shell and the token is valid.
- 503 Model is loading: The first call may return a loading response. Wait and retry.
- Unexpected response format: The API returns a list of objects with a `summary_text` property. Ensure your response model maps this (e.g., using `JsonPropertyName("summary_text")`).
- Long inputs: Some models have input length limits. Consider trimming input or chunking.