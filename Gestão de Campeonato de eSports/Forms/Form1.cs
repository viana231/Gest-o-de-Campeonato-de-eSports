using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using System.Xml.Linq;
using Gestão_de_Campeonato_de_eSports.Forms;
using Gestão_de_Campeonato_de_eSports.Modelo;

namespace Gestão_de_Campeonato_de_eSports
{
    public partial class Form1 : Form
    {
        #region Campos
        private List<string> problemas = new List<string>();
        #endregion

        public Form1() { InitializeComponent(); }

        #region Load e abrir formularios
        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            try { DadosGlobais.CarregarTudo(); }
            catch (Exception ex)
            {
                GestorLogs.RegistarErro(ex, Name);
                MessageBox.Show("Erro ao carregar JSON: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAbrirEquipas_Click(object sender, EventArgs e)
        {
            DadosGlobais.CarregarTudo();
            using (var f = new FormEquipasJogadores()) f.ShowDialog(this);
        }

        private void btnAbrirTorneio_Click(object sender, EventArgs e)
        {
            DadosGlobais.CarregarTudo();
            using (var f = new FormTorneiosPartidas()) f.ShowDialog(this);
        }

        private void btnEstatisticas_Click(object sender, EventArgs e)
        {
            DadosGlobais.CarregarTudo();
            using (var f = new FormEstatisticasLINQ()) f.ShowDialog(this);
        }

        private void btnAbrirLinq_Click(object sender, EventArgs e)
        {
            try
            {
                DadosGlobais.CarregarTudo();
                using (FormEstatisticasLINQ f = new FormEstatisticasLINQ()) f.ShowDialog(this);
            }
            catch (Exception ex) { MostrarErro(ex); }
        }

        private void grpJSON_Enter(object sender, EventArgs e) { }
        private void BtnHelpLogs_Click(object sender, EventArgs e) { GestorLogs.AbrirBotaoLogs(); }
        private void btnSair_Click(object sender, EventArgs e) { Application.Exit(); }
        #endregion

        #region Botoes XML
        private void btnImportarXML_Click(object sender, EventArgs e)
        {
            try
            {
                string caminho = EscolherFicheiro("Ficheiros XML (*.xml)|*.xml");
                if (caminho == null) return;
                problemas.Clear();
                Aplicar(LerXml(caminho), true);
            }
            catch (Exception ex) { MostrarErro(ex); }
        }

        private void btnExportarXML_Click(object sender, EventArgs e)
        {
            try
            {
                string caminho = GuardarFicheiro("Ficheiros XML (*.xml)|*.xml", "campeonatos_exportado.xml");
                if (caminho == null) return;
                CriarXml().Save(caminho);
                MessageBox.Show("Dados exportados para XML com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MostrarErro(ex); }
        }

        // XML -> JSON
        private void btnConverterXMLParaJSON_Click(object sender, EventArgs e)
        {
            try
            {
                string origem = EscolherFicheiro("Ficheiros XML (*.xml)|*.xml");
                if (origem == null) return;
                problemas.Clear();
                Aplicar(LerXml(origem), false);

                string destino = GuardarFicheiro("Ficheiros JSON (*.json)|*.json", "campeonatos_convertido.json");
                if (destino == null) return;
                ExportarJson(destino);
                MessageBox.Show("XML convertido para JSON com sucesso.\nProblemas encontrados: " + problemas.Count, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MostrarErro(ex); }
        }
        #endregion

        #region Botoes JSON
        private void btnImportarJSON_Click(object sender, EventArgs e)
        {
            try
            {
                string caminho = EscolherFicheiro("Ficheiros JSON (*.json)|*.json");
                if (caminho == null) return;
                problemas.Clear();
                Aplicar(LerJson(File.ReadAllText(caminho)), true);
            }
            catch (Exception ex) { MostrarErro(ex); }
        }

        private void btnExportarJSON_Click(object sender, EventArgs e)
        {
            try
            {
                string caminho = GuardarFicheiro("Ficheiros JSON (*.json)|*.json", "campeonatos_exportado.json");
                if (caminho == null) return;
                ExportarJson(caminho);
                MessageBox.Show("Dados exportados para JSON com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MostrarErro(ex); }
        }

        // JSON -> XML
        private void btnConverterJSON_Click(object sender, EventArgs e)
        {
            try
            {
                string origem = EscolherFicheiro("Ficheiros JSON (*.json)|*.json");
                if (origem == null) return;
                problemas.Clear();
                Aplicar(LerJson(File.ReadAllText(origem)), false);

                string destino = GuardarFicheiro("Ficheiros XML (*.xml)|*.xml", "campeonatos_convertido.xml");
                if (destino == null) return;
                CriarXml().Save(destino);
                MessageBox.Show("JSON convertido para XML com sucesso.\nProblemas encontrados: " + problemas.Count, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MostrarErro(ex); }
        }
        #endregion

        #region Dialogos
        private string EscolherFicheiro(string filtro)
        {
            using (OpenFileDialog d = new OpenFileDialog())
            {
                d.Filter = filtro;
                d.RestoreDirectory = true;
                if (d.ShowDialog(this) != DialogResult.OK) return null;
                return d.FileName;
            }
        }

        private string GuardarFicheiro(string filtro, string nome)
        {
            using (SaveFileDialog d = new SaveFileDialog())
            {
                d.Filter = filtro;
                d.FileName = nome;
                d.RestoreDirectory = true;
                if (d.ShowDialog(this) != DialogResult.OK) return null;
                return d.FileName;
            }
        }
        #endregion

        #region Aplicar dados importados
        // mete os dados nas listas globais (os outros formularios usam estas listas)
        private void Aplicar(List<CampeonatoMock> lista, bool mostrar)
        {
            Directory.SetCurrentDirectory(Application.StartupPath);

            DadosGlobais.Campeonatos = lista;
            DadosGlobais.Torneios = lista.SelectMany(c => c.Torneios).ToList();
            DadosGlobais.Equipas = DadosGlobais.Torneios.SelectMany(t => t.Equipas).GroupBy(eq => eq.Id).Select(g => g.First()).ToList();
            DadosGlobais.Jogadores = DadosGlobais.Equipas.SelectMany(eq => eq.Jogadores).GroupBy(j => j.Id).Select(g => g.First()).ToList();
            DadosGlobais.Partidas = DadosGlobais.Torneios.SelectMany(t => t.Partidas).GroupBy(p => p.Id).Select(g => g.First()).ToList();

            Validar();
            ExportarTodosJson();   // guarda para nao perder dados ao fechar
            if (mostrar) MostrarResumo();
        }

        private void ExportarTodosJson()
        {
            GestorJson.ExportarParaJson(DadosGlobais.Campeonatos, "campeonatos.json");
            GestorJson.ExportarParaJson(DadosGlobais.Torneios, "torneios.json");
            GestorJson.ExportarParaJson(DadosGlobais.Equipas, "equipas.json");
            GestorJson.ExportarParaJson(DadosGlobais.Jogadores, "jogadores.json");
            GestorJson.ExportarParaJson(DadosGlobais.Partidas, "partidas.json");
        }

        private void MostrarResumo()
        {
            int nEquipas = DadosGlobais.Torneios.Sum(t => t.Equipas.Count);
            int nJogadores = DadosGlobais.Torneios.Sum(t => t.Equipas.Sum(eq => eq.Jogadores.Count));
            int nPartidas = DadosGlobais.Torneios.Sum(t => t.Partidas.Count);

            string msg = "Importado com sucesso!\n\nCampeonatos: " + DadosGlobais.Campeonatos.Count +
                         "\nTorneios: " + DadosGlobais.Torneios.Count +
                         "\nEquipas: " + nEquipas +
                         "\nJogadores: " + nJogadores +
                         "\nPartidas: " + nPartidas;

            if (problemas.Count > 0)
            {
                msg += "\n\nPROBLEMAS (" + problemas.Count + "):\n" + string.Join("\n", problemas.Take(15));
                if (problemas.Count > 15) msg += "\n... e mais " + (problemas.Count - 15) + " (ver problemas.txt)";
                File.WriteAllText("problemas.txt", string.Join(Environment.NewLine, problemas));
            }
            MessageBox.Show(msg, "Importação", MessageBoxButtons.OK, problemas.Count == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private void MostrarErro(Exception ex)
        {
            GestorLogs.RegistarErro(ex, Name);
            MessageBox.Show("Ficheiro malformado ou inválido:\n\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        #endregion

        #region Validacoes
        private void Validar()
        {
            foreach (var g in DadosGlobais.Campeonatos.GroupBy(c => c.Id).Where(g => g.Count() > 1))
                problemas.Add("ID de campeonato repetido: " + g.Key);

            foreach (TorneioMock t in DadosGlobais.Torneios)
            {
                string nt = "Torneio '" + t.Nome + "': ";

                if (string.IsNullOrWhiteSpace(t.Nome)) problemas.Add("Existe um torneio sem nome (ID " + t.Id + ")");
                if (t.Equipas.Count < 4) problemas.Add(nt + "tem menos de 4 equipas (" + t.Equipas.Count + ")");

                foreach (var g in t.Equipas.GroupBy(x => x.Id).Where(g => g.Count() > 1))
                    problemas.Add(nt + "ID de equipa repetido: " + g.Key);

                foreach (EquipaMock eq in t.Equipas)
                {
                    if (string.IsNullOrWhiteSpace(eq.Nome)) problemas.Add(nt + "equipa " + eq.Id + " sem nome");

                    foreach (Jogares j in eq.Jogadores)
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

                foreach (Partidas p in t.Partidas)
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

        #region Ler XML
        private List<CampeonatoMock> LerXml(string caminho)
        {
            XDocument doc = XDocument.Load(caminho);   // da erro se estiver malformado
            if (doc.Root == null || doc.Root.Name != "Campeonatos")
                throw new Exception("A raiz do XML tem de ser <Campeonatos>.");

            List<CampeonatoMock> lista = new List<CampeonatoMock>();

            foreach (XElement c in doc.Root.Elements("Campeonato"))
            {
                CampeonatoMock camp = new CampeonatoMock();
                camp.Nome = TextoXml(c, "Nome");
                camp.Id = NumeroXml(c, "Id", "campeonato " + camp.Nome);
                camp.Ano = NumeroXml(c, "Ano", "campeonato " + camp.Nome);

                foreach (XElement t in Filhos(c, "Torneios", "Torneio"))
                {
                    TorneioMock tor = new TorneioMock();
                    tor.Nome = TextoXml(t, "Nome");
                    tor.Jogo = TextoXml(t, "Jogo");
                    tor.Id = NumeroXml(t, "Id", "torneio " + tor.Nome);

                    foreach (XElement eq in Filhos(t, "Equipas", "Equipa"))
                    {
                        EquipaMock equipa = new EquipaMock();
                        equipa.Nome = TextoXml(eq, "Nome");
                        equipa.Pais = TextoXml(eq, "Pais");
                        equipa.Id = NumeroXml(eq, "Id", "equipa " + equipa.Nome);

                        foreach (XElement j in Filhos(eq, "Jogadores", "Jogador"))
                        {
                            Jogares jog = new Jogares();
                            jog.Nome = TextoXml(j, "Nome");
                            jog.Nickname = TextoXml(j, "Nickname");
                            jog.Id = NumeroXml(j, "Id", "jogador " + jog.Nickname);
                            jog.Idade = NumeroXml(j, "Idade", "jogador " + jog.Nickname);

                            foreach (XElement p in Filhos(j, "Pontuacoes", "Ponto"))
                            {
                                int valor;
                                if (int.TryParse(p.Value, out valor)) jog.Pontuacoes.Add(valor);
                                else problemas.Add("Pontuação inválida no jogador " + jog.Nickname + ": '" + p.Value + "'");
                            }
                            equipa.Jogadores.Add(jog);
                        }
                        tor.Equipas.Add(equipa);
                    }

                    foreach (XElement p in Filhos(t, "Partidas", "Partida"))
                    {
                        Partidas par = new Partidas();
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
                lista.Add(camp);
            }
            return lista;
        }

        private List<XElement> Filhos(XElement e, string pai, string filho)
        {
            XElement p = e.Element(pai);
            if (p == null) return new List<XElement>();
            return p.Elements(filho).ToList();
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
        private List<CampeonatoMock> LerJson(string texto)
        {
            using (JsonDocument doc = JsonDocument.Parse(texto))   // da erro se estiver malformado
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
                    if (DadosGlobais.Campeonatos.SelectMany(c => c.Torneios).Count() == 0)
                        throw new Exception("Importa primeiro o ficheiro dos campeonatos e depois o dos resultados.");
                    foreach (JsonElement p in soltas) JuntarPartida(p, DadosGlobais.Campeonatos);
                    return DadosGlobais.Campeonatos;
                }

                List<CampeonatoMock> lista = new List<CampeonatoMock>();
                foreach (JsonElement c in listaCamp)
                {
                    CampeonatoMock camp = new CampeonatoMock();
                    camp.Nome = LerTexto(c, "nome");
                    camp.Id = LerInt(c, "id", "campeonato " + camp.Nome);
                    camp.Ano = LerInt(c, "ano", "campeonato " + camp.Nome);

                    foreach (JsonElement t in Lista(c, "torneios"))
                    {
                        TorneioMock tor = new TorneioMock();
                        tor.Nome = LerTexto(t, "nome");
                        tor.Jogo = LerTexto(t, "jogo");
                        tor.Id = LerInt(t, "id", "torneio " + tor.Nome);

                        foreach (JsonElement eq in Lista(t, "equipas"))
                        {
                            EquipaMock equipa = new EquipaMock();
                            equipa.Nome = LerTexto(eq, "nome");
                            equipa.Pais = LerTexto(eq, "pais");
                            equipa.Id = LerInt(eq, "id", "equipa " + equipa.Nome);

                            foreach (JsonElement j in Lista(eq, "jogadores"))
                            {
                                Jogares jog = new Jogares();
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
                    lista.Add(camp);
                }
                return lista;
            }
        }

        private Partidas LerPartidaJson(JsonElement e)
        {
            Partidas p = new Partidas();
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
        private void JuntarPartida(JsonElement e, List<CampeonatoMock> lista)
        {
            Partidas p = LerPartidaJson(e);
            List<TorneioMock> torneios = lista.SelectMany(c => c.Torneios).ToList();
            TorneioMock alvo = null;

            if (Pega(e, "idTorneio|torneioId") != null)
            {
                int idTorneio = LerInt(e, "idTorneio|torneioId", "partida " + p.Id);
                alvo = torneios.FirstOrDefault(t => t.Id == idTorneio);
            }
            if (alvo == null)
                alvo = torneios.FirstOrDefault(t => t.Equipas.Any(x => x.Id == p.IdEquipaA) && t.Equipas.Any(x => x.Id == p.IdEquipaB));
            if (alvo == null)
                alvo = torneios.FirstOrDefault();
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

        #region Exportar
        private XDocument CriarXml()
        {
            XElement raiz = new XElement("Campeonatos");

            foreach (CampeonatoMock c in DadosGlobais.Campeonatos)
            {
                XElement torneios = new XElement("Torneios");
                foreach (TorneioMock t in c.Torneios)
                {
                    XElement equipas = new XElement("Equipas");
                    foreach (EquipaMock eq in t.Equipas)
                    {
                        XElement jogadores = new XElement("Jogadores");
                        foreach (Jogares j in eq.Jogadores)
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
                    foreach (Partidas p in t.Partidas)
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
            string json = JsonSerializer.Serialize(new { campeonatos = DadosGlobais.Campeonatos }, op);
            File.WriteAllText(caminho, json);
        }
        #endregion
    }
}