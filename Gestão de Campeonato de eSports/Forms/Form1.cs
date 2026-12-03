using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using Gestão_de_Campeonato_de_eSports.Forms;
using Gestão_de_Campeonato_de_eSports.Modelo;

namespace Gestão_de_Campeonato_de_eSports
{
    public partial class Form1 : Form
    {
        public Form1() { InitializeComponent(); }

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

        private void btnExportarXML_Click(object sender, EventArgs e) { GuardarXml(); }
        private void btnConverterJSON_Click(object sender, EventArgs e) { GuardarXml(); }
        private void btnImportarXML_Click(object sender, EventArgs e) { AbrirXml(true); }
        private void btnConverterXMLParaJSON_Click(object sender, EventArgs e) { AbrirXml(true); }

        private void GuardarXml()
        {
            try
            {
                DadosGlobais.CarregarTudo();
                using (var dialog = new SaveFileDialog { Filter = "Ficheiro XML (*.xml)|*.xml", FileName = "campeonatos.xml" })
                {
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    CriarDocumentoXml().Save(dialog.FileName);
                }
                MessageBox.Show("Dados exportados para XML com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MostrarErro(ex); }
        }

        private XDocument CriarDocumentoXml()
        {
            var torneiosXml = new XElement("Torneios");
            foreach (var torneio in DadosGlobais.Torneios)
            {
                var equipasXml = new XElement("Equipas");
                foreach (var equipa in torneio.Equipas ?? new List<EquipaMock>())
                {
                    var jogadoresXml = new XElement("Jogadores");
                    foreach (var jogador in equipa.Jogadores ?? new List<Jogares>())
                    {
                        jogadoresXml.Add(new XElement("Jogador",
                            new XElement("Id", jogador.Id), new XElement("Nome", jogador.Nome ?? ""),
                            new XElement("Nickname", jogador.Nickname ?? ""), new XElement("Idade", jogador.Idade),
                            new XElement("Pontuacoes", (jogador.Pontuacoes ?? new List<int>()).Select(v => new XElement("Ponto", v)))));
                    }
                    equipasXml.Add(new XElement("Equipa", new XElement("Id", equipa.Id),
                        new XElement("Nome", equipa.Nome ?? ""), new XElement("Pais", equipa.Pais ?? ""), jogadoresXml));
                }

                var partidasXml = new XElement("Partidas");
                foreach (var partida in torneio.Partidas ?? new List<Partidas>())
                {
                    partidasXml.Add(new XElement("Partida", new XElement("Id", partida.Id),
                        new XElement("Data", partida.Data.ToString("o")), new XElement("IdEquipaA", partida.IdEquipaA),
                        new XElement("IdEquipaB", partida.IdEquipaB), new XElement("ResultadoA", partida.ResultadoA),
                        new XElement("ResultadoB", partida.ResultadoB)));
                }
                torneiosXml.Add(new XElement("Torneio", new XElement("Id", torneio.Id),
                    new XElement("Nome", torneio.Nome ?? ""), new XElement("Jogo", torneio.Jogo ?? ""), equipasXml, partidasXml));
            }

            var jogadoresGlobaisXml = new XElement("JogadoresGlobais");
            foreach (var jogador in DadosGlobais.Jogadores)
            {
                jogadoresGlobaisXml.Add(new XElement("Jogador", new XElement("Id", jogador.Id),
                    new XElement("Nome", jogador.Nome ?? ""), new XElement("Nickname", jogador.Nickname ?? ""),
                    new XElement("Idade", jogador.Idade),
                    new XElement("Pontuacoes", (jogador.Pontuacoes ?? new List<int>()).Select(v => new XElement("Ponto", v)))));
            }

            var campeonato = new XElement("Campeonato",
                new XElement("Id", DadosGlobais.Campeonatos.FirstOrDefault()?.Id ?? 1),
                new XElement("Nome", DadosGlobais.Campeonatos.FirstOrDefault()?.Nome ?? "Campeonato eSports"),
                new XElement("Ano", DateTime.Now.Year), torneiosXml, jogadoresGlobaisXml);
            return new XDocument(new XDeclaration("1.0", "utf-8", "yes"), new XElement("Campeonatos", campeonato));
        }

        private void AbrirXml(bool guardarJson)
        {
            try
            {
                using (var dialog = new OpenFileDialog { Filter = "Ficheiro XML (*.xml)|*.xml", FileName = "campeonatos.xml" })
                {
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    var doc = XDocument.Load(dialog.FileName);
                    if (doc.Root == null || doc.Root.Name != "Campeonatos") throw new Exception("A raiz do XML deve ser <Campeonatos>.");
                    ImportarDocumentoXml(doc);
                    if (guardarJson) ExportarTodosJson();
                }
                MessageBox.Show(guardarJson ? "XML importado e convertido para JSON com sucesso." : "XML importado com sucesso.",
                    "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MostrarErro(ex); }
        }

        private void ImportarDocumentoXml(XDocument doc)
        {
            var campeonatos = new List<CampeonatoMock>();
            var torneios = new List<TorneioMock>();
            var equipas = new List<EquipaMock>();
            var jogadores = new List<Jogares>();
            var partidas = new List<Partidas>();
            foreach (var c in doc.Root.Elements("Campeonato"))
            {
                var campeonato = new CampeonatoMock { Id = (int?)c.Element("Id") ?? 1, Nome = (string)c.Element("Nome") ?? "Campeonato" };
                foreach (var t in c.Element("Torneios")?.Elements("Torneio") ?? Enumerable.Empty<XElement>())
                {
                    var torneio = new TorneioMock { Id = (int?)t.Element("Id") ?? 0, Nome = (string)t.Element("Nome") ?? "", Jogo = (string)t.Element("Jogo") ?? "" };
                    foreach (var e in t.Element("Equipas")?.Elements("Equipa") ?? Enumerable.Empty<XElement>())
                    {
                        var equipa = new EquipaMock { Id = (int?)e.Element("Id") ?? 0, Nome = (string)e.Element("Nome") ?? "", Pais = (string)e.Element("Pais") ?? "" };
                        foreach (var j in e.Element("Jogadores")?.Elements("Jogador") ?? Enumerable.Empty<XElement>())
                        {
                            var jogador = LerJogador(j);
                            equipa.Jogadores.Add(jogador);
                            if (!jogadores.Any(x => x.Id == jogador.Id)) jogadores.Add(jogador);
                        }
                        torneio.Equipas.Add(equipa);
                        if (!equipas.Any(x => x.Id == equipa.Id)) equipas.Add(equipa);
                    }
                    foreach (var m in t.Element("Partidas")?.Elements("Partida") ?? Enumerable.Empty<XElement>())
                    {
                        var partida = LerPartida(m);
                        torneio.Partidas.Add(partida);
                        if (!partidas.Any(x => x.Id == partida.Id)) partidas.Add(partida);
                    }
                    torneios.Add(torneio);
                    campeonato.Torneios.Add(torneio);
                }
                campeonatos.Add(campeonato);
            }
            foreach (var j in doc.Root.Element("Campeonato")?.Element("JogadoresGlobais")?.Elements("Jogador") ?? Enumerable.Empty<XElement>())
            {
                var jogador = LerJogador(j);
                if (!jogadores.Any(x => x.Id == jogador.Id)) jogadores.Add(jogador);
            }
            DadosGlobais.Campeonatos = campeonatos;
            DadosGlobais.Torneios = torneios;
            DadosGlobais.Equipas = equipas;
            DadosGlobais.Jogadores = jogadores;
            DadosGlobais.Partidas = partidas;
        }

        private Jogares LerJogador(XElement j) => new Jogares
        {
            Id = (int?)j.Element("Id") ?? 0,
            Nome = (string)j.Element("Nome") ?? "",
            Nickname = (string)j.Element("Nickname") ?? "",
            Idade = (int?)j.Element("Idade") ?? 0,
            Pontuacoes = j.Element("Pontuacoes")?.Elements("Ponto").Select(x => (int?)x ?? 0).ToList() ?? new List<int>()
        };

        private Partidas LerPartida(XElement m) => new Partidas
        {
            Id = (int?)m.Element("Id") ?? 0,
            Data = (DateTime?)m.Element("Data") ?? DateTime.MinValue,
            IdEquipaA = (int?)m.Element("IdEquipaA") ?? 0,
            IdEquipaB = (int?)m.Element("IdEquipaB") ?? 0,
            ResultadoA = (int?)m.Element("ResultadoA") ?? 0,
            ResultadoB = (int?)m.Element("ResultadoB") ?? 0
        };

        private void ExportarTodosJson()
        {
            GestorJson.ExportarParaJson(DadosGlobais.Campeonatos, "campeonatos.json");
            GestorJson.ExportarParaJson(DadosGlobais.Torneios, "torneios.json");
            GestorJson.ExportarParaJson(DadosGlobais.Equipas, "equipas.json");
            GestorJson.ExportarParaJson(DadosGlobais.Jogadores, "jogadores.json");
            GestorJson.ExportarParaJson(DadosGlobais.Partidas, "partidas.json");
        }

        private void btnImportarJSON_Click(object sender, EventArgs e)
        {
            try { DadosGlobais.CarregarTudo(); MessageBox.Show("Dados JSON carregados com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information); }
            catch (Exception ex) { MostrarErro(ex); }
        }

        private void btnExportarJSON_Click(object sender, EventArgs e)
        {
            try { ExportarTodosJson(); MessageBox.Show("Todos os dados foram exportados para JSON.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information); }
            catch (Exception ex) { MostrarErro(ex); }
        }

        private void grpJSON_Enter(object sender, EventArgs e) { }
        private void BtnHelpLogs_Click(object sender, EventArgs e) { GestorLogs.AbrirBotaoLogs(); }
        private void btnSair_Click(object sender, EventArgs e) { Application.Exit(); }
        private void MostrarErro(Exception ex)
        {
            GestorLogs.RegistarErro(ex, Name);
            MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnAbrirLinq_Click(object sender, EventArgs e)
        {
            try
            {
                DadosGlobais.CarregarTudo();

                using (FormEstatisticasLINQ f = new FormEstatisticasLINQ())
                {
                    f.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao abrir Estatísticas LINQ: " + ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
