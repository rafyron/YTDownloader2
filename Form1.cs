using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using YoutubeExplode;
using YoutubeExplode.Common;
using YoutubeExplode.Videos;
using YoutubeExplode.Videos.Streams;
using System.Net.Http; // Para o HttpClient
using System.Text.Json; // Para analisar a resposta da API do NuGet

namespace YTDownloader
{
    public partial class Form1 : Form
    {
        private string downloadFolderPath;
        // A YoutubeClient foi removida daqui. Será criada sob demanda.

        public Form1()
        {
            InitializeComponent();
            InitializeWebView();

            toolTip1.SetToolTip(button5, "Clique aqui para baixar o item aberto no navegador interno.\nLembre-se de escolher a pasta de destino primeiro!");
            toolTip2.SetToolTip(button4, "Clique aqui para apagar a caixa de pesquisa.");
            toolTip3.SetToolTip(button6, "Clique aqui para receber suporte sobre o software!");

            comboBox1.Items.AddRange(new string[] { "MP4", "WEBM", "MKV", "MP3", "M4A", "OGG", "WAV" });
            comboBox2.Enabled = false;
            comboBox3.Enabled = false;

            comboBoxAudioLanguage.Enabled = false;
            comboBoxAudioLanguage.Visible = false;
            labelAudioLanguage.Visible = false;
            textBox2.ReadOnly = true;
        }

        #region Inicialização e Navegação
        private async void InitializeWebView()
        {
            try
            {
                await webView21.EnsureCoreWebView2Async(null);
                webView21.Source = new Uri("https://www.youtube.com");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocorreu um erro ao inicializar o WebView2.\nErro: {ex.Message}", "Erro Crítico");
            }
        }
        private async void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; NavigateToUrl(); await PopulateQualityOptionsAsync(); }
        }
        private void NavigateToUrl()
        {
            if (Uri.TryCreate(CleanYoutubeUrl(textBox1.Text), UriKind.Absolute, out Uri uri)) { webView21.Source = uri; }
            else { textBox2.Text = "URL inválida. Tente novamente."; }
        }
        private void textBox3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { SearchYouTube(); e.SuppressKeyPress = true; }
        }
        private void SearchYouTube()
        {
            if (string.IsNullOrWhiteSpace(textBox3.Text)) { MessageBox.Show("Insira um termo de busca!", "Aviso"); return; }
            webView21.Source = new Uri($"https://www.youtube.com/results?search_query={Uri.EscapeDataString(textBox3.Text)}");
        }
        #endregion

        #region Eventos de UI
        private void button1_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog { Description = "Selecione a pasta para salvar" })
            {
                if (fbd.ShowDialog() == DialogResult.OK) { downloadFolderPath = fbd.SelectedPath; textBox2.Text = $"Salvar em: {downloadFolderPath}"; }
            }
        }
        private async void button2_Click(object sender, EventArgs e) => await InitiateDownloadAsync(textBox1.Text);
        private async void button5_Click(object sender, EventArgs e) => await InitiateDownloadAsync(webView21.Source.ToString());
        private async void comboBox1_SelectedIndexChanged(object sender, EventArgs e) => await PopulateQualityOptionsAsync();
        private void button4_Click(object sender, EventArgs e) { textBox3.Clear(); textBox3.Focus(); }

        private async void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox3.Items.Clear(); comboBox3.Enabled = false;
            string cleanUrl = CleanYoutubeUrl(textBox1.Text), fmt = comboBox1.SelectedItem?.ToString(), res = comboBox2.SelectedItem?.ToString();
            var vidFmts = new[] { "MP4", "WEBM", "MKV" };
            if (!vidFmts.Contains(fmt) || string.IsNullOrEmpty(res) || VideoId.TryParse(cleanUrl) == null) return;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                var youtubeClient = CreateYoutubeClient(); // Cliente novo
                var manifest = await youtubeClient.Videos.Streams.GetManifestAsync(cleanUrl);
                string container = (fmt == "MP4") ? "mp4" : "webm";
                var framerates = manifest.GetVideoOnlyStreams()
                    .Where(s => s.Container.Name.Equals(container) && s.VideoQuality.Label == res)
                    .Select(s => s.VideoQuality.Framerate.ToString()).Distinct().OrderBy(f => int.Parse(f)).ToArray();
                if (framerates.Any()) { comboBox3.Items.AddRange(framerates); comboBox3.Enabled = true; }
            }
            catch (Exception ex) { MessageBox.Show($"Não foi possível carregar os FPS.\nErro: {ex.Message}", "Erro"); }
            finally { this.Cursor = Cursors.Default; }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Deseja reiniciar?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes) ResetUI();
        }
        private void btnHydra_Click(object sender, EventArgs e)
        {
            try
            {
                string targetPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Hydra", "Hydra Audio Converter.exe");
                if (File.Exists(targetPath)) Process.Start(targetPath);
                else MessageBox.Show("'Hydra Audio Converter' não encontrado.", "Não Encontrado");
            }
            catch (Exception ex) { MessageBox.Show($"Não foi possível abrir o conversor.\nErro: {ex.Message}", "Erro"); }
        }
        #endregion

        #region Lógica de Download
        private async Task InitiateDownloadAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(downloadFolderPath)) { MessageBox.Show("Selecione uma pasta.", "Aviso"); return; }
            string cleanUrl = CleanYoutubeUrl(url);
            if (VideoId.TryParse(cleanUrl) == null) { MessageBox.Show("URL do YouTube inválida.", "Aviso"); return; }
            if (comboBox1.SelectedItem == null) { MessageBox.Show("Selecione um formato.", "Aviso"); return; }
            SetUIState(false);
            try { await DownloadMediaAsync(cleanUrl, comboBox1.SelectedItem.ToString()); }
            catch (Exception ex) { MessageBox.Show($"Erro crítico no download:\n{ex.Message}", "Erro"); textBox2.Text = "Falha no download."; }
            finally { SetUIState(true); }
        }

        private async Task PopulateQualityOptionsAsync()
        {
            comboBox2.Items.Clear(); comboBox3.Items.Clear(); comboBoxAudioLanguage.Items.Clear();
            comboBox2.Enabled = false; comboBox3.Enabled = false;
            comboBoxAudioLanguage.Enabled = false; comboBoxAudioLanguage.Visible = false; labelAudioLanguage.Visible = false;
            labelRes.Text = "Resolução:"; labelFPS.Text = "FPS:";
            string cleanUrl = CleanYoutubeUrl(textBox1.Text), fmt = comboBox1.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(fmt) || VideoId.TryParse(cleanUrl) == null) return;

            var vidFmts = new[] { "MP4", "WEBM", "MKV" };
            var audFmts = new[] { "MP3", "M4A", "OGG", "WAV" };
            this.Cursor = Cursors.WaitCursor;
            textBox2.Text = $"Carregando opções para {fmt}...";
            try
            {
                var youtubeClient = CreateYoutubeClient(); // Cliente novo
                var manifest = await youtubeClient.Videos.Streams.GetManifestAsync(cleanUrl);

                if (manifest.GetAudioOnlyStreams().Any(s => !s.AudioLanguage.HasValue)) comboBoxAudioLanguage.Items.Add(new AudioLanguageItem { DisplayName = "Original", Code = null });
                foreach (var lang in manifest.GetAudioOnlyStreams().Select(s => s.AudioLanguage).Where(l => l.HasValue).Select(l => l.Value).Distinct())
                {
                    string name = CultureInfo.GetCultureInfo(lang.Code).NativeName;
                    comboBoxAudioLanguage.Items.Add(new AudioLanguageItem { DisplayName = char.ToUpper(name[0]) + name.Substring(1), Code = lang.Code });
                }
                if (comboBoxAudioLanguage.Items.Count > 1)
                {
                    labelAudioLanguage.Visible = true; comboBoxAudioLanguage.Visible = true;
                    comboBoxAudioLanguage.Enabled = true; comboBoxAudioLanguage.SelectedIndex = 0;
                    toolTip1.SetToolTip(comboBoxAudioLanguage, "Aviso: Faixas dubladas podem ter sincronia diferente.");
                }

                if (vidFmts.Contains(fmt))
                {
                    string container = (fmt == "MP4") ? "mp4" : "webm";
                    var q = manifest.GetVideoOnlyStreams().Where(s => s.Container.Name.Equals(container))
                        .Select(s => s.VideoQuality.Label).Distinct().OrderByDescending(r => int.TryParse(r.Replace("p", ""), out int v) ? v : 0).ToArray();
                    if (q.Any()) { comboBox2.Items.AddRange(q); comboBox2.Enabled = true; textBox2.Text = "Selecione a resolução."; } else { textBox2.Text = "Nenhuma stream de vídeo encontrada."; }
                }
                else if (audFmts.Contains(fmt))
                {
                    labelRes.Text = "Qualidade:"; labelFPS.Text = "";
                    var q = manifest.GetAudioOnlyStreams().OrderByDescending(s => s.Bitrate).Select(s => $"{Math.Round(s.Bitrate.KiloBitsPerSecond)} kbps").Distinct().ToArray();
                    if (q.Any()) { comboBox2.Items.AddRange(q); comboBox2.Enabled = true; textBox2.Text = "Selecione a qualidade de áudio."; } else { textBox2.Text = "Nenhuma stream de áudio encontrada."; }
                }
            }
            catch (Exception ex) { MessageBox.Show($"Não foi possível carregar opções.\nErro: {ex.Message}", "Erro"); textBox2.Text = "Falha ao carregar."; }
            finally { this.Cursor = Cursors.Default; }
        }

        private async Task DownloadMediaAsync(string url, string format)
        {
            textBox2.Text = "Buscando informações...";
            var youtubeClient = CreateYoutubeClient(); // Cliente novo
            var video = await youtubeClient.Videos.GetAsync(url);
            var manifest = await youtubeClient.Videos.Streams.GetManifestAsync(url);

            string output = Path.Combine(downloadFolderPath, $"{SanitizeFileName(video.Title)}.{format.ToLower()}");
            var vidFmts = new[] { "MP4", "WEBM", "MKV" }; var audConv = new[] { "MP3", "OGG", "WAV" };
            if (vidFmts.Contains(format))
            {
                var vStream = GetSelectedVideoStream(manifest, format);
                var aStream = GetAudioStreamByLanguage(manifest);
                if (vStream == null || aStream == null) throw new Exception("Stream de áudio/vídeo inválida.");
                string tmpV = Path.GetTempFileName(), tmpA = Path.GetTempFileName();
                await Task.WhenAll(DownloadWithProgressAsync(youtubeClient, vStream, tmpV, "Vídeo"), DownloadWithProgressAsync(youtubeClient, aStream, tmpA, "Áudio"));
                lblProgress.Text = "Combinando..."; await CombineVideoAndAudioAsync(tmpV, tmpA, output);
                File.Delete(tmpV); File.Delete(tmpA);
            }
            else if (audConv.Contains(format))
            {
                var aStream = GetAudioStreamByLanguage(manifest); if (aStream == null) throw new Exception("Stream de áudio inválida.");
                string tmpA = Path.GetTempFileName();
                await DownloadWithProgressAsync(youtubeClient, aStream, tmpA, "Áudio");
                lblProgress.Text = $"Convertendo para {format}...";
                string args = format switch { "MP3" => "-q:a 0", "OGG" => "-c:a libvorbis -q:a 5", "WAV" => "-c:a pcm_s16le", _ => "" };
                await ConvertAudioAsync(tmpA, output, args);
                File.Delete(tmpA);
            }
            else if (format == "M4A")
            {
                var audioStream = manifest.GetAudioOnlyStreams().Where(s => s.Container.Name.Equals("mp4")).OrderByDescending(s => s.Bitrate).FirstOrDefault();
                if (audioStream == null) throw new Exception("Stream M4A não encontrada.");
                await DownloadWithProgressAsync(youtubeClient, audioStream, output, "Áudio (M4A)");
            }
            if (new[] { "MP3", "M4A", "OGG" }.Contains(format)) AddAudioTags(output, video.Title, video.Author, "YouTube");
            textBox2.Text = $"Concluído: {Path.GetFileName(output)}";
            lblProgress.Text = "Concluído!";
        }
        #endregion

        #region Métodos de Seleção de Stream
        private IAudioStreamInfo GetAudioStreamByLanguage(StreamManifest manifest)
        {
            if (comboBoxAudioLanguage.Items.Count > 0 && comboBoxAudioLanguage.SelectedItem is AudioLanguageItem selectedLang)
            {
                var streamsInLang = manifest.GetAudioOnlyStreams().Where(s => (selectedLang.Code == null && !s.AudioLanguage.HasValue) || (s.AudioLanguage.HasValue && s.AudioLanguage.Value.Code.Equals(selectedLang.Code)));
                var bestInLang = streamsInLang.OrderByDescending(s => s.Bitrate).FirstOrDefault();
                if (bestInLang != null) return bestInLang;
            }
            return GetAudioStreamByQuality(manifest);
        }
        private IAudioStreamInfo GetAudioStreamByQuality(StreamManifest manifest)
        {
            string quality = comboBox2.SelectedItem?.ToString();
            var streams = manifest.GetAudioOnlyStreams();
            if (!string.IsNullOrEmpty(quality) && int.TryParse(quality.Replace(" kbps", ""), out int bitrate))
            {
                return streams.OrderBy(s => Math.Abs(s.Bitrate.KiloBitsPerSecond - bitrate)).FirstOrDefault();
            }
            return streams.OrderByDescending(s => s.Bitrate).FirstOrDefault();
        }
        private IVideoStreamInfo GetSelectedVideoStream(StreamManifest manifest, string format)
        {
            string res = comboBox2.SelectedItem?.ToString(), fps = comboBox3.SelectedItem?.ToString();
            string container = (format == "MP4") ? "mp4" : "webm";
            var streams = manifest.GetVideoOnlyStreams().Where(s => s.Container.Name.Equals(container));
            if (!string.IsNullOrEmpty(res)) streams = streams.Where(s => s.VideoQuality.Label == res);
            if (!string.IsNullOrEmpty(fps) && int.TryParse(fps, out int f)) streams = streams.Where(s => s.VideoQuality.Framerate == f);
            return streams.GetWithHighestVideoQuality() ?? manifest.GetVideoOnlyStreams().Where(s => s.Container.Name.Equals(container)).GetWithHighestVideoQuality();
        }
        #endregion

        #region Métodos Auxiliares
        private YoutubeClient CreateYoutubeClient()
        {
            var handler = new HttpClientHandler { AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate };
            var httpClient = new HttpClient(handler, true);
            httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/108.0.0.0 Safari/537.36");
            return new YoutubeClient(httpClient);
        }
        private string CleanYoutubeUrl(string url)
        {
            try { return $"https://www.youtube.com/watch?v={VideoId.Parse(url).Value}"; }
            catch (ArgumentException) { return url; }
        }
        private async Task DownloadWithProgressAsync(YoutubeClient client, IStreamInfo stream, string path, string type)
        {
            var p = new Progress<double>(v => { if (!IsDisposed) Invoke((MethodInvoker)delegate { progressBar1.Value = (int)(v * 100); lblProgress.Text = $"Baixando {type}: {progressBar1.Value}%"; }); });
            await client.Videos.Streams.DownloadAsync(stream, path, p);
        }
        private async Task CombineVideoAndAudioAsync(string v, string a, string o) => await RunFfmpeg($"-y -i \"{v}\" -i \"{a}\" -c copy \"{o}\"");
        private async Task ConvertAudioAsync(string i, string o, string args) => await RunFfmpeg($"-y -i \"{i}\" {args} \"{o}\"");
        private async Task RunFfmpeg(string arguments)
        {
            string ffmpegPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffmpeg.exe");
            if (!File.Exists(ffmpegPath)) throw new FileNotFoundException("ffmpeg.exe não encontrado!");
            var startInfo = new ProcessStartInfo { FileName = ffmpegPath, Arguments = arguments, UseShellExecute = false, CreateNoWindow = true, RedirectStandardError = true };
            using (var process = new Process { StartInfo = startInfo })
            {
                await Task.Run(() =>
                {
                    process.Start(); string error = process.StandardError.ReadToEnd(); process.WaitForExit();
                    if (process.ExitCode != 0) throw new Exception($"Erro FFmpeg: {error}");
                });
            }
        }
        private void AddAudioTags(string path, string title, Author author, string album)
        {
            try { var file = TagLib.File.Create(path); file.Tag.Title = title; file.Tag.Performers = new[] { author.ChannelTitle }; file.Tag.Album = album; file.Save(); }
            catch (Exception ex) { Debug.WriteLine($"Tags não adicionadas: {ex.Message}"); }
        }
        private string SanitizeFileName(string name) => string.Concat(name.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));

        private void SetUIState(bool enabled)
        {
            var ctrls = new Control[] { button1, button2, button4, button5, btnHydra, button3, textBox1, textBox3, comboBox1 };
            foreach (var ctrl in ctrls) ctrl.Enabled = enabled;
            if (enabled)
            {
                string fmt = comboBox1.SelectedItem?.ToString(); var vidFmts = new[] { "MP4", "WEBM", "MKV" };
                comboBox2.Enabled = comboBox1.SelectedItem != null;
                comboBox3.Enabled = vidFmts.Contains(fmt) && comboBox2.SelectedItem != null;
                comboBoxAudioLanguage.Enabled = comboBoxAudioLanguage.Items.Count > 1;
            }
            else
            {
                comboBox2.Enabled = false; comboBox3.Enabled = false; comboBoxAudioLanguage.Enabled = false;
                progressBar1.Value = 0; lblProgress.Text = "";
                progressBar1.Visible = true; lblProgress.Visible = true;
            }
        }

        private void ResetUI()
        {
            textBox1.Clear(); textBox2.Text = ""; textBox3.Clear();
            downloadFolderPath = string.Empty;
            webView21.Source = new Uri("https://youtube.com");
            comboBox1.SelectedIndex = -1; comboBox2.Items.Clear(); comboBox3.Items.Clear();
            comboBoxAudioLanguage.Items.Clear(); comboBoxAudioLanguage.Visible = false; labelAudioLanguage.Visible = false;
            labelRes.Text = "Resolução:"; labelFPS.Text = "FPS:";
            progressBar1.Visible = false; lblProgress.Visible = false;
            SetUIState(true);
        }

        public class AudioLanguageItem
        {
            public string DisplayName { get; set; }
            public string Code { get; set; }
            public override string ToString() => DisplayName;
        }

        private async Task CheckForLibraryUpdateAsync()
        {
            try
            {
                var assembly = typeof(YoutubeClient).Assembly;
                var currentVersion = assembly.GetName().Version;
                label4.Text = $"MD Multimedia Downloader / Versão do Sistema: 2.0.2G / Versão atual da API: {currentVersion}";

                using (var httpClient = new HttpClient())
                {
                    var response = await httpClient.GetStringAsync("https://api.nuget.org/v3-flatcontainer/youtubeexplode/index.json");
                    var jsonDoc = System.Text.Json.JsonDocument.Parse(response);
                    var versionsArray = jsonDoc.RootElement.GetProperty("versions");
                    string latestVersionStr = versionsArray[versionsArray.GetArrayLength() - 1].GetString();
                    var latestVersion = new Version(latestVersionStr);

                    if (latestVersion > currentVersion)
                    {
                        // ALTERAÇÃO CRUCIAL AQUI: Mensagem clara e com link para o usuário final

                        // 1. Defina a URL para onde o usuário deve ir para baixar a nova versão.
                        //    Troque este link por um link real do seu repositório no GitHub, Google Drive, etc.
                        string downloadUrl = "https://github.com/rafyron/YTDownloader2/releases/download/v.2.0.2G/MDYTDownloader2.0.2G.rar";

                        // 2. Prepara a mensagem da caixa de diálogo
                        string message = $"Nova versão! Uma nova atualização para o programa está disponível, o que deve corrigir problemas recentes de download.\n\n" +
                                         $"Deseja ir para a página de download para baixar a versão mais recente?\n\n" +
                                         $"Sua versão da API: {currentVersion}\n" +
                                         $"Nova versão disponível: {latestVersion}";

                        // 3. Mostra a caixa de diálogo com botões "Sim" e "Não"
                        DialogResult dialogResult = MessageBox.Show(
                            message,
                            "Atualização Disponível!",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Information);

                        // 4. Se o usuário clicar em "Sim", abre o link no navegador
                        if (dialogResult == DialogResult.Yes)
                        {
                            // Usa a abordagem segura para abrir a URL no navegador padrão do usuário
                            var psi = new ProcessStartInfo
                            {
                                FileName = downloadUrl,
                                UseShellExecute = true
                            };
                            Process.Start(psi);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Não foi possível verificar atualizações da biblioteca: {ex.Message}");
            }
        }

        #endregion

        private void button6_Click(object sender, EventArgs e)
        {
            FormAjuda janelaSuporte = new FormAjuda();
            janelaSuporte.ShowDialog();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            // Roda a verificação em segundo plano
            await CheckForLibraryUpdateAsync();
        }
    }
}