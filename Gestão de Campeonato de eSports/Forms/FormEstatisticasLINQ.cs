using Gestão_de_Campeonato_de_eSports.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Gestão_de_Campeonato_de_eSports.Forms
{
    public partial class FormEstatisticasLINQ : Form
    {
        #region Campos
        private bool _carregando = false;

        private class LinhaJogador
        {
            public Jogares J;
            public string Equipa;
        }
        #endregion

        public FormEstatisticasLINQ()
        {
            InitializeComponent();

            Load -= FormEstatisticasLINQ_Load;
            Load += FormEstatisticasLINQ_Load;

            cmbFiltroTorneio.SelectedIndexChanged -= cmbFiltroTorneio_SelectedIndexChanged;
            cmbFiltroTorneio.SelectedIndexChanged += cmbFiltroTorneio_SelectedIndexChanged;

            btnPesquisar.Click -= btnPesquisar_Click;
            btnPesquisar.Click += btnPesquisar_Click;

            txtPesquisarNick.TextChanged -= txtPesquisarNick_TextChanged;
            txtPesquisarNick.TextChanged += txtPesquisarNick_TextChanged;
        }

        #region Load e filtros
        private void FormEstatisticasLINQ_Load(object sender, EventArgs e)
        {
            try
            {
                _carregando = true;
                DadosGlobais.CarregarTudo();
                CarregarComboTorneios();
                _carregando = false;

                CarregarEstatisticasTorneio();
            }
            catch (Exception ex)
            {
                _carregando = false;
                GestorLogs.RegistarErro(ex, Name);
                MessageBox.Show("Erro ao carregar estatísticas: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<TorneioMock> ObterTorneios()
        {
            return DadosGlobais.Torneios ?? new List<TorneioMock>();
        }

        private List<Jogares> ObterJogadores()
        {
            return DadosGlobais.Jogadores ?? new List<Jogares>();
        }

        private void CarregarComboTorneios()
        {
            var opcoes = new List<TorneioMock>();
            opcoes.Add(new TorneioMock { Id = 0, Nome = "Todos os Torneios" });
            opcoes.AddRange(ObterTorneios());

            cmbFiltroTorneio.DataSource = null;
            cmbFiltroTorneio.DisplayMember = "Nome";
            cmbFiltroTorneio.ValueMember = "Id";
            cmbFiltroTorneio.DataSource = opcoes;
            cmbFiltroTorneio.SelectedIndex = 0;
        }

        private bool TodosSelecionado()
        {
            return cmbFiltroTorneio.SelectedIndex <= 0;
        }

        private List<TorneioMock> TorneiosSelecionados()
        {
            if (TodosSelecionado()) return ObterTorneios();
            TorneioMock sel = cmbFiltroTorneio.SelectedItem as TorneioMock;
            return ObterTorneios().Where(t => t == sel).ToList();
        }

        private void cmbFiltroTorneio_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_carregando) return;
            CarregarEstatisticasTorneio();
        }
        #endregion

        #region Estatisticas LINQ
        // jogadores dos torneios escolhidos, com o nome da equipa
        private List<LinhaJogador> JogadoresDoFiltro()
        {
            List<LinhaJogador> linhas = TorneiosSelecionados()
                .SelectMany(t => (t.Equipas ?? new List<EquipaMock>())
                    .SelectMany(eq => (eq.Jogadores ?? new List<Jogares>())
                        .Select(j => new LinhaJogador { J = j, Equipa = eq.Nome })))
                .ToList();

            // em "Todos" juntamos tambem os jogadores criados a mao (sem equipa)
            if (TodosSelecionado())
            {
                foreach (Jogares j in ObterJogadores())
                {
                    if (!linhas.Any(l => l.J.Id == j.Id))
                        linhas.Add(new LinhaJogador { J = j, Equipa = "—" });
                }
            }
            return linhas.GroupBy(l => l.J.Id).Select(g => g.First()).ToList();
        }

        private void CarregarEstatisticasTorneio()
        {
            bool todos = TodosSelecionado();

            // classificacao: vitoria = 3 pontos, empate = 1 ponto
            var classificacao = TorneiosSelecionados()
                .SelectMany(t => (t.Equipas ?? new List<EquipaMock>())
                    .Select(eq =>
                    {
                        var partidas = t.Partidas ?? new List<Partidas>();

                        int vitorias = partidas.Count(p =>
                            (p.IdEquipaA == eq.Id && p.ResultadoA > p.ResultadoB) ||
                            (p.IdEquipaB == eq.Id && p.ResultadoB > p.ResultadoA));

                        int derrotas = partidas.Count(p =>
                            (p.IdEquipaA == eq.Id && p.ResultadoA < p.ResultadoB) ||
                            (p.IdEquipaB == eq.Id && p.ResultadoB < p.ResultadoA));

                        int empates = partidas.Count(p =>
                            (p.IdEquipaA == eq.Id || p.IdEquipaB == eq.Id) &&
                            p.ResultadoA == p.ResultadoB);

                        return new
                        {
                            Equipa = todos ? eq.Nome + " (" + t.Nome + ")" : eq.Nome,
                            Jogos = vitorias + derrotas + empates,
                            Vitorias = vitorias,
                            Empates = empates,
                            Derrotas = derrotas,
                            Pontos = vitorias * 3 + empates
                        };
                    }))
                .OrderByDescending(x => x.Pontos)
                .ThenByDescending(x => x.Vitorias)
                .ToList();

            dgvTabelaClassificativa.DataSource = null;
            dgvTabelaClassificativa.DataSource = classificacao
                .Select((x, i) => new { Posicao = i + 1, x.Equipa, x.Jogos, x.Vitorias, x.Empates, x.Derrotas, x.Pontos })
                .ToList();

            // top 3 jogadores pela media das pontuacoes
            var top3 = JogadoresDoFiltro()
                .Select(l => new
                {
                    Nickname = l.J.Nickname,
                    Equipa = l.Equipa,
                    MediaPontos = Math.Round(l.J.Pontuacoes != null && l.J.Pontuacoes.Any() ? l.J.Pontuacoes.Average() : 0, 1)
                })
                .OrderByDescending(x => x.MediaPontos)
                .Take(3)
                .Select((x, i) => new { Posicao = i + 1, x.Nickname, x.Equipa, x.MediaPontos })
                .ToList();

            dgvTop3Jogadores.DataSource = null;
            dgvTop3Jogadores.DataSource = top3;

            Pesquisar(false);
        }
        #endregion

        #region Pesquisa por nickname
        private void Pesquisar(bool avisar)
        {
            try
            {
                string termo = (txtPesquisarNick.Text ?? "").Trim();

                var resultado = JogadoresDoFiltro()
                    .Where(l => string.IsNullOrWhiteSpace(termo) ||
                                (!string.IsNullOrEmpty(l.J.Nickname) && l.J.Nickname.IndexOf(termo, StringComparison.OrdinalIgnoreCase) >= 0) ||
                                (!string.IsNullOrEmpty(l.J.Nome) && l.J.Nome.IndexOf(termo, StringComparison.OrdinalIgnoreCase) >= 0))
                    .Select(l => new
                    {
                        l.J.Id,
                        l.J.Nome,
                        l.J.Nickname,
                        l.J.Idade,
                        Equipa = l.Equipa,
                        Media = Math.Round(l.J.Pontuacoes != null && l.J.Pontuacoes.Any() ? l.J.Pontuacoes.Average() : 0, 1)
                    })
                    .ToList();

                dgvResultPesquisaNickname.DataSource = null;
                dgvResultPesquisaNickname.DataSource = resultado;

                if (avisar && !string.IsNullOrWhiteSpace(termo) && resultado.Count == 0)
                    MessageBox.Show("Nenhum jogador encontrado.", "Pesquisa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                GestorLogs.RegistarErro(ex, Name);
                MessageBox.Show("Erro na pesquisa: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            Pesquisar(true);
        }

        private void txtPesquisarNick_TextChanged(object sender, EventArgs e)
        {
            if (!_carregando) Pesquisar(false);
        }
        #endregion

        private void btnVoltarMenu_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }
    }
}