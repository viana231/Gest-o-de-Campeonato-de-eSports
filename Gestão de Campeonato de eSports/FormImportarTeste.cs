using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using System.Xml.Linq;
using Gestão_de_Campeonato_de_eSports.Modelo;

namespace Gestão_de_Campeonato_de_eSports
{
    public class FormImportarTeste : Form
    {
        #region Campos
        private List<Campeonato> dados = new List<Campeonato>();
        private List<string> problemas = new List<string>();
        private bool aCarregar = false;
        private string ficheiroAuto = Path.Combine(Application.StartupPath, "dados_guardados.json");

        private Button btnImportarXml, btnImportarJson, btnExportarXml, btnExportarJson;
        private ComboBox cmbTorneio;
        private TextBox txtNick;
        private DataGridView dgvClassificacao, dgvTop3, dgvJogadores;
        private ListBox lstProblemas;
        private GroupBox grpProblemas;
        #endregion

        #region Construtor e interface
        public FormImportarTeste()
        {
            CriarInterface();
            Load += FormImportarTeste_Load;
        }

        private void CriarInterface()
        {
            Text = "Gestão de Campeonato de eSports - Importar e Estatísticas";
            Width = 1150;
            Height = 720;
            StartPosition = FormStartPosition.CenterScreen;

            // tabela do meio (2 colunas, 2 linhas)
            TableLayoutPanel tabela = new TableLayoutPanel();
            tabela.Dock = DockStyle.Fill;
            tabela.ColumnCount = 2;
            tabela.RowCount = 2;
            tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tabela.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tabela.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            dgvClassificacao = NovaGrid();
            dgvTop3 = NovaGrid();
            dgvJogadores = NovaGrid();

            GroupBox g3 = NovoGrupo("Pesquisa por nickname", dgvJogadores);
            tabela.Controls.Add(NovoGrupo("Classificação (LINQ)", dgvClassificacao), 0, 0);
            tabela.Controls.Add(NovoGrupo("Top 3 jogadores", dgvTop3), 1, 0);
            tabela.Controls.Add(g3, 0, 1);
            tabela.SetColumnSpan(g3, 2);

            Panel centro = new Panel();
            centro.Dock = DockStyle.Fill;
            centro.Controls.Add(tabela);

            // problemas em baixo
            lstProblemas = new ListBox();
            lstProblemas.Dock = DockStyle.Fill;
            grpProblemas = new GroupBox();
            grpProblemas.Text = "Problemas detetados";
            grpProblemas.Dock = DockStyle.Bottom;
            grpProblemas.Height = 150;
            grpProblemas.Controls.Add(lstProblemas);

            // botoes em cima
            FlowLayoutPanel topo = new FlowLayoutPanel();
            topo.Dock = DockStyle.Top;
            topo.Height = 45;
            topo.Padding = new Padding(5);

            btnImportarXml = NovoBotao("Importar XML");
            btnImportarJson = NovoBotao("Importar JSON");
            btnExportarXml = NovoBotao("Exportar XML");
            btnExportarJson = NovoBotao("Exportar JSON");
            btnImportarXml.Click += btnImportarXml_Click;
            btnImportarJson.Click += btnImportarJson_Click;
            btnExportarXml.Click += btnExportarXml_Click;
            btnExportarJson.Click += btnExportarJson_Click;

            cmbTorneio = new ComboBox();
            cmbTorneio.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTorneio.Width = 200;
            cmbTorneio.SelectedIndexChanged += cmbTorneio_SelectedIndexChanged;

            txtNick = new TextBox();
            txtNick.Width = 140;
            txtNick.TextChanged += txtNick_TextChanged;

            topo.Controls.Add(btnImportarXml);
            topo.Controls.Add(btnImportarJson);
            topo.Controls.Add(btnExportarXml);
            topo.Controls.Add(btnExportarJson);
            topo.Controls.Add(NovaLabel("Torneio:"));
            topo.Controls.Add(cmbTorneio);
            topo.Controls.Add(NovaLabel("Nickname:"));
            topo.Controls.Add(txtNick);

            // o controlo Fill tem de ser adicionado primeiro
            Controls.Add(centro);
            Controls.Add(grpProblemas);
            Controls.Add(topo);
        }

        private DataGridView NovaGrid()
        {
            DataGridView g = new DataGridView();
            g.Dock = DockStyle.Fill;
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.RowHeadersVisible = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            return g;
        }

        private GroupBox NovoGrupo(string texto, Control c)
        {
            GroupBox gb = new GroupBox();
            gb.Text = texto;
            gb.Dock = DockStyle.Fill;
            gb.Controls.Add(c);
            return gb;
        }

        private Button NovoBotao(string texto)
        {
            Button b = new Button();
            b.Text = texto;
            b.Width = 115;
            b.Height = 30;
            return b;
        }

        private Label NovaLabel(string texto)
        {
            Label l = new Label();
            l.Text = texto;
            l.Width = 65;
            l.Height = 30;
            l.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            return l;
        }
        #endregion

        #region Eventos
        private void FormImportarTeste_Load(object sender, EventArgs e)
        {
            // reabrir a aplicacao sem perder dados
            try
            {
                if (File.Exists(ficheiroAuto))
                {
                    problemas.Clear();
                    LerJson(File.ReadAllText(ficheiroAuto));
                    Validar();
                }
            }
            catch (Exception ex)
            {
                GestorLogs.RegistarErro(ex, "FormImportarTeste");
            }
            AtualizarTudo();
        }

        private void btnImportarXml_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog d = new OpenFileDialog())
            {
                d.Filter = "Ficheiros XML (*.xml)|*.xml";
                if (d.ShowDialog() != DialogResult.OK) return;
                try
                {
                    problemas.Clear();
                    LerXml(d.FileName);
                    Validar();
                    GuardarAuto();
                    AtualizarTudo();
                    MostrarResumo();
                }
                catch (Exception ex)
                {
                    MostrarErro(ex);
                }
            }
        }

        private void btnImportarJson_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog d = new OpenFileDialog())
            {
                d.Filter = "Ficheiros JSON (*.json)|*.json";
                if (d.ShowDialog() != DialogResult.OK) return;
                try
                {
                    problemas.Clear();
                    LerJson(File.ReadAllText(d.FileName));
                    Validar();
                    GuardarAuto();
                    AtualizarTudo();
                    MostrarResumo();
                }
                catch (Exception ex)
                {
                    MostrarErro(ex);
                }
            }
        }

        private void btnExportarXml_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog d = new SaveFileDialog())
            {
                d.Filter = "Ficheiros XML (*.xml)|*.xml";
                d.FileName = "campeonatos_exportado.xml";
                if (d.ShowDialog() != DialogResult.OK) return;
                try
                {
                    CriarXml().Save(d.FileName);
                    MessageBox.Show("XML exportado com sucesso.");
                }
                catch (Exception ex)
                {
                    MostrarErro(ex);
                }
            }
        }

        private void btnExportarJson_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog d = new SaveFileDialog())
            {
                d.Filter = "Ficheiros JSON (*.json)|*.json";
                d.FileName = "campeonatos_exportado.json";
                if (d.ShowDialog() != DialogResult.OK) return;
                try
                {
                    ExportarJson(d.FileName);
                    MessageBox.Show("JSON exportado com sucesso.");
                }
                catch (Exception ex)
                {
                    MostrarErro(ex);
                }
            }
        }

        private void cmbTorneio_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!aCarregar) AtualizarTabelas();
        }

        private void txtNick_TextChanged(object sender, EventArgs e)
        {
            if (!aCarregar) AtualizarTabelas();
        }
        #endregion

        #region Ler XML
        private void LerXml(string caminho)
        {
            XDocument doc = XDocument.Load(caminho);   // da erro se o XML estiver malformado
            if (doc.Root == null || doc.Root.Name != "Campeonatos")
                throw new Exception("A raiz do XML tem de ser <Campeonatos>.");

            List<Campeonato> novos = new List<Campeonato>();

            foreach (XElement c in doc.Root.Elements("Campeonato"))
            {
                Campeonato camp = new Campeonato();
                camp.Nome = TextoXml(c, "Nome");
                camp.Id = NumeroXml(c, "Id", "campeonato " + camp.Nome);
                camp.Ano = NumeroXml(c, "Ano", "campeonato " + camp.Nome);

                foreach (XElement t in c.Descendants("Torneio"))
                {
                    Torneio tor = new Torneio();
                    tor.Nome = TextoXml(t, "Nome");
                    tor.Jogo = TextoXml(t, "Jogo");
                    tor.Id = NumeroXml(t, "Id", "torneio " + tor.Nome);

                    foreach (XElement eq in t.Element("Equipas") == null ? new List<XElement>() : t.Element("Equipas").Elements("Equipa").ToList())
                    {
                        Equipa equipa = new Equipa();
                        equipa.Nome = TextoXml(eq, "Nome");
                        equipa.Pais = TextoXml(eq, "Pais");
                        equipa.Id = NumeroXml(eq, "Id", "equipa " + equipa.Nome);

                        foreach (XElement j in eq.Descendants("Jogador"))
                        {
                            Jogador jog = new Jogador();
                            jog.Nome = TextoXml(j, "Nome");
                            jog.Nickname = TextoXml(j, "Nickname");
                            jog.Id = NumeroXml(j, "Id", "jogador " + jog.Nickname);
                            jog.Idade = NumeroXml(j, "Idade", "jogador " + jog.Nickname);

                            foreach (XElement p in j.Descendants("Ponto"))
                            {
                                int valor;
                                if (int.TryParse(p.Value, out valor)) jog.Pontuacoes.Add(valor);
                                else problemas.Add("Pontuação inválida no jogador " + jog.Nickname + ": '" + p.Value + "'");
                            }
                            equipa.Jogadores.Add(jog);
                        }
                        tor.Equipas.Add(equipa);
                    }

                    foreach (XElement p in t.Descendants("Partida"))
                    {
                        Partida par = new Partida();
                        par.Id = NumeroXml(p, "Id", "partida");
                        string ctx = "partida " + par.Id;
                        DateTime d;
                        if (DateTime.TryParse(TextoXml(p, "Data"), out d)) par.Data = d;
                        else problemas.Add("Data inválida na " + ctx);
                        par.IdEquipaA = NumeroXml(p, "IdEquipaA", ctx);
                        par.IdEquipaB = NumeroXml(p, "IdEquipaB", ctx);
                        par.ResultadoA = NumeroXml(p, "ResultadoA", ctx);
                        par.ResultadoB = NumeroXml(p, "ResultadoB", ctx);
                        tor.Partidas.Add(par);
                    }
                    camp.Torneios.Add(tor);
                }
                novos.Add(camp);
            }
            dados = novos;
        }

        private string TextoXml(XElement e, string nome)
        {
            XElement x = e.Element(nome);
            if (x == null) return "";
            return x.Value.Trim();
        }

        private int NumeroXml(XElement e, string nome, string contexto)
        {
            XElement x = e.Element(nome);
            if (x == null)
            {
                problemas.Add("Falta o campo <" + nome + "> em " + contexto);
                return 0;
            }
            int n;
            if (int.TryParse(x.Value.Trim(), out n)) return n;
            problemas.Add("Valor inválido em <" + nome + "> (" + contexto + "): '" + x.Value + "'");
            return 0;
        }
        #endregion

        #region Ler JSON
        private void LerJson(string texto)
        {
            using (JsonDocument doc = JsonDocument.Parse(texto))   // da erro se o JSON estiver malformado
            {
                JsonElement raiz = doc.RootElement;
                List<JsonElement> listaCamp = new List<JsonElement>();
                List<JsonElement> soltas = new List<JsonElement>();

                if (raiz.ValueKind == JsonValueKind.Array)
                {
                    if (raiz.GetArrayLength() > 0 && Pega(raiz[0], "idEquipaA|equipaA") != null)
                        soltas.AddRange(raiz.EnumerateArray());
                    else
                        listaCamp.AddRange(raiz.EnumerateArray());
                }
                else if (raiz.ValueKind == JsonValueKind.Object)
                {
                    if (Pega(raiz, "campeonatos") == null && Pega(raiz, "partidas") != null)
                        soltas.AddRange(Lista(raiz, "partidas"));
                    else
                        listaCamp.AddRange(Lista(raiz, "campeonatos"));
                }
                else
                {
                    throw new Exception("O JSON não tem o formato esperado.");
                }

                // ficheiro so com partidas (resultados.json)
                if (soltas.Count > 0)
                {
                    if (dados.Count == 0) throw new Exception("Importa primeiro o ficheiro dos campeonatos e depois o dos resultados.");
                    foreach (JsonElement p in soltas) JuntarPartida(p);
                    return;
                }

                List<Campeonato> novos = new List<Campeonato>();
                foreach (JsonElement c in listaCamp)
                {
                    Campeonato camp = new Campeonato();
                    camp.Nome = LerTexto(c, "nome");
                    camp.Id = LerInt(c, "id", "campeonato " + camp.Nome);
                    camp.Ano = LerInt(c, "ano", "campeonato " + camp.Nome);

                    foreach (JsonElement t in Lista(c, "torneios"))
                    {
                        Torneio tor = new Torneio();
                        tor.Nome = LerTexto(t, "nome");
                        tor.Jogo = LerTexto(t, "jogo");
                        tor.Id = LerInt(t, "id", "torneio " + tor.Nome);

                        foreach (JsonElement eq in Lista(t, "equipas"))
                        {
                            Equipa equipa = new Equipa();
                            equipa.Nome = LerTexto(eq, "nome");
                            equipa.Pais = LerTexto(eq, "pais");
                            equipa.Id = LerInt(eq, "id", "equipa " + equipa.Nome);

                            foreach (JsonElement j in Lista(eq, "jogadores"))
                            {
                                Jogador jog = new Jogador();
                                jog.Nome = LerTexto(j, "nome");
                                jog.Nickname = LerTexto(j, "nickname");
                                jog.Id = LerInt(j, "id", "jogador " + jog.Nickname);
                                jog.Idade = LerInt(j, "idade", "jogador " + jog.Nickname);

                                foreach (JsonElement p in Lista(j, "pontuacoes"))
                                {
                                    int valor;
                                    if (p.ValueKind == JsonValueKind.Number && p.TryGetInt32(out valor)) jog.Pontuacoes.Add(valor);
                                    else problemas.Add("Pontuação inválida no jogador " + jog.Nickname);
                                }
                                equipa.Jogadores.Add(jog);
                            }
                            tor.Equipas.Add(equipa);
                        }

                        foreach (JsonElement p in Lista(t, "partidas"))
                            tor.Partidas.Add(LerPartidaJson(p));

                        camp.Torneios.Add(tor);
                    }
                    novos.Add(camp);
                }
                dados = novos;
            }
        }

        private Partida LerPartidaJson(JsonElement e)
        {
            Partida p = new Partida();
            p.Id = LerInt(e, "id|idPartida", "partida");
            string ctx = "partida " + p.Id;
            DateTime d;
            if (DateTime.TryParse(LerTexto(e, "data|date"), out d)) p.Data = d;
            else problemas.Add("Data inválida na " + ctx);
            p.IdEquipaA = LerInt(e, "idEquipaA|equipaA", ctx);
            p.IdEquipaB = LerInt(e, "idEquipaB|equipaB", ctx);
            p.ResultadoA = LerInt(e, "resultadoA", ctx);
            p.ResultadoB = LerInt(e, "resultadoB", ctx);
            return p;
        }

        // mete uma partida do resultados.json no torneio certo
        private void JuntarPartida(JsonElement e)
        {
            Partida p = LerPartidaJson(e);
            Torneio alvo = null;

            if (Pega(e, "idTorneio|torneioId") != null)
            {
                int idTorneio = LerInt(e, "idTorneio|torneioId", "partida " + p.Id);
                alvo = TodosTorneios().FirstOrDefault(t => t.Id == idTorneio);
            }
            if (alvo == null)
            {
                alvo = TodosTorneios().FirstOrDefault(t => t.Equipas.Any(x => x.Id == p.IdEquipaA) && t.Equipas.Any(x => x.Id == p.IdEquipaB));
            }
            if (alvo == null) alvo = TodosTorneios().FirstOrDefault();
            if (alvo == null)
            {
                problemas.Add("A partida " + p.Id + " não pertence a nenhum torneio.");
                return;
            }
            alvo.Partidas.Add(p);
        }

        // procura uma propriedade ignorando maiusculas; "a|b" tenta varios nomes
        private JsonElement? Pega(JsonElement obj, string nomes)
        {
            if (obj.ValueKind != JsonValueKind.Object) return null;
            foreach (string nome in nomes.Split('|'))
            {
                foreach (JsonProperty prop in obj.EnumerateObject())
                {
                    if (prop.Name.Equals(nome, StringComparison.OrdinalIgnoreCase)) return prop.Value;
                }
            }
            return null;
        }

        private List<JsonElement> Lista(JsonElement obj, string nome)
        {
            List<JsonElement> r = new List<JsonElement>();
            JsonElement? v = Pega(obj, nome);
            if (v != null && v.Value.ValueKind == JsonValueKind.Array) r.AddRange(v.Value.EnumerateArray());
            return r;
        }

        private string LerTexto(JsonElement obj, string nome)
        {
            JsonElement? v = Pega(obj, nome);
            if (v == null || v.Value.ValueKind != JsonValueKind.String) return "";
            return v.Value.GetString().Trim();
        }

        private int LerInt(JsonElement obj, string nome, string contexto)
        {
            JsonElement? v = Pega(obj, nome);
            if (v == null)
            {
                problemas.Add("Falta o campo '" + nome + "' em " + contexto);
                return 0;
            }
            int n;
            if (v.Value.ValueKind == JsonValueKind.Number && v.Value.TryGetInt32(out n)) return n;
            if (v.Value.ValueKind == JsonValueKind.String && int.TryParse(v.Value.GetString(), out n)) return n;
            problemas.Add("Valor inválido no campo '" + nome + "' em " + contexto);
            return 0;
        }
        #endregion

        #region Validacoes
        private void Validar()
        {
            foreach (var g in dados.GroupBy(c => c.Id).Where(g => g.Count() > 1))
                problemas.Add("ID de campeonato repetido: " + g.Key);

            foreach (Torneio t in TodosTorneios())
            {
                string nt = "Torneio '" + t.Nome + "': ";

                if (string.IsNullOrWhiteSpace(t.Nome))
                    problemas.Add("Existe um torneio sem nome (ID " + t.Id + ")");
                if (t.Equipas.Count < 4)
                    problemas.Add(nt + "tem menos de 4 equipas (" + t.Equipas.Count + ")");

                foreach (var g in t.Equipas.GroupBy(x => x.Id).Where(g => g.Count() > 1))
                    problemas.Add(nt + "ID de equipa repetido: " + g.Key);

                foreach (Equipa eq in t.Equipas)
                {
                    if (string.IsNullOrWhiteSpace(eq.Nome))
                        problemas.Add(nt + "equipa " + eq.Id + " sem nome");

                    foreach (Jogador j in eq.Jogadores)
                    {
                        string nj = "Jogador " + j.Id + " (" + eq.Nome + "): ";
                        if (string.IsNullOrWhiteSpace(j.Nome)) problemas.Add(nj + "nome vazio");
                        if (string.IsNullOrWhiteSpace(j.Nickname)) problemas.Add(nj + "nickname vazio");
                        if (j.Idade < 15 || j.Idade > 45) problemas.Add(nj + "idade fora de 15-45 (" + j.Idade + ")");
                        if (j.Pontuacoes.Any(p => p < 0 || p > 100)) problemas.Add(nj + "pontuação fora de 0-100");
                    }
                }

                foreach (var g in t.Equipas.SelectMany(x => x.Jogadores).GroupBy(j => j.Id).Where(g => g.Count() > 1))
                    problemas.Add(nt + "ID de jogador repetido: " + g.Key);

                foreach (var g in t.Partidas.GroupBy(p => p.Id).Where(g => g.Count() > 1))
                    problemas.Add(nt + "ID de partida repetido: " + g.Key);

                foreach (Partida p in t.Partidas)
                {
                    string np = nt + "partida " + p.Id + ": ";
                    if (p.IdEquipaA == p.IdEquipaB) problemas.Add(np + "a equipa joga contra si própria");
                    if (!t.Equipas.Any(x => x.Id == p.IdEquipaA)) problemas.Add(np + "equipa " + p.IdEquipaA + " não está inscrita");
                    if (!t.Equipas.Any(x => x.Id == p.IdEquipaB)) problemas.Add(np + "equipa " + p.IdEquipaB + " não está inscrita");
                    if (p.ResultadoA < 0 || p.ResultadoB < 0) problemas.Add(np + "resultado negativo");
                }
            }
            problemas = problemas.Distinct().ToList();
        }
        #endregion

        #region Atualizar ecra (LINQ)
        private List<Torneio> TodosTorneios()
        {
            return dados.SelectMany(c => c.Torneios).ToList();
        }

        private List<Torneio> TorneiosSelecionados()
        {
            Torneio sel = cmbTorneio.SelectedItem as Torneio;
            if (cmbTorneio.SelectedIndex <= 0 || sel == null) return TodosTorneios();
            return TodosTorneios().Where(t => t == sel).ToList();
        }

        private void AtualizarTudo()
        {
            aCarregar = true;
            List<Torneio> lista = new List<Torneio>();
            lista.Add(new Torneio(0, "Todos os Torneios"));
            lista.AddRange(TodosTorneios());
            cmbTorneio.DataSource = null;
            cmbTorneio.DisplayMember = "Nome";
            cmbTorneio.DataSource = lista;
            aCarregar = false;

            AtualizarTabelas();

            lstProblemas.Items.Clear();
            if (problemas.Count == 0) lstProblemas.Items.Add("Nenhum problema encontrado.");
            foreach (string p in problemas) lstProblemas.Items.Add(p);
            grpProblemas.Text = "Problemas detetados (" + problemas.Count + ")";
        }

        private void AtualizarTabelas()
        {
            List<Torneio> sel = TorneiosSelecionados();

            // classificacao: 3 pontos por vitoria, 1 por empate
            var classificacao = sel
                .SelectMany(t => t.Equipas.Select(eq =>
                {
                    int vitorias = t.Partidas.Count(p => (p.IdEquipaA == eq.Id && p.ResultadoA > p.ResultadoB) || (p.IdEquipaB == eq.Id && p.ResultadoB > p.ResultadoA));
                    int derrotas = t.Partidas.Count(p => (p.IdEquipaA == eq.Id && p.ResultadoA < p.ResultadoB) || (p.IdEquipaB == eq.Id && p.ResultadoB < p.ResultadoA));
                    int empates = t.Partidas.Count(p => (p.IdEquipaA == eq.Id || p.IdEquipaB == eq.Id) && p.ResultadoA == p.ResultadoB);
                    double media = eq.Jogadores.SelectMany(j => j.Pontuacoes).DefaultIfEmpty(0).Average();
                    return new
                    {
                        Torneio = t.Nome,
                        Equipa = eq.Nome,
                        Jogos = vitorias + derrotas + empates,
                        Vitorias = vitorias,
                        Empates = empates,
                        Derrotas = derrotas,
                        Pontos = vitorias * 3 + empates,
                        MediaJogadores = Math.Round(media, 1)
                    };
                }))
                .OrderByDescending(x => x.Pontos)
                .ThenByDescending(x => x.Vitorias)
                .ToList();

            dgvClassificacao.DataSource = null;
            dgvClassificacao.DataSource = classificacao
                .Select((x, i) => new { Pos = i + 1, x.Torneio, x.Equipa, x.Jogos, x.Vitorias, x.Empates, x.Derrotas, x.Pontos, x.MediaJogadores })
                .ToList();

            // todos os jogadores dos torneios escolhidos
            var jogadores = sel
                .SelectMany(t => t.Equipas.SelectMany(eq => eq.Jogadores.Select(j => new
                {
                    j.Id,
                    j.Nome,
                    j.Nickname,
                    j.Idade,
                    Equipa = eq.Nome,
                    Media = j.Pontuacoes.Any() ? Math.Round(j.Pontuacoes.Average(), 1) : 0
                })))
                .GroupBy(j => j.Id)
                .Select(g => g.First())
                .ToList();

            dgvTop3.DataSource = null;
            dgvTop3.DataSource = jogadores
                .OrderByDescending(j => j.Media)
                .Take(3)
                .Select((j, i) => new { Pos = i + 1, j.Nickname, j.Equipa, j.Media })
                .ToList();

            string termo = txtNick.Text.Trim();
            dgvJogadores.DataSource = null;
            dgvJogadores.DataSource = jogadores
                .Where(j => j.Nickname != null && j.Nickname.IndexOf(termo, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
        }

        private void MostrarResumo()
        {
            var torneios = TodosTorneios();
            int nEquipas = torneios.Sum(t => t.Equipas.Count);
            int nJogadores = torneios.Sum(t => t.Equipas.Sum(eq => eq.Jogadores.Count));
            int nPartidas = torneios.Sum(t => t.Partidas.Count);

            MessageBox.Show("Importado com sucesso!\n\nCampeonatos: " + dados.Count +
                            "\nTorneios: " + torneios.Count +
                            "\nEquipas: " + nEquipas +
                            "\nJogadores: " + nJogadores +
                            "\nPartidas: " + nPartidas +
                            "\n\nProblemas encontrados: " + problemas.Count,
                            "Importação", MessageBoxButtons.OK,
                            problemas.Count == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private void MostrarErro(Exception ex)
        {
            GestorLogs.RegistarErro(ex, "FormImportarTeste");
            MessageBox.Show("Ficheiro malformado ou inválido:\n\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        #endregion

        #region Exportar
        private XDocument CriarXml()
        {
            XElement raiz = new XElement("Campeonatos");

            foreach (Campeonato c in dados)
            {
                XElement torneios = new XElement("Torneios");
                foreach (Torneio t in c.Torneios)
                {
                    XElement equipas = new XElement("Equipas");
                    foreach (Equipa eq in t.Equipas)
                    {
                        XElement jogadores = new XElement("Jogadores");
                        foreach (Jogador j in eq.Jogadores)
                        {
                            XElement pontos = new XElement("Pontuacoes");
                            foreach (int p in j.Pontuacoes) pontos.Add(new XElement("Ponto", p));

                            jogadores.Add(new XElement("Jogador",
                                new XElement("Id", j.Id),
                                new XElement("Nome", j.Nome),
                                new XElement("Nickname", j.Nickname),
                                new XElement("Idade", j.Idade),
                                pontos));
                        }
                        equipas.Add(new XElement("Equipa",
                            new XElement("Id", eq.Id),
                            new XElement("Nome", eq.Nome),
                            new XElement("Pais", eq.Pais),
                            jogadores));
                    }

                    XElement partidas = new XElement("Partidas");
                    foreach (Partida p in t.Partidas)
                    {
                        partidas.Add(new XElement("Partida",
                            new XElement("Id", p.Id),
                            new XElement("Data", p.Data.ToString("yyyy-MM-dd")),
                            new XElement("IdEquipaA", p.IdEquipaA),
                            new XElement("IdEquipaB", p.IdEquipaB),
                            new XElement("ResultadoA", p.ResultadoA),
                            new XElement("ResultadoB", p.ResultadoB)));
                    }

                    torneios.Add(new XElement("Torneio",
                        new XElement("Id", t.Id),
                        new XElement("Nome", t.Nome),
                        new XElement("Jogo", t.Jogo),
                        equipas,
                        partidas));
                }
                raiz.Add(new XElement("Campeonato",
                    new XElement("Id", c.Id),
                    new XElement("Nome", c.Nome),
                    new XElement("Ano", c.Ano),
                    torneios));
            }
            return new XDocument(new XDeclaration("1.0", "utf-8", "yes"), raiz);
        }

        private void ExportarJson(string caminho)
        {
            JsonSerializerOptions op = new JsonSerializerOptions();
            op.WriteIndented = true;
            op.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            string json = JsonSerializer.Serialize(new { campeonatos = dados }, op);
            File.WriteAllText(caminho, json);
        }

        private void GuardarAuto()
        {
            try { ExportarJson(ficheiroAuto); }
            catch (Exception ex) { GestorLogs.RegistarErro(ex, "GuardarAuto"); }
        }
        #endregion
    }
}