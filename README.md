# AgentCalc · Hesap Dostu

[![CI](https://github.com/ozkurtomer/AgentCalc/actions/workflows/ci.yml/badge.svg)](https://github.com/ozkurtomer/AgentCalc/actions/workflows/ci.yml)
![.NET 9](https://img.shields.io/badge/.NET-9-512BD4?logo=dotnet&logoColor=white)
![Gemini](https://img.shields.io/badge/Gemini-2.5%20Flash-4285F4?logo=google&logoColor=white)

**Çocuklar için bir matematik asistanı: model hesap yapmaz, araç çağırır.** ASP.NET Core minimal API üzerinde, hiçbir ajan framework'ü kullanmadan yazılmış bir tool-calling ajanı.

*A math assistant for kids built as a tool-calling agent on ASP.NET Core minimal APIs, with no agent framework. The model never does arithmetic itself: it must call one of 37 calculator tools. Turkish UI.*

## Öne çıkanlar

- **37 hesap aracı** (`Calculator.cs`): dört işlem, üs/kök, EBOB/EKOK, faktöriyel, Fibonacci, asallık, trigonometri, logaritma... Her biri için JSON şeması otomatik üretilir.
- **Ajan döngüsü** (`Program.cs`): Gemini'nin OpenAI uyumlu uç noktası, en fazla 5 tur, her adım arayüzde gösterilir.
- **İnsan onayı:** `Agent:AllowWrites` açıksa not yazma aracı eklenir, ama yazma işlemi kullanıcı onaylamadan çalışmaz (bekleyen eylem).
- **Güvenli sınırlar:** IP başına dakikada 10 istek (rate limiter), 200 karakter soru sınırı, tanımsız sonuçlar (NaN/∞) ve hatalar kullanıcıya düzgün mesajla döner.
- **Testler:** `tests/AgentCalc.Tests` altında xUnit ile tüm araçlar test ediliyor, CI her push'ta çalışıyor.

## Çalıştırma

```bash
export GEMINI_API_KEY=...        # https://aistudio.google.com/apikey
dotnet run
```

Sonra http://localhost:5000 (veya konsolda yazan adres). Not yazma aracını denemek için `appsettings.Development.json` içinde `"Agent": { "AllowWrites": true }`.

Testler: `dotnet test tests/AgentCalc.Tests`

## Lisans

MIT
