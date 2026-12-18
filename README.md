# YMH219-Chatbot

Yerel buyuk dil modeli (LLM) servisleriyle haberlesen, moduler mimariye sahip **C# / .NET Windows Forms** masaustu sohbet botu uygulamasi. Veri modeli, servis katmani ve arayuz bilesenlerini birbirinden ayirarak bakim kolayligi, baglamli sohbet yonetimi ve hataya dayanikli calisma saglar.

## Kullanilan Teknolojiler / NuGet Paketleri
- Cerceve ve Hedef: .NET (net11.0-windows), Windows Forms (WinExe)
- Dil Ozellikleri: C#, nullable etkin, implicit usings
- Standart Kutuphaneler: System.Net.Http.Json, System.Text.Json, System.Windows.Forms
- Harici NuGet Bagimliligi: Yok
- LLM Servisi: Ollama HTTP API (http://localhost:11434/api/chat, varsayilan model: llama3.2)

## Kurulum ve Calistirma Adimlari
1. Ollama'yi kurun ve modeli indirin: `ollama serve` ve `ollama pull llama3.2`
2. Depoyu klonlayin: `git clone https://github.com/Feleknazsnl/YMH219-Chatbot.git`
3. Proje dizinine girip derleyin: `cd YMH219-Chatbot/YMH219Chatbot && dotnet restore && dotnet build -c Release && dotnet run --no-build`
4. Alternatif olarak `bin/Release/net11.0-windows/YMH219Chatbot.exe` dosyasini dogrudan calistirin.

## Uygulamanin Temel Ozellikleri
- Katmanli proje yapisi: Models/ChatMessage.cs, Services/ChatServisi.cs ve Forms/MainForm.cs ayrimi.
- Baglam koruma ve gecmis yonetimi: Sistem talimati ve onceki mesajlarin oturum boyunca korunmasi, temizleme ve JSON ice/disa aktarim.
- Model degistirme: Arayuzden llama3.2, qwen2.5:7b ve mistral secenekleri arasinda gecis.
- Etkilesim ve hata dayanikliligi: Enter ile gonderim (Shift+Enter yeni satir), islem sirasinda girislerin kilitlenmesi, StatusStrip ve ag/HTTP/zaman asimi/JSON hatalarinda kontrollu geri bildirim.

## Ekran Goruntuleri
![Ekran 1](screenshots/ekran1.png)
![Ekran 2](screenshots/ekran2.png)

## Bilinen Sinirlamalar / Gelistirme Notlari
- Yanitlar stream: false ile tek seferde alinir; akisli (streaming) token gosterimi yoktur.
- Ollama servisi calismiyorsa veya secili model yuklu degilse canli yanit uretilmez, hata mesaji gosterilir.
- EndpointUrl varsayilan olarak http://localhost:11434/api/chat tanimlidir; arayuzde sunucu adresi duzenleme alani yoktur.
- Arayuz yerlesimi .resx yerine kod uzerinden olusturulmustur.
- Ileride iptal destegi, kalici ayar dosyasi ve akisli yanit destegi eklenebilir.

## Ogrenci Bilgileri
- Ad Soyad: Feleknaz Sanli
- Ogrenci Numarasi: 240541039
